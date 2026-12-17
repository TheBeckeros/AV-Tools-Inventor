using System;
using System.Collections.Generic;
using System.Linq;
using Inv = Inventor;
namespace AvInv.Modeling
{
    public static class ColorFeatures
    {
        internal static Inv.Asset Appearance(Inv.Application app, Inv.Document doc, string hex)
        {
            string name = "AV " + hex.ToUpperInvariant();
            Inv.Assets assets;
            if (doc is Inv.PartDocument part) assets = part.Assets;
            else if (doc is Inv.AssemblyDocument asm) assets = asm.Assets;
            else throw new UserError("Vzhled lze měnit v dílu nebo sestavě.");
            var rgb = Colors.HexToRgb(hex);
            foreach (Inv.Asset asset in assets)
            {
                if (asset.DisplayName != name || asset.AssetType != Inv.AssetTypeEnum.kAssetTypeAppearance) continue;
                try
                {
                    var color = ((Inv.ColorAssetValue)asset["generic_diffuse"]).Value;
                    if (color.Red == rgb[0] && color.Green == rgb[1] && color.Blue == rgb[2]) return asset;
                }
                catch { }
            }
            var created = assets.Add(Inv.AssetTypeEnum.kAssetTypeAppearance, "Generic", Type.Missing, name);
            ((Inv.ColorAssetValue)created["generic_diffuse"]).Value = app.TransientObjects.CreateColor((byte)rgb[0], (byte)rgb[1], (byte)rgb[2], 1);
            return created;
        }

        internal static void SetAssemblyFace(Inv.Application app, Inv.AssemblyDocument assembly, Inv.FaceProxy face, string hex)
        {
            // Assembly appearance overrides are supported only at the body/occurrence level.
            // A Finish appearance feature is Inventor's native per-face assembly appearance.
            var finishes = assembly.ComponentDefinition.Features.FinishFeatures;
            var asset = Appearance(app, (Inv.Document)assembly, hex);
            foreach (Inv.FinishFeature feature in finishes)
            {
                bool marker;
                try { marker = feature.AttributeSets.get_NameIsUsed("AVToolsBrush"); }
                catch(Exception ex) { throw new UserError("Identifikace Finish: " + ex.Message); }
                if (!marker) continue;
                Inv.FinishDefinition definition;
                List<object> entities;
                try { definition = feature.Definition; entities = InvUtil.Items(definition.IncludedEntities); }
                catch(Exception ex) { throw new UserError("Načtení definice Finish: " + ex.Message); }
                if (entities.Count != 1 || !(entities[0] is Inv.FaceProxy previous)) continue;
                bool sameFace;
                try { sameFace = InvUtil.Same(previous, face) ||
                    (InvUtil.Path(previous.ContainingOccurrence) == InvUtil.Path(face.ContainingOccurrence) &&
                     previous.NativeObject.TransientKey == face.NativeObject.TransientKey); }
                catch(Exception ex) { throw new UserError("Identifikace plochy Finish: " + ex.Message); }
                if (!sameFace) continue;
                try { definition = definition.Copy(); definition.Appearance = asset; }
                catch(Exception ex) { throw new UserError("Úprava barvy Finish: " + ex.Message); }
                try { feature.Definition = definition; }
                catch(Exception ex) { throw new UserError("Uložení barvy Finish: " + ex.Message); }
                return;
            }
            var included = app.TransientObjects.CreateObjectCollection(Type.Missing);
            included.Add(face);
            Inv.FinishDefinition created;
            try { created = finishes.CreateDefinition(included, null, Inv.FinishTypeEnum.kAppearanceFinishType, null, asset, null); }
            catch (Exception ex) { throw new UserError("Definice Finish: " + ex.Message); }
            Inv.FinishFeature result;
            try { result = finishes.Add(created); }
            catch (Exception ex) { throw new UserError("Vytvoření Finish: " + ex.Message); }
            try { result.AttributeSets.Add("AVToolsBrush", false); }
            catch (Exception ex) { throw new UserError("Označení Finish: " + ex.Message); }
        }

        static bool Uncolored(Inv.AppearanceSourceTypeEnum source) =>
            source == Inv.AppearanceSourceTypeEnum.kDefaultAppearance || source == Inv.AppearanceSourceTypeEnum.kMaterialAppearance ||
            source == Inv.AppearanceSourceTypeEnum.kPartAppearance;

        internal static void SetPart(Inv.Application app, Inv.PartDocument part, string hex)
        {
            part.ActiveAppearance = Appearance(app, (Inv.Document)part, hex);
        }

        static string File(Inv.PartDocument part)
        {
            if (!string.IsNullOrEmpty(part.FullFileName)) return part.FullFileName;
            return part.DisplayName;
        }

        // A mirrored derived part keeps its source document as a reference.
        static string PatternFile(Inv.PartDocument part)
        {
            try
            {
                var derived = part.ComponentDefinition.ReferenceComponents.DerivedPartComponents;
                if (derived.Count == 1 && derived[1].Definition is Inv.DerivedPartUniformScaleDef definition &&
                    definition.MirrorPlane != Inv.DerivedPartMirrorPlaneEnum.kDerivedPartNoMirrorPlane)
                    return derived[1].ReferencedDocumentDescriptor.ReferencedDocument is Inv.PartDocument source ? File(source) : derived[1].ReferencedDocumentDescriptor.FullDocumentName;
            }
            catch { }
            return File(part);
        }

        public static string RandomColors(Inv.Application app, PaletteOpts palette, ColorOpts options)
        {
            var doc = InvUtil.ModelDoc(app);
            if (!(doc is Inv.AssemblyDocument asm)) throw new UserError("Otevři sestavu.");
            var all = InvUtil.Leaves(asm.ComponentDefinition.Occurrences, !options.SkipHidden).ToList();
            var selection = InvUtil.Selection(doc).Select(InvUtil.Occurrence).Where(o => o != null).Select(InvUtil.Path).ToHashSet();
            if (selection.Count > 0) all = all.Where(o => selection.Any(s => InvUtil.Path(o) == s || InvUtil.Path(o).StartsWith(s + "/", StringComparison.Ordinal))).ToList();
            var byId = new Dictionary<string, Inv.ComponentOccurrence>();
            var parts = new List<PartInfo>();
            foreach (var occurrence in all)
            {
                if (!(occurrence.Definition.Document is Inv.PartDocument part)) continue;
                if (options.SkipToolbox && part.ComponentDefinition.IsContentMember) continue;
                if (options.Level == "part" && !part.IsModifiable) continue;
                var id = InvUtil.Path(occurrence);
                byId[id] = occurrence;
                string file = options.Patterns ? PatternFile(part) : File(part);
                parts.Add(new PartInfo { Id = id, File = file, Top = id.Split('/')[0], Config = occurrence.ActiveModelState ?? "", Instance = occurrence.IsPatternElement });
            }
            if (parts.Count == 0) return "Žádné součásti k obarvení podle nastavení.";
            var mirrored = parts.Where(p => p.File != File((Inv.PartDocument)byId[p.Id].Definition.Document)).Select(p => p.File).ToHashSet();
            var groups = Grouping.GroupParts(parts, options.Level == "part", options.Patterns, options.SameParts, options.BySubasm, mirrored);
            var colors = palette.Scale.Generate();
            var plan = Colors.Cycle(colors, groups.Count, new Random());
            int count = 0, kept = 0;
            var changedParts = new HashSet<string>();
            if (options.Level == "asm")
                InvUtil.Change(app, doc, "AV Barvy sestavy", () =>
                {
                    for (int i = 0; i < groups.Count; i++)
                    {
                        var rgb = plan[i];
                        var members = groups[i].Select(id => byId[id]).ToList();
                        var colored = options.OnlyUncolored ? members.Where(o => !Uncolored(o.AppearanceSourceType)).ToList() : new List<Inv.ComponentOccurrence>();
                        var remaining = members.Where(o => !colored.Contains(o)).ToList();
                        kept += colored.Count;
                        if (remaining.Count == 0) continue;
                        var asset = colored.Count > 0 ? colored[0].Appearance : Appearance(app, doc, Colors.RgbToHex(rgb[0], rgb[1], rgb[2]));
                        foreach (var o in remaining) { o.Appearance = asset; count++; }
                    }
                    return count;
                });
            else
                for (int i = 0; i < groups.Count; i++)
                {
                    var rgb = plan[i];
                    string hex = Colors.RgbToHex(rgb[0], rgb[1], rgb[2]);
                    var members = groups[i].Select(id => byId[id]).ToList();
                    foreach (var occurrence in members)
                    {
                        var part = (Inv.PartDocument)occurrence.Definition.Document;
                        string partKey = part.FullDocumentName;
                        if (options.OnlyUncolored && !changedParts.Contains(partKey) && (part.AppearanceSourceType == Inv.AppearanceSourceTypeEnum.kOverrideAppearance || members.Any(o => ((Inv.PartDocument)o.Definition.Document).FullDocumentName == partKey && !Uncolored(o.AppearanceSourceType)))) { kept++; continue; }
                        if (changedParts.Add(partKey))
                            InvUtil.Change(app, (Inv.Document)part, "AV Barva dílu", () => { SetPart(app, part, hex); return true; });
                        occurrence.AppearanceSourceType = Inv.AppearanceSourceTypeEnum.kPartAppearance;
                        count++;
                    }
                }
            InvUtil.Redraw(app);
            return "Obarveno " + count + " součástí, " + groups.Count + " barevných skupin. Ponecháno s barvou: " + kept + ".";
        }

        public static string ColorBodies(Inv.Application app, PaletteOpts palette, BodyOpts options)
        {
            var doc = InvUtil.ModelDoc(app);
            if (!(doc is Inv.PartDocument part)) throw new UserError("Otevři díl.");
            var selection = InvUtil.Selection(doc).Select(s => s is Inv.Face face ? face.Parent : s as Inv.SurfaceBody).Where(b => b != null).ToList();
            var bodies = new Dictionary<string, Inv.SurfaceBody>();
            var sizes = new List<Tuple<string, double, double, int>>();
            foreach (Inv.SurfaceBody body in part.ComponentDefinition.SurfaceBodies)
            {
                if (body.IsSolid != (options.BodyType == "solid") || (options.SkipHidden && !body.Visible)) continue;
                if (selection.Count > 0 && !selection.Any(s => InvUtil.Same(s, body))) continue;
                string id = bodies.Count.ToString();
                bodies[id] = body;
                double volume = body.IsSolid ? body.get_Volume(0.001) * 1e-6 : 0;
                double area = InvUtil.Items(body.Faces).Cast<Inv.Face>().Sum(f => f.Evaluator.Area) * 1e-4;
                sizes.Add(Tuple.Create(id, volume, area, body.Faces.Count));
            }
            if (sizes.Count == 0) return "Žádná tělesa k obarvení podle nastavení.";
            var groups = Grouping.GroupBodies(sizes, options.SameBodies);
            var colors = Colors.Cycle(palette.Scale.Generate(), groups.Count, new Random());
            int done = 0, keep = 0;
            InvUtil.Change(app, doc, "AV Barvy těles", () =>
            {
                for (int i = 0; i < groups.Count; i++)
                {
                    var rgb = colors[i];
                    var members = groups[i].Select(id => bodies[id]).ToList();
                    var colored = options.OnlyUncolored ? members.Where(b => !Uncolored(b.AppearanceSourceType)).ToList() : new List<Inv.SurfaceBody>();
                    var remaining = members.Where(b => !colored.Contains(b)).ToList();
                    keep += colored.Count;
                    if (remaining.Count == 0) continue;
                    var asset = colored.Count > 0 ? colored[0].Appearance : Appearance(app, doc, Colors.RgbToHex(rgb[0], rgb[1], rgb[2]));
                    foreach (var b in remaining) { b.Appearance = asset; done++; }
                }
                return true;
            });
            InvUtil.Redraw(app);
            return "Obarveno " + done + " těles, " + groups.Count + " barevných skupin. Ponecháno s barvou: " + keep + ".";
        }
    }
}
