using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Reflection;
using Inv=Inventor;
using AvInv.Modeling;
public static class AVInventorModelingSmoke
{
    static int checks;
    static List<string> messages = new List<string>();
    static void Check(bool success, string name) { if (!success) throw new Exception(name); checks++; messages.Add("OK " + name); }
    static void Tick(Job job) => typeof(Job).GetMethod("Tick", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(job, null);
    public static string Run(object raw)
    {
        checks=0;
        messages.Clear();
        Inv.Application app = (Inv.Application)raw;
        Inv.Document original = app.ActiveDocument as Inv.Document;
        Inv.PartDocument part = null;
        Inv.AssemblyDocument asm = null;
        string file = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "AVInventorSmoke-" + Guid.NewGuid().ToString("N") + ".ipt");
        try
        {
            part = (Inv.PartDocument)app.Documents.Add(Inv.DocumentTypeEnum.kPartDocumentObject, "", true);
            Inv.Document pd = (Inv.Document)part;
            var def = part.ComponentDefinition;
            var tg = app.TransientGeometry;
            var sk = def.Sketches.Add(def.WorkPlanes[3], false);
            sk.SketchCircles.AddByCenterRadius(tg.CreatePoint2d(0,0), 2);
            sk.SketchCircles.AddByCenterRadius(tg.CreatePoint2d(0,0), 0.5);
            var profile = sk.Profiles.AddForSolid(true, Type.Missing, Type.Missing);
            var ext = def.Features.ExtrudeFeatures.CreateExtrudeDefinition(profile, Inv.PartFeatureOperationEnum.kNewBodyOperation);
            ext.SetDistanceExtent(1.0, Inv.PartFeatureExtentDirectionEnum.kPositiveExtentDirection);
            def.Features.ExtrudeFeatures.Add(ext);
            var body = def.SurfaceBodies[1];
            Check(body.IsSolid && def.SurfaceBodies.Count == 1, "ring part");
            var visibility = Visibility.Read(pd);
            Check(visibility.Any(v => v.Group == "planes") && visibility.Any(v => v.Group == "bodies"), "visibility enumeration");
            var plane = visibility.First(v => v.Group == "planes");
            Check(Visibility.Set(pd,new[] {plane.Key}, !plane.Visible, visibility) == 1,"visibility setting");
            Check(Visibility.Read(pd).First(v => v.Key == plane.Key).Visible != plane.Visible,"visibility changed");
            var paintOpts = new PaintOpts { Empty = "whole", SaveProp = true, Estimate = true };
            string area = ToolFeatures.PaintArea(app, paintOpts);
            messages.Add(area);
            Check(area.Contains(Fmt.Num((2*Math.PI*2+2*Math.PI*.5 + 2*Math.PI*(4-.25))*100, 1)), "paint area cm² to mm²");
            paintOpts.HolesMm=12;
            string areaWithout=ToolFeatures.PaintArea(app, paintOpts);
            messages.Add(areaWithout);
            Check(areaWithout.Contains(Fmt.Num((2*Math.PI*2 + 2*Math.PI*(4-.25))*100, 1)),"small bore surface omitted");
            var palette = new PaletteOpts { Scale = ColorScale.FromPreset(new[] { "#FF0000", "#EA0000", "#CD0000" }) };
            var palette2 = new PaletteOpts { Scale = ColorScale.FromPreset(new[] { "#0020FF", "#0055CF", "#0000A0" }) };
            messages.Add(ColorFeatures.ColorBodies(app,palette,new BodyOpts()));
            Check(body.Appearance.DisplayName.StartsWith("AV #"),"appearance asset on body");
            string oldBodyAppearance = body.Appearance.DisplayName;
            messages.Add(ColorFeatures.ColorBodies(app,palette2,new BodyOpts{OnlyUncolored=true}));
            Check(body.Appearance.DisplayName==oldBodyAppearance,"uncolored-only retains body appearance");
            messages.Add(ColorFeatures.ColorBodies(app,palette2,new BodyOpts()));
            Check(body.Appearance.DisplayName!=oldBodyAppearance,"recolor body");
            using(var brush = new BrushJob(new BrushOpts{Target="face",Color="#1166CC"})) {
                brush.Start(app);
                Check(brush.Running, "brush started");
                var f=body.Faces[1];
                pd.SelectSet.Select(f);
                Tick(brush);
                Check(brush.Count==1 && f.Appearance.DisplayName=="AV #1166CC","brush face: "+brush.Message);
            }
            part.SaveAs(file, false);
            asm=(Inv.AssemblyDocument)app.Documents.Add(Inv.DocumentTypeEnum.kAssemblyDocumentObject,"",true);
            var ac=asm.ComponentDefinition;
            var identity=tg.CreateMatrix();
            var a=ac.Occurrences.Add(file,identity);
            var second=tg.CreateMatrix();
            second.SetTranslation(tg.CreateVector(6,0,0), false);
            var b=ac.Occurrences.Add(file,second);
            messages.Add(ColorFeatures.RandomColors(app,palette,new ColorOpts{Level="asm",SameParts=true,SkipToolbox=false}));
            Check(a.Appearance.DisplayName.StartsWith("AV #") && a.Appearance.DisplayName==b.Appearance.DisplayName,"same component appearance grouping");
            string oldOccurrenceAppearance = a.Appearance.DisplayName;
            messages.Add(ColorFeatures.RandomColors(app,palette2,new ColorOpts{Level="asm",SameParts=true,SkipToolbox=false,OnlyUncolored=true}));
            Check(a.Appearance.DisplayName==oldOccurrenceAppearance && b.Appearance.DisplayName==oldOccurrenceAppearance,"uncolored-only retains occurrence appearance");
            messages.Add(ColorFeatures.RandomColors(app,palette2,new ColorOpts{Level="asm",SameParts=true,SkipToolbox=false}));
            Check(a.Appearance.DisplayName!=oldOccurrenceAppearance && a.Appearance.DisplayName==b.Appearance.DisplayName,"recolor occurrences");
            string newOccurrenceAppearance = a.Appearance.DisplayName;
            b.AppearanceSourceType = Inv.AppearanceSourceTypeEnum.kPartAppearance;
            messages.Add(ColorFeatures.RandomColors(app,palette,new ColorOpts{Level="asm",SameParts=true,SkipToolbox=false,OnlyUncolored=true}));
            Check(a.Appearance.DisplayName==newOccurrenceAppearance && b.Appearance.DisplayName==newOccurrenceAppearance,"uncolored-only copies same group's existing appearance");
            var ad=(Inv.Document)asm;
            using(var brush = new BrushJob(new BrushOpts{Target="component",Color="#DA8633"})) {
                brush.Start(app); ad.SelectSet.Select(a); Tick(brush);
                Check(brush.Count==1 && a.Appearance.DisplayName=="AV #DA8633","brush occurrence: "+brush.Message);
            }
            var face=body.Faces[1];
            string faceBefore = face.Appearance.DisplayName;
            a.CreateGeometryProxy(face,out object proxyObj);
            var proxy=(Inv.FaceProxy)proxyObj;
            using(var brush = new BrushJob(new BrushOpts{Target="face",FaceLevel="asm",Color="#D0EDC0"})) {
                brush.Start(app); ad.SelectSet.Select(proxy); Tick(brush);
                var finishes=ac.Features.FinishFeatures;
                Check(brush.Count==1 && finishes.Count==1 && finishes[1].Definition.Appearance.DisplayName=="AV #D0EDC0" && face.Appearance.DisplayName==faceBefore,"brush assembly face as native Finish: "+brush.Message);
                brush.Opts.Color="#DEEEA0";
                ad.SelectSet.Select(proxy); Tick(brush);
                Check(brush.Count==2 && finishes.Count==1 && finishes[1].Definition.Appearance.DisplayName=="AV #DEEEA0" && face.Appearance.DisplayName==faceBefore,"recolor assembly face on existing Finish: "+brush.Message);
            }
            using(var brush = new BrushJob(new BrushOpts{Target="face",FaceLevel="part",Color="#95C8B3"})) {
                brush.Start(app); ad.SelectSet.Select(proxy); Tick(brush);
                Check(brush.Count==1 && face.Appearance.DisplayName=="AV #95C8B3","brush native part face: "+brush.Message);
            }
            using(var brush = new BrushJob(new BrushOpts{Target="part",Color="#228899"})) {
                brush.Start(app); ad.SelectSet.Select(a); Tick(brush);
                Check(brush.Count==1 && part.ActiveAppearance.DisplayName=="AV #228899","brush native part: "+brush.Message);
            }
            messages.Add(ColorFeatures.RandomColors(app,palette,new ColorOpts{Level="part",SameParts=true,SkipToolbox=false}));
            Check(part.ActiveAppearance.DisplayName!="AV #228899","recolor native part");
            var assemblyVisibility=Visibility.Read((Inv.Document)asm);
            Check(assemblyVisibility.Count(i=>i.Group=="components")==2,"assembly visibility read");
            Check(Visibility.HideSmall((Inv.Document)asm,100)==2,"hide two small components");
            Check(!a.Visible && !b.Visible,"assembly visibility changed");
            return checks+" checks passed\n"+string.Join("\n",messages);
        }
        catch(Exception ex){ return checks+" checks passed\n"+string.Join("\n",messages)+"\nFAIL "+ex.ToString();}
        finally {
            try { if(asm!=null) asm.Close(true); } catch{}
            try { if(part!=null) part.Close(true); } catch{}
            try { if(original!=null) original.Activate(); } catch{}
            try { if(File.Exists(file)) File.Delete(file); } catch{}
        }
    }
}
