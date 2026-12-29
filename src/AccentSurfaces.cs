// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    internal const double MangoRail=55;
    private static readonly Brush Sun=ColorOf("#FFCA43"),Seafoam=ColorOf("#6BEACB"),
        Apricot=ColorOf("#FFDAA5"),SandCount=ColorOf("#93F2D4");
    private static readonly Pen SunRim=Stroke(ColorOf("#D9991D"),1),
        SeafoamRim=Stroke(ColorOf("#129F80"),1.1),
        Grooves=Stroke(ColorOf("#C96C83"),.7),Etching=Stroke(ColorOf("#41FFC0C8"),.55);
    internal static readonly SolidColorBrush Wine=ColorOf("#801B37"),Ivory=ColorOf("#FFF6EA"),
        Rose=ColorOf("#F5D6DA"),Digital=ColorOf("#003B34");
    private Brush RecordBadge()
    {
        double split=ResultBand/(double)(BadgeBand+2*CountPitch);
        return Freeze(new LinearGradientBrush(new GradientStopCollection
        {
            new(Paper.Color,0),new(Paper.Color,split),new(Wine.Color,split),new(Wine.Color,1)
        },90));
    }
    private static readonly Brush Dots=Freeze(new DrawingBrush(
        new GeometryDrawing(ColorOf("#58CDAA"),null,new RectangleGeometry(new Rect(0,0,1.55,1.2))))
    {
        ViewboxUnits=BrushMappingMode.Absolute,Viewbox=new(0,0,4,1.2),
        ViewportUnits=BrushMappingMode.Absolute,Viewport=new(0,0,4,1.2),TileMode=TileMode.Tile
    });
    internal Brush RowRule(bool done)=>Kind switch
    {
        SkinKind.Sand=>Dots,
        SkinKind.Vinyl when done=>Etching.Brush,
        _=>Edge
    };
    private (SolidColorBrush ink,SolidColorBrush shade) RequestColors()=>Layout switch
    {
        SkinKind.Cloud=>(ColorOf("#354FC1"),ColorOf("#EAF0FF")),
        SkinKind.Ink=>(Blue,ColorOf("#FAEDE2")),
        SkinKind.Silver=>(ColorOf("#AC330B"),ColorOf("#F3EDE9")),
        SkinKind.Robot=>(Blue,ColorOf("#E7F5FF")),
        SkinKind.Orbit=>(ColorOf("#5030AB"),ColorOf("#F0EBFF")),
        SkinKind.Mango=>(ColorOf("#874206"),ColorOf("#FFF3D6")),
        SkinKind.Sand=>(Blue,ColorOf("#E0FAF1")),
        SkinKind.Vinyl=>(Blue,ColorOf("#FCE3E9")),
        SkinKind.Cinema=>(ColorOf("#AD2A12"),ColorOf("#FFEDE6")),
        SkinKind.Express when Journey!=null=>(Blue,Tint),
        SkinKind.Express=>(ColorOf("#B40728"),ColorOf("#FFEBEE")),
        SkinKind.Calico=>(ColorOf("#9B2353"),ColorOf("#FFEAF3")),
        SkinKind.Honey=>(Blue,ColorOf("#FFF3CE")),
        SkinKind.Polar=>(Blue,ColorOf("#E7F3FF")),
        SkinKind.Knight when banner!=null=>(Blue,Tint),
        SkinKind.Knight=>(ColorOf("#A01F21"),ColorOf("#FFF4DE")),
        SkinKind.Jester=>(Blue,ColorOf("#462864")),
        SkinKind.Lion=>(Blue,ColorOf("#FFF2D4")),
        SkinKind.Wizard=>(ColorOf("#E0C8FF"),ColorOf("#312855")),
        SkinKind.Ghost=>(Blue,ColorOf("#213953")),
        SkinKind.RoyalSeal=>(Blue,ColorOf("#F5E3C6")),
        _=>(Blue,Tint)
    };
    // Keep the rail visible behind the icon, on the same axis as running rows.
    internal Brush RequestFill=>Layout is not (SkinKind.Mango or SkinKind.Knight)?RequestShade:Freeze(new LinearGradientBrush(
        Colors.Transparent,RequestShade.Color,new Point(MangoRail-8,0),new Point(MangoRail-7,0))
        {MappingMode=BrushMappingMode.Absolute});

    // Packaged with the app so the numeric face survives a machine change and
    // time captions stay selectable, accessible WPF text at every DPI.
    internal static readonly FontFamily GridDigits=new(new Uri("pack://application:,,,/"),
        "./ALsTaskPulse;component/Assets/#Pulse Grid, Cascadia Mono, Microsoft YaHei UI");
    private static readonly FontFamily RecordDigits=new("Cambria, Georgia, Microsoft YaHei UI");
    internal static void UseGridDigits(TextBlock label,double size)
    {
        label.FontFamily=GridDigits;label.FontWeight=FontWeights.Normal;label.FontSize=size;
    }
    internal static void UseRecordDigits(TextBlock label,double size)
    {
        label.FontFamily=RecordDigits;label.FontWeight=FontWeights.Bold;label.FontSize=size;
        Typography.SetNumeralStyle(label,FontNumeralStyle.Lining);
    }

    private void DrawScreen(DrawingContext dc,Rect r)
    {
        // Clamp the returns in each stepped corner as the drawer closes.
        double s=Math.Min(3.5,Math.Min(r.Height,r.Width)/4);
        double x=r.Left,y=r.Top,b=r.Bottom,z=r.Right;
        var shape=new StreamGeometry();
        using(var path=shape.Open())
        {
            path.BeginFigure(new(x+2*s,y),true,true);
            void L(double a,double h)=>path.LineTo(new(a,h),true,false);
            L(z-2*s,y);L(z-2*s,y+s);L(z-s,y+s);L(z-s,y+2*s);L(z,y+2*s);
            L(z,b-2*s);L(z-s,b-2*s);L(z-s,b-s);L(z-2*s,b-s);L(z-2*s,b);
            L(x+2*s,b);L(x+2*s,b-s);L(x+s,b-s);L(x+s,b-2*s);L(x,b-2*s);
            L(x,y+2*s);L(x+s,y+2*s);L(x+s,y+s);L(x+2*s,y+s);
        }
        dc.DrawGeometry(Paper,SeafoamRim,Freeze(shape));
    }

    // The shared section boundary follows the actual scroll extent through
    // folding and reversals. Leave the header and running items on light paper.
    internal static void DrawRecordFooter(DrawingContext dc,double top,double bottom,double width)
    {
        double inset=Frames[SkinKind.Vinyl].Thickness;
        double y=top-4,h=bottom+9-inset-y;
        var panel=new Rect(inset-8,y-20,width+16-2*inset,h+20);
        dc.PushClip(new RectangleGeometry(new Rect(panel.Left,y,panel.Width,h)));
        dc.PushClip(new RectangleGeometry(panel,20-inset,20-inset));
        dc.DrawRectangle(Wine,null,panel);
        var center=new Point(width-34,bottom+42);
        for(int radius=58;radius<=104;radius+=9)
            dc.DrawEllipse(null,Etching,center,radius,radius);
        dc.Pop();dc.Pop();
    }
}
