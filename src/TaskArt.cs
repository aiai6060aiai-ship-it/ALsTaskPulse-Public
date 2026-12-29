// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

// One frozen 32 DIP drawing per symbol. Movable parts share its original
// geometry and brushes, even when different tasks are on different frames.
internal sealed partial class TaskArt
{
    private DrawingContext dc;
    private TaskArt(DrawingContext context)=>dc=context;
    internal enum Mark { Reply, Authorize, Failure, Complete, Pin, Gear, History }
    internal static Mark For(Signal state)=>state switch
    {
        Signal.Input=>Mark.Reply,Signal.Approval=>Mark.Authorize,
        Signal.Error=>Mark.Failure,_=>Mark.Complete
    };
    private static readonly Dictionary<DrawingGroup,int> parts=[];
    private void Part(int slot,Action paint)
    {
        var layer=new DrawingGroup();
        var parent=dc;
        using(var child=layer.Open())
        {
            dc=child;
            paint();
            dc=parent;
        }
        parts.Add(layer,slot);
        dc.DrawDrawing(layer);
    }
    private static readonly Dictionary<(SkinKind,Mark),DrawingImage> cache=[];
    internal static DrawingImage Get(SkinKind kind,Mark mark)
    {
        if(cache.TryGetValue((kind,mark),out var image))return image;
        var group=new DrawingGroup();
        using(var context=group.Open())
        {
            context.DrawRectangle(Brushes.Transparent,null,new(0,0,32,32));
            var art=new TaskArt(context);
            if(mark is Mark.Pin or Mark.Gear or Mark.History)art.Tool(kind.IsGilded()?SkinKind.RoyalSeal:kind.LayoutKind(),mark,kind);
            else if(kind.IsJourney()&&mark==Mark.Complete)JourneyCatalog.Get(kind).Draw(context,GlyphRole.Complete,0,0,false);
            else if(kind.IsBanner())art.BannerNotice(BannerArt.Catalog[kind],mark);
            else if(kind.IsHeart())art.HeartSymbol(kind,mark);
            else if(kind==SkinKind.WingedAce)art.AceSymbol(mark);
            else if(kind is >=SkinKind.Knight and <=SkinKind.RoyalSeal)art.Heraldry(kind,mark);
            else if(kind is SkinKind.Cloud or SkinKind.Jade or SkinKind.Ink or SkinKind.Silver or SkinKind.Carbon)
                art.Classic(kind,mark);
            else art.Illustration(kind,mark);
        }
        return cache[(kind,mark)]=Freeze(new DrawingImage(group));
    }

    // A separate type keeps the palette available to all partial class initializers.
    private static class Palette
    {
        internal static readonly Dictionary<string,SolidColorBrush> Colors=[];
    }
    private static SolidColorBrush C(string hex)
    {
        if(!Palette.Colors.TryGetValue(hex,out var paint))Palette.Colors[hex]=paint=Skin.ColorOf("#"+hex);
        return paint;
    }
    private static Brush Shade(string light,string dark)=>new LinearGradientBrush(C(light).Color,C(dark).Color,90);
    private static readonly Brush White=Brushes.White,Navy=C("11213E"),Gold=C("FFCB32"),Red=C("E73346"),
        Blue=C("2366DD"),Cream=C("FFF4D5"),Ice=C("93E3FF"),Mint=C("71EEC2"),Violet=C("49308B");
    private static Pen? Stroke(Brush? brush,double size)=>brush==null?null:new Pen(brush,size)
        {StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
    private void Path(string data,Brush? fill,Brush? rim=null,double width=1.85)=>
        dc.DrawGeometry(fill,Stroke(rim,width),Geometry.Parse(data));
    private void Line(string data,Brush color,double width=1.85)=>Path(data,null,color,width);
    private void Box(double x,double y,double w,double h,double radius,Brush? fill,Brush? rim=null,double width=1.85)=>
        dc.DrawRoundedRectangle(fill,Stroke(rim,width),new(x,y,w,h),radius,radius);
    private void Circle(double x,double y,double r,Brush? fill,Brush? rim=null,double width=1.85)=>
        dc.DrawEllipse(fill,Stroke(rim,width),new(x,y),r,r);
    private void Oval(double x,double y,double rx,double ry,Brush? fill,Brush? rim=null,double width=1.85)=>
        dc.DrawEllipse(fill,Stroke(rim,width),new(x,y),rx,ry);
    private void Tilt(double degrees,double x=16,double y=16)=>dc.PushTransform(new RotateTransform(degrees,x,y));
    private void Spark(double x,double y,double r,Brush color,Brush? rim=null)
    {
        dc.PushTransform(new TranslateTransform(x,y));
        dc.PushTransform(new ScaleTransform(r/4,r/4));
        Path("M0,-4 Q.7,-.7 4,0 Q.7,.7 0,4 Q-.7,.7 -4,0 Q-.7,-.7 0,-4Z",color,rim,1);
        dc.Pop();dc.Pop();
    }
    private void Dots(double y,Brush color,double x=16,double step=5.1,double r=1.55,bool wave=false)
    {
        for(int i=-1;i<=1;i++)
        {
            if(wave)Part(i+2,()=>Circle(x+i*step,y,r,color));
            else Circle(x+i*step,y,r,color);
        }
    }
    private void Tick(Brush ink,double width=2.6)=>Part(3,()=>Line("M9,16 L14,21 23,11.5",ink,width));
    private void Cross(Brush ink,double x=16,double y=16,double r=4.5,double weight=2.8)
    {
        var pen=Stroke(ink,weight);
        dc.DrawLine(pen,new(x-r,y-r),new(x+r,y+r));
        dc.DrawLine(pen,new(x-r,y+r),new(x+r,y-r));
    }
    private void Alert(Brush ink,double x=16,double y=16,double height=12)=>Part(3,()=>
    {
        double t=height*.235;
        dc.DrawLine(Stroke(ink,t),new(x,y-.46*height),new(x,y+.09*height));
        Circle(x,y+.47*height,t*.55,ink);
    });
    private void Keyhole(Brush ink,double x=16,double y=20,double radius=2.65)=>Part(2,()=>
    {
        Circle(x,y-radius*.55,radius,ink);
        dc.DrawLine(Stroke(ink,radius*1.22),new(x,y),new(x,y+1.04*radius));
    });
    private void Shackle(Brush metal,Brush ink)=>Part(1,()=>
    {
        const string loop="M9,15 V10 A7,7 0 0 1 23,10 V15";
        Line(loop,ink,5.2);Line(loop,metal,2.25);
    });
    private void Bubble(Brush paper,Brush? edge,double width=1.85)=>
        Path("M9,5 H23 Q29.5,5 29.5,12 V17 Q29.5,24 23,24 H15 L8,29 V23.8 Q2.5,23 2.5,17 V12 Q2.5,5 9,5Z",paper,edge,width);
}
