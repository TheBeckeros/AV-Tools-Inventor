using System;
using I=Inventor;
namespace AvInv;
public static class PanTest {
    public static string Run(object raw) {
        I.Application app=(I.Application)raw;
        var doc=app.Documents.Add(I.DocumentTypeEnum.kPartDocumentObject);
        try {
            var view=app.ActiveView;
            var target=view.Camera.Target;
            var before=view.Camera.ModelToViewSpace(target);
            NavigationController.PanCamera(app,view,40,-20,1.25);
            var after=view.Camera.ModelToViewSpace(target);
            double dx=after.X-before.X,dy=after.Y-before.Y;
            if(Math.Abs(dx-50)>1||Math.Abs(dy+25)>1)throw new Exception($"dx={dx},dy={dy}");
            return $"Pan OK ({dx}, {dy})";
        }finally{doc.Close(true);}
    }
}
