using System;
using System.Collections.Generic;
using System.Linq;
using Inv = Inventor;
namespace AvInv.Modeling
{
    public class VisItem
    {
        public string Key, Group, Name, Owner;
        public bool Visible;
        internal object Obj;
    }

    public static class Visibility
    {
        public static readonly string[][] Groups =
        {
            new[] { "planes", "Roviny" }, new[] { "axes", "Osy" }, new[] { "points", "Body" }, new[] { "origin", "Počátek" },
            new[] { "coords", "Souřadné systémy" }, new[] { "sketches", "Skici" }, new[] { "curves", "Křivky (3D skici)" },
            new[] { "bodies", "Tělesa" }, new[] { "components", "Součásti" },
        };
        public static readonly HashSet<string> Helper = new HashSet<string> { "planes", "axes", "points", "origin", "coords", "sketches", "curves" };

        public static List<VisItem> Read(Inv.Document doc)
        {
            var result = new List<VisItem>();
            void Add(object native, string group, string owner, Inv.ComponentOccurrence occurrence = null)
            {
                object obj = native;
                if (occurrence != null)
                {
                    try { occurrence.CreateGeometryProxy(native, out obj); }
                    catch { return; }
                }
                try
                {
                    dynamic d = obj;
                    string name = (string)((dynamic)native).Name;
                    bool visible = (bool)d.Visible;
                    result.Add(new VisItem { Key = group + "|" + owner + "|" + name, Group = group, Owner = owner, Name = name, Obj = obj, Visible = visible });
                }
                catch { }
            }

            void Definition(dynamic definition, string owner, Inv.ComponentOccurrence occurrence)
            {
                foreach (Inv.WorkPlane element in definition.WorkPlanes) Add(element, "planes", owner, occurrence);
                foreach (Inv.WorkAxis element in definition.WorkAxes) Add(element, "axes", owner, occurrence);
                int n = 0;
                foreach (Inv.WorkPoint element in definition.WorkPoints) Add(element, ++n == 1 && element.IsCoordinateSystemElement ? "origin" : "points", owner, occurrence);
                foreach (Inv.PlanarSketch sketch in definition.Sketches) Add(sketch, "sketches", owner, occurrence);
                foreach (Inv.UserCoordinateSystem system in definition.UserCoordinateSystems) Add(system, "coords", owner, occurrence);
                if (definition is Inv.PartComponentDefinition part)
                {
                    foreach (Inv.Sketch3D sketch in part.Sketches3D) Add(sketch, "curves", owner, occurrence);
                    foreach (Inv.SurfaceBody body in part.SurfaceBodies) Add(body, "bodies", owner, occurrence);
                }
            }

            void Children(object collection)
            {
                foreach (var item in InvUtil.Items(collection))
                {
                    if (!(item is Inv.ComponentOccurrence occurrence) || occurrence.Suppressed) continue;
                    string path = InvUtil.Path(occurrence);
                    result.Add(new VisItem { Key = "components|" + path, Group = "components", Owner = path.Contains("/") ? path.Substring(0, path.LastIndexOf('/')) : "", Name = occurrence.Name, Obj = occurrence, Visible = occurrence.Visible });
                    if (occurrence.DefinitionDocumentType == Inv.DocumentTypeEnum.kAssemblyDocumentObject)
                    {
                        Definition(occurrence.Definition, path, occurrence);
                        Children(occurrence.SubOccurrences);
                    }
                    else if (occurrence.DefinitionDocumentType == Inv.DocumentTypeEnum.kPartDocumentObject)
                        Definition(occurrence.Definition, path, occurrence);
                }
            }

            if (doc is Inv.PartDocument part) Definition(part.ComponentDefinition, "", null);
            else if (doc is Inv.AssemblyDocument asm)
            {
                Definition(asm.ComponentDefinition, "", null);
                Children(asm.ComponentDefinition.Occurrences);
            }
            return result.GroupBy(r => r.Key).Select(g => g.First()).ToList();
        }

        public static int HideSmall(Inv.Document doc, double belowCm3)
        {
            if (!(belowCm3 > 0)) throw new UserError("Objem musí být kladný.");
            var list = Read(doc);
            var keys = new List<string>();
            foreach (var i in list.Where(i => i.Group == "components" && i.Visible))
            {
                var occurrence = (Inv.ComponentOccurrence)i.Obj;
                if (occurrence.MassProperties.Volume < belowCm3) keys.Add(i.Key);
            }
            return Set(doc, keys, false, list);
        }

        public static int Set(Inv.Document doc, ICollection<string> keys, bool show, List<VisItem> items = null)
        {
            var byKey = (items ?? Read(doc)).ToDictionary(i => i.Key);
            var app = doc is Inv.PartDocument part ? (Inv.Application)part.ComponentDefinition.Application : (Inv.Application)((Inv.AssemblyDocument)doc).ComponentDefinition.Application;
            return InvUtil.Change(app, doc, "AV Viditelnost", () =>
            {
                int n = 0;
                foreach (var k in keys)
                {
                    if (!byKey.TryGetValue(k, out var item) || item.Visible == show) continue;
                    ((dynamic)item.Obj).Visible = show;
                    n++;
                }
                InvUtil.Redraw(app);
                return n;
            });
        }
    }
}
