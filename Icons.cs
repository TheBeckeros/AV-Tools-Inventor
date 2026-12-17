using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using Inv=Inventor;

namespace AvInv;

internal sealed class Icons : AxHost
{
    private Icons():base(""){}
    static object Make(string key, int size)
    {
        using var bitmap=new Bitmap(size,size);
        using var g=Graphics.FromImage(bitmap);
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.Clear(Color.FromArgb(238,246,251));
        {
            g.ScaleTransform(size/32f,size/32f);
            using var fill=new SolidBrush(Color.FromArgb(0,100,170));
            g.FillPolygon(fill,new Point[]{new(1,24),new(9,7),new(13,7),new(21,24),new(16,24),new(11,13),new(6,24)});
            g.FillPolygon(fill,new Point[]{new(14,7),new(19,7),new(23,17),new(27,7),new(32,7),new(25,24),new(22,24)});
        }
        return GetIPictureDispFromPicture(bitmap);
    }
    public static Inv.ButtonDefinition Add(Inv.ControlDefinitions defs,string id,string name,string internalName,string key,string tip,Inv.CommandTypesEnum type=Inv.CommandTypesEnum.kQueryOnlyCmdType)
    {
        try {
            return defs.AddButtonDefinition(name,internalName,type,id,tip,name,Make(key,16),Make(key,32),Inv.ButtonDisplayEnum.kAlwaysDisplayText);
        }catch(Exception e){
            Server.Log("Ikona "+key+": "+e.Message);
            return defs.AddButtonDefinition(name,internalName,type,id,tip,name,Type.Missing,Type.Missing,Inv.ButtonDisplayEnum.kAlwaysDisplayText);
        }
    }
}
