using System;
using System.Linq;
using I=Inventor;
namespace AvInv;

// Create document-local copies. Existing ISO library styles remain intact.
public static class Profile
{
    const string Name="AV ČSN ISO 2026";
    public static void ApplyCom(object app,object doc)=>Apply((I.Application)app,(I.DrawingDocument)doc);
    public static void Apply(I.Application app,I.DrawingDocument doc)
    {
        var styles=doc.StylesManager;
        var iso=styles.StandardStyles.Cast<I.DrawingStandardStyle>().FirstOrDefault(s=>s.InternationalStandardReference==I.DraftingStandardEnum.kISO_DraftingStandard);
        if(iso==null)throw new InvalidOperationException("V dokumentu chybí norma ISO. Použij šablonu ISO.");
        var tx=app.TransactionManager.StartTransaction((I._Document)doc,Name);
        try {
            var av=styles.StandardStyles.Cast<I.DrawingStandardStyle>().FirstOrDefault(s=>s.Name==Name)??(I.DrawingStandardStyle)iso.Copy(Name);
            av.FirstAngleProjection=true;
            av.LinearUnits=I.UnitsTypeEnum.kMillimeterLengthUnits;
            styles.ActiveStandardStyle=av;
            var units=doc.UnitsOfMeasure;
            units.LengthUnits=I.UnitsTypeEnum.kMillimeterLengthUnits;
            units.AngleUnits=I.UnitsTypeEnum.kDegreeAngleUnits;
            units.MassUnits=I.UnitsTypeEnum.kKilogramMassUnits;
            var defaults=styles.ObjectDefaultsStyles.Cast<I.ObjectDefaultsStyle>().FirstOrDefault(s=>s.Name==Name)??(I.ObjectDefaultsStyle)av.ActiveObjectDefaults.Copy(Name);
            var text=styles.TextStyles.Cast<I.TextStyle>().FirstOrDefault(s=>s.Name==Name)??(I.TextStyle)defaults.GeneralNoteStyle.Copy(Name);
            text.Font="ISOCPEUR";
            text.FontSize=.35;
            var dim=styles.DimensionStyles.Cast<I.DimensionStyle>().FirstOrDefault(s=>s.Name==Name)??(I.DimensionStyle)defaults.LinearDimensionStyle.Copy(Name);
            dim.LinearUnits=I.UnitsTypeEnum.kMillimeterLengthUnits;
            dim.AlternateUnitsDisplay=false;
            dim.OriginOffset=.28;
            dim.Extension=.28;
            dim.PartOffset=1;
            dim.Spacing=.7;
            dim.LineWeight=.035;
            dim.TextStyle=text;
            var surface=styles.SurfaceTextureStyles.Cast<I.SurfaceTextureStyle>().FirstOrDefault(s=>s.Name==Name)??(I.SurfaceTextureStyle)defaults.SurfaceTextureStyle.Copy(Name);
            surface.StandardReferenceType=I.SurfaceTextureStandardReferenceTypeEnum.kISO2192012021Standard;
            defaults.SurfaceTextureStyle=surface;
            defaults.GeneralNoteStyle=text;
            defaults.LinearDimensionStyle=dim;
            defaults.AngularDimensionStyle=dim;
            defaults.DiameterDimensionStyle=dim;
            defaults.RadialDimensionStyle=dim;
            av.ActiveObjectDefaults=defaults;
            tx.End();
        }catch{tx.Abort();throw;}
    }
}
