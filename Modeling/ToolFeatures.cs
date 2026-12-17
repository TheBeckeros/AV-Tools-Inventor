using System;
using System.Collections.Generic;
using System.Linq;
using Inv = Inventor;
namespace AvInv.Modeling
{
    public static class ToolFeatures
    {
        static bool SmallHole(Inv.Face face, double diameterLimitMm)
        {
            if (diameterLimitMm <= 0 || !(face.Geometry is Inv.Cylinder cylinder) || cylinder.Radius * 20 >= diameterLimitMm) return false;
            var point = face.PointOnFace;
            var origin = cylinder.BasePoint;
            var direction = cylinder.AxisVector;
            double x = point.X - origin.X, y = point.Y - origin.Y, z = point.Z - origin.Z;
            double along = x * direction.X + y * direction.Y + z * direction.Z;
            x -= along * direction.X; y -= along * direction.Y; z -= along * direction.Z;
            double[] p = { point.X, point.Y, point.Z }, normals = new double[0];
            face.Evaluator.GetNormalAtPoint(ref p, ref normals);
            if (normals.Length < 3) throw new UserError("Nepodařilo se určit normálu válcové plochy.");
            return normals[0] * x + normals[1] * y + normals[2] * z < 0;
        }

        public static string PaintArea(Inv.Application app, PaintOpts o)
        {
            var doc = InvUtil.ModelDoc(app);
            if (!(doc is Inv.PartDocument part)) throw new UserError("Otevři díl.");
            var faces = InvUtil.Selection(doc).OfType<Inv.Face>().ToList();
            bool whole = faces.Count == 0;
            if (whole)
            {
                if (o.Empty != "whole") throw new UserError("Vyber plochy dílu nebo zvol výpočet celého dílu.");
                foreach (Inv.SurfaceBody body in part.ComponentDefinition.SurfaceBodies)
                    if (body.IsSolid && body.Visible) faces.AddRange(InvUtil.Items(body.Faces).Cast<Inv.Face>());
            }
            int used = 0, holes = 0;
            double total = 0;
            foreach (var face in faces)
            {
                if (SmallHole(face, o.HolesMm)) { holes++; continue; }
                double area = face.Evaluator.Area;
                if (area <= 0) continue;
                total += area;
                used++;
            }
            double m2 = total * 1e-4; // Inventor database units cm²
            string message = "Plocha " + (whole ? "celého dílu" : "výběru") + " " + Fmt.Num(m2 * 1e6, 1) + " mm² (" + Fmt.Num(m2, 4) + " m²), " + used + " ploch.";
            if (holes > 0) message += " Vynecháno " + holes + " válcových ploch otvorů pod Ø " + Fmt.Num(o.HolesMm) + " mm.";
            if (o.Estimate)
            {
                ToolsLogic.PaintEstimate(m2, o.Coverage, o.Layers, o.Reserve, o.Can, out double liters, out int cans);
                message += " Barva " + Fmt.Liters(liters) + ", " + cans + " nádob po " + Fmt.Num(o.Can) + " l.";
            }
            if (o.SaveProp)
            {
                InvUtil.Change(app, doc, "AV Plocha pro lakování", () =>
                {
                    var set = doc.PropertySets["{D5CDD505-2E9C-101B-9397-08002B2CF9AE}"];
                    Inv.Property property = null;
                    try { property = set[o.PropName]; } catch { }
                    string value = Fmt.Num(m2, 4) + " m²";
                    if (property == null) set.Add(value, o.PropName, Type.Missing); else property.Value = value;
                    return true;
                });
                message += " Uloženo do iProperty „" + o.PropName + "“. Dokument zatím není uložen.";
            }
            return message;
        }

        public static string CloseOthers(Inv.Application app, bool closeRefs)
        {
            var active = app.ActiveDocument as Inv.Document;
            if (active == null) throw new UserError("Otevři dokument.");
            var refs = active is Inv.AssemblyDocument && !closeRefs ? InvUtil.Items(active.AllReferencedDocuments).Cast<Inv.Document>().ToList() : new List<Inv.Document>();
            var targets = InvUtil.Items(app.Documents.VisibleDocuments).Cast<Inv.Document>().Where(d => !InvUtil.Same(d, active) && !refs.Any(r => InvUtil.Same(r, d))).ToList();
            int closed = 0;
            string stopped = null;
            foreach (var d in targets)
            {
                string name = d.DisplayName;
                try
                {
                    if (app.SilentOperation && d.Dirty) { stopped = name + " (Inventor je v tichém režimu)"; break; }
                    foreach (var view in InvUtil.Items(d.Views).OfType<Inv.View>().ToList())
                        if (view.Visible) view.Close();
                    if (InvUtil.Items(app.Documents.VisibleDocuments).Any(other => InvUtil.Same(other, d))) { stopped = name; break; }
                    closed++;
                }
                catch { stopped = name; break; }
            }
            active.Activate();
            return "Zavřeno " + closed + " oken. Aktivní zůstává " + active.DisplayName + "." + (stopped != null ? " Zavírání se zastavilo u " + stopped + "." : "");
        }
    }
}
