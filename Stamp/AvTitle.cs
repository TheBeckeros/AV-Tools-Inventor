using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.IO;
using System.Security;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using I = Inventor;

namespace AvInv
{
    public static class AvTitle
    {
        public const string DefinitionName = "AV 04 - 02";
        internal const string Tolerance = "Všeobecné tolerance";
        internal static readonly string[] Fields = {
            "Název", "Číslo", "Revize", "Druh", "Polotovar", Tolerance,
            "Projekt", "Číslo sestavy", "Ks na sestavu", "Vyhotovil", "Schválil", "Datum vydání"
        };
        internal static readonly string[] Formats = { "A4 V", "A4 H", "A3", "A2", "A1", "A0" };
        private const string UserProperties = "{D5CDD505-2E9C-101B-9397-08002B2CF9AE}";
        private const string DesignTracking = "{32853F0F-3444-11D1-9E93-0060B03C1CA6}";
        private const string Summary = "{F29F85E0-4FF9-1068-AB91-08002B27B3D9}";
        private static string Property(I.PropertySets propertySets, string set, object name)
        {
            try
            {
                var properties = propertySets[set];
                var property = name is int id ? properties.ItemByPropId[id] : properties[name];
                return Convert.ToString(property.Value, CultureInfo.CurrentCulture) ?? "";
            }
            catch (Exception) { return ""; }
        }
        internal static string Read(I.DrawingDocument document, string field)
            => Property(document.PropertySets, UserProperties, "AV " + field);
        internal static void Write(I.DrawingDocument document, string field, string value)
        {
            var properties = document.PropertySets[UserProperties];
            I.Property property = null;
            try { property = properties["AV " + field]; } catch (System.Runtime.InteropServices.COMException) { }
            if (property == null) properties.Add(value, "AV " + field);
            else if (!String.Equals(Convert.ToString(property.Value), value, StringComparison.Ordinal)) property.Value = value;
        }
        internal static I.DrawingDocument Require(I.Application app)
        {
            return app.ActiveDocument as I.DrawingDocument ?? throw new InvalidOperationException("Nejdřív otevři výkres Inventoru.");
        }
        internal static bool IsAvTitle(I.Sheet sheet) => sheet.TitleBlock != null && sheet.TitleBlock.Definition.Name == DefinitionName;
        public static bool HasAvTitle(dynamic document) => document is I.DrawingDocument drawing && IsAvTitle(drawing.ActiveSheet);
        private static object Model(I.Sheet sheet)
        {
            if (sheet.DrawingViews.Count == 0) return null;
            try
            {
                I.DrawingView view = sheet.DrawingViews[1];
                return view.ReferencedDocumentDescriptor.ReferencedDocument;
            }
            catch (System.Runtime.InteropServices.COMException) { return null; }
        }
        internal static string Value(I.DrawingDocument document, I.Sheet sheet, string field)
        {
            var value = Read(document, field);
            if (value.Length > 0) return value;
            if (Fields.Contains(field)) { value = AvPreferences.TitleDefault(field); if (value.Length>0) return value; }
            var model = Model(sheet);
            switch (field)
            {
                case "Název":
                    return (model == null ? Property(document.PropertySets, Summary, 2) : Property(((I.Document)model).PropertySets, Summary, 2));
                case "Číslo":
                    return model == null ? Property(document.PropertySets, DesignTracking, 5) : Property(((I.Document)model).PropertySets, DesignTracking, 5);
                case "Revize":
                    return Property(document.PropertySets, Summary, 9);
                case "Projekt":
                    return model == null ? Property(document.PropertySets, DesignTracking, 7) : Property(((I.Document)model).PropertySets, DesignTracking, 7);
                case "Vyhotovil": return Property(document.PropertySets, Summary, 4);
                case "Druh": return model is I.AssemblyDocument ? "Výkres sestavy" : model is I.PartDocument ? "Výkres dílu" : "";
                case "Datum vydání": return DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                case "Materiál":
                    try { return model is I.PartDocument part ? part.ActiveMaterial.DisplayName : ""; }
                    catch (Exception) { return ""; }
                case "Čistá hmotnost":
                    try
                    {
                        if (model is I.PartDocument p) return p.ComponentDefinition.MassProperties.Mass.ToString("0.###", CultureInfo.CurrentCulture);
                        if (model is I.AssemblyDocument a) return a.ComponentDefinition.MassProperties.Mass.ToString("0.###", CultureInfo.CurrentCulture);
                    }
                    catch (Exception) { }
                    return "";
                case "Měřítko": return sheet.DrawingViews.Count == 0 ? "" : sheet.DrawingViews[1].ScaleString;
                case "List":
                    int count = 0, index = 0;
                    foreach (I.Sheet item in document.Sheets)
                    {
                        if (!item.ExcludeFromCount) count++;
                        if (item.InternalName == sheet.InternalName) index = sheet.ExcludeFromCount ? 0 : count;
                    }
                    return index == 0 ? "–" : index + " / " + count;
                default: return "";
            }
        }
        internal static void Transaction(I.Application app, I.DrawingDocument doc, string name, Action change)
        {
            var tx = app.TransactionManager.StartTransaction((I._Document)(object)doc, name);
            try { change(); doc.Update(); tx.End(); }
            catch { tx.Abort(); throw; }
        }
        private static IEnumerable<(I.TextBox Box, string Field)> Prompts(I.TitleBlockDefinition definition)
        {
            foreach (I.TextBox box in definition.Sketch.TextBoxes)
            {
                var match = Regex.Match(box.FormattedText, @"<Prompt(?:\s[^>]*)?>([^<]*)</Prompt>", RegexOptions.IgnoreCase);
                if (match.Success) yield return (box, System.Net.WebUtility.HtmlDecode(match.Groups[1].Value));
            }
        }
        internal static void UpdateTitles(I.DrawingDocument document)
        {
            foreach (I.Sheet sheet in document.Sheets)
            {
                if (!IsAvTitle(sheet)) continue;
                var title = sheet.TitleBlock;
                foreach (var prompt in Prompts(title.Definition))
                {
                    string data = Value(document, sheet, prompt.Field);
                    if (title.GetResultText(prompt.Box) != data) title.SetPromptResultText(prompt.Box, data);
                }
            }
        }
        public static void SetTolerance(dynamic document, string value)
        {
            I.DrawingDocument doc = (I.DrawingDocument)document;
            if (!IsAvTitle(doc.ActiveSheet)) throw new InvalidOperationException("Aktivní list nemá razítko AV.");
            Transaction((I.Application)doc.Parent, doc, "AV – všeobecné tolerance", () => {
                Write(doc, Tolerance, value);
                UpdateTitles(doc);
            });
        }
        internal static void ApplyFormat(I.Application app, I.DrawingDocument document, I.Sheet sheet, string format)
        {
            int[] horizontalZones = { 4,6,8,12,16,24 }, verticalZones = { 6,4,6,8,12,16 };
            int i = Array.IndexOf(Formats, format);
            if (i < 0) throw new ArgumentException("Neplatný formát listu.");
            if (!document.StylesManager.ActiveStandardStyle.FirstAngleProjection)
                throw new InvalidOperationException("Razítko AV používá evropské promítání. Nejprve nastav 1. kvadrant v aktivním standardu výkresu (ISO)." );
            var sizes = new[] { I.DrawingSheetSizeEnum.kA4DrawingSheetSize,I.DrawingSheetSizeEnum.kA4DrawingSheetSize,
                I.DrawingSheetSizeEnum.kA3DrawingSheetSize,I.DrawingSheetSizeEnum.kA2DrawingSheetSize,
                I.DrawingSheetSizeEnum.kA1DrawingSheetSize,I.DrawingSheetSizeEnum.kA0DrawingSheetSize };
            var definition = EnsureDefinition(app, document);
            sheet.Size = sizes[i];
            sheet.Orientation = i == 0 ? I.PageOrientationTypeEnum.kPortraitPageOrientation : I.PageOrientationTypeEnum.kLandscapePageOrientation;
            sheet.Border?.Delete();
            sheet.AddDefaultBorder(horizontalZones[i], I.BorderLabelModeEnum.kBorderLabelModeNumeric,
                verticalZones[i], I.BorderLabelModeEnum.kBorderLabelModeAlphabetical, false, true, true, 1.0,1.0,2.0,1.0);
            sheet.TitleBlock?.Delete();
            string[] values = Prompts(definition).Select(p => string.IsNullOrEmpty(Value(document, sheet, p.Field)) ? " " : Value(document, sheet, p.Field)).ToArray();
            try { sheet.AddTitleBlock(DefinitionName, (int)I.TitleBlockLocationEnum.kBottomRightPosition, values); }
            catch (ArgumentException) { sheet.AddTitleBlock(DefinitionName, Type.Missing, values); }
            var bounds = sheet.TitleBlock.RangeBox;
            if (Math.Abs(bounds.MaxPoint.X - (sheet.Width - 1)) > .1 || Math.Abs(bounds.MinPoint.Y - 1) > .1)
                throw new InvalidOperationException("Inventor umístil razítko mimo pravý dolní roh rámečku AV.");
            UpdateTitles(document);
        }
        private static I.TitleBlockDefinition EnsureDefinition(I.Application app, I.DrawingDocument doc)
        {
            foreach (I.TitleBlockDefinition existing in doc.TitleBlockDefinitions)
                if (existing.Name == DefinitionName) return existing;
            var definition = doc.TitleBlockDefinitions.Add(DefinitionName);
            definition.Edit(out I.DrawingSketch sketch);
            try
            {
                I.Point2d Point(double x, double y) => app.TransientGeometry.CreatePoint2d(x / 10, y / 10);
                void Line(double x, double y, double u, double v, double lineWidth = .35)
                {
                    var line = sketch.SketchLines.AddByTwoPoints(Point(x,y), Point(u,v));
                    line.LineWeight = lineWidth / 10;
                }
                void Text(double x, double y, double width, double height, string value, double fontHeight, bool center = false, bool bold = false, bool prompt = false)
                {
                    string escaped = SecurityElement.Escape(value);
                    if (prompt) escaped = "<Prompt>" + escaped + "</Prompt>";
                    string styleName = "AV04 " + fontHeight.ToString("0.##", CultureInfo.InvariantCulture) + (bold ? " Bold" : "");
                    var style = doc.StylesManager.TextStyles.Cast<I.TextStyle>().FirstOrDefault(t => t.Name == styleName);
                    if (style == null)
                    {
                        style = (I.TextStyle)doc.StylesManager.TextStyles[1].Copy(styleName);
                        style.Font = "Segoe UI";
                        style.FontSize = fontHeight/10;
                        style.Bold = bold;
                        style.Italic = false;
                        style.Underline = false;
                        style.WidthScale = 1.0;
                    }
                    I.TextBox box;
                    try { box = sketch.TextBoxes.AddByRectangle(Point(x,y), Point(x+width,y+height), escaped, style); }
                    catch(Exception ex) { throw new ArgumentException("AV text " + value,ex); }
                    box.HorizontalJustification = center ? I.HorizontalTextAlignmentEnum.kAlignTextCenter : I.HorizontalTextAlignmentEnum.kAlignTextLeft;
                    box.VerticalJustification = I.VerticalTextAlignmentEnum.kAlignTextMiddle;
                    box.SingleLineText = true;
                }
                void Cell(double x, double end, double y, double top, string key, string label = null, bool center=false, double height=3, string literal=null)
                {
                    Text(x+1.85,top-5,end-x-3.7,4,(label??key).ToUpperInvariant().Replace("[KG]","[kg]"),1.85,center);
                    Text(x+1.85,y+1,end-x-3.7,top-y-6,literal??key,height,center,top==58,literal==null);
                }
                Line(0,0,180,0,.7); Line(180,0,180,58,.7); Line(180,58,0,58,.7); Line(0,58,0,0,.7);
                foreach (double y in new[] {12.0,24,37}) Line(0,y,180,y,y==37?.5:.35);
                foreach (var v in new[] {(25,37,58),(90,0,58),(46,0,37),(136,0,37),(116,12,24),(160,12,58)}) Line(v.Item1,v.Item2,v.Item1,v.Item3);
                Line(162,16.2,169.2,14.4,.5); Line(162,19.8,169.2,21.6,.5); Line(162,16.2,162,19.8,.5); Line(169.2,14.4,169.2,21.6,.5);
                foreach (double radius in new[] {3.6,1.8}) sketch.SketchCircles.AddByCenterRadius(Point(174.4,18),radius/10).LineWeight=.05;
                foreach (var pair in new[] {(161.0,164.8),(165.32,165.68),(166.2,170),(170.52,170.88),(171.4,175.2),(175.72,176.08),(176.6,179)}) Line(pair.Item1,18,pair.Item2,18,.18);
                foreach (var pair in new[] {(13.3,14.92),(15.44,15.8),(16.32,19.68),(20.2,20.56),(21.08,22.7)}) Line(174.4,pair.Item1,174.4,pair.Item2,.18);
                var polygons = new[] {
                    new[] {(0.0,0.0),(4.5,9),(6.9,9),(11.4,0),(8.7,0),(5.7,6.25),(2.7,0)},
                    new[] {(8.05,9.0),(10.75,9),(13.75,2.75),(16.75,9),(19.45,9),(14.95,0),(12.55,0)},
                    new[] {(4.28,.05),(5.7,2.95),(7.12,.05)}
                };
                foreach (var poly in polygons)
                {
                    for (int i=0;i<poly.Length;i++) { var a=poly[i];var b=poly[(i+1)%poly.Length];Line(2.775+a.Item1,45.25+a.Item2,2.775+b.Item1,45.25+b.Item2,.5); }
                    for (int j=1;j<26;j++)
                    {
                        double yy=j*.35; var cuts=new List<double>();
                        for(int k=0;k<poly.Length;k++) {var a=poly[k];var b=poly[(k+1)%poly.Length];if(Math.Min(a.Item2,b.Item2)<=yy&&yy<Math.Max(a.Item2,b.Item2))cuts.Add(a.Item1+(b.Item1-a.Item1)*(yy-a.Item2)/(b.Item2-a.Item2));}
                        cuts.Sort(); for(int k=0;k+1<cuts.Count;k+=2)if(cuts[k+1]-cuts[k]>.2)Line(2.775+cuts[k],45.25+yy,2.775+cuts[k+1],45.25+yy,.5);
                    }
                }
                Text(1,39,23,4,"A V   T O O L S",1.8,true,true);
                Cell(25,90,37,58,"Název",height:5.3); Cell(90,160,37,58,"Číslo","Číslo výkresu",true,6.2); Cell(160,180,37,58,"Revize",center:true,height:6.2);
                Cell(0,46,24,37,"Materiál"); Cell(46,90,24,37,"Polotovar"); Cell(90,136,24,37,Tolerance,height:2.8); Cell(136,160,24,37,"Čistá hmotnost","Hmotnost [kg]"); Cell(160,180,24,37,"List",center:true);
                Cell(0,46,12,24,"Projekt","Projekt / zakázka"); Cell(46,90,12,24,"Číslo sestavy","Nadřazená sestava"); Cell(90,116,12,24,"Ks na sestavu"); Cell(116,136,12,24,"Měřítko",center:true); Cell(136,160,12,24,"Jednotky",center:true,literal:"mm");
                Cell(0,46,0,12,"Druh","Druh dokumentu"); Cell(46,90,0,12,"Vyhotovil"); Cell(90,136,0,12,"Schválil"); Cell(136,180,0,12,"Datum vydání","Vydáno");
                definition.ExitEdit(true);
            }
            catch { definition.ExitEdit(false); throw; }
            return definition;
        }
    }
}
