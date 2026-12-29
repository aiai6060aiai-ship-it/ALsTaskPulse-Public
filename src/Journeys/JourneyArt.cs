// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal abstract class JourneyArt
{
    internal const double Period=4;
    private const double Cover=.016;
    internal sealed record Theme(int ID, string Name,string Ink,string Sub,string Rule,string Line,string Rim,
        string Accent,string Count,string Foot,string Light,string Secondary,string Detail,string Base="#FFFFFF")
    {
        internal bool Dark=>Base!="#FFFFFF";
        public readonly SolidColorBrush Route=B(Line), Tool=B(Detail),Soft=B(Secondary),
            Border=B(Ink),Done=B(Light),Bottom=B(Foot),Night=B(Base),Cool=B(Accent);
    }

    internal Theme Paint {get;}
    internal Pen Frame {get;}
    private DrawingBrush? before,after;

    protected JourneyArt(Theme paint)
    {
        Paint=paint;
        Frame=Skin.TrimLine(paint.Rim,paint.Line,paint.Dark?1.22:1.35);
    }

    internal void Draw(DrawingContext d,GlyphRole role,int index,double seconds,bool twinkle)
    {
        double phase=Frac(seconds/Period+Cover);
        At(d,16,16,0,role==GlyphRole.Logo?32.0/58:1);
        if(role==GlyphRole.Logo)Vehicle(d,Paint.ID,phase,twinkle);
        else if(role==GlyphRole.Running)Station(d,Paint.ID,Max(0,index)%3,phase);
        else if(role==GlyphRole.Complete)Finish(d,Paint.ID);
        d.Pop();
    }

    internal abstract void Header(DrawingContext d,double x,double y,double w);
    protected abstract void Vehicle(DrawingContext d,int i,double p,bool twinkle);
    protected abstract void Route(DrawingContext d,Theme c,double y,double h);
    protected abstract void Station(DrawingContext d,int i,int row,double p);
    protected abstract void Finish(DrawingContext d,int i);

    // Each row draws half of the 54-DIP interval on either side of its marker.
    internal DrawingBrush Link(bool above)=>above?(before??=CreateLink(true)):(after??=CreateLink(false));
    private DrawingBrush CreateLink(bool above)
    {
        var group=new DrawingGroup();
        using(var d=group.Open()){
            Box(d,0,0,10,27,0,Brushes.Transparent);
            At(d,5,above?-27:0);Route(d,Paint,0,54);d.Pop();
        }
        var brush=new DrawingBrush(group){ViewboxUnits=BrushMappingMode.Absolute,Viewbox=new Rect(0,0,10,27),Stretch=Stretch.Fill};
        brush.Freeze();return brush;
    }

    static class Cache
    {
        internal static readonly Dictionary<string, SolidColorBrush> Inks=[];
        internal static readonly Dictionary<string, Geometry> Shapes=[];
        internal static readonly Dictionary<(Brush,double), Pen> Pens=[];
    }
    protected static SolidColorBrush B(string hex)
    {
        if(!Cache.Inks.TryGetValue(hex,out var b))
            Cache.Inks[hex]=b=Skin.ColorOf(hex[0]=='#'?hex:"#"+hex);
        return b;
    }
    protected static Geometry Shape(string data)
    {
        if(!Cache.Shapes.TryGetValue(data,out var g)){
            g=Geometry.Parse(data);g.Freeze();Cache.Shapes.Add(data,g);
        }
        return g;
    }
    protected static Pen Pen(Brush b,double w)
    {
        // Several route markers grow continuously. Bound the number of
        // cached widths without a visible step at desktop resolutions.
        w=Round(w*256)/256;
        if(!Cache.Pens.TryGetValue((b,w),out var p)){
            p=new Pen(b,w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
            p.Freeze();Cache.Pens[(b,w)]=p;
        }
        return p;
    }
    protected static readonly Brush K=B("071E37"),W=Brushes.White,Aqua=B("87D9FF"),Glass=B("163D63"),
        Sun=B("FFDC27"),Red=B("F12835"),Ice=B("E4F7FF");
    protected static void At(DrawingContext d,double x,double y,double a=0,double z=1)
    {
        var m=Matrix.Identity;m.Scale(z,z);m.Rotate(a);m.Translate(x,y);
        d.PushTransform(new MatrixTransform(m));
    }
    protected static void Flip(DrawingContext d,int sign)=>d.PushTransform(new ScaleTransform(sign,1));
    protected static void P(DrawingContext d,string path,Brush? fill=null,double t=0,Brush? edge=null)=>
        d.DrawGeometry(fill,t<=0?null:Pen(edge??K,t),Shape(path));
    protected static void Box(DrawingContext d,double x,double y,double w,double h,double r,Brush color,double t=0,Brush? edge=null)
    {
        if(w>0&&h>0)d.DrawRoundedRectangle(color,t<=0?null:Pen(edge??K,t),new(x,y,w,h),r,r);
    }
    protected static void O(DrawingContext d,double x,double y,double r,Brush fill,double t=0,Brush? edge=null)=>
        d.DrawEllipse(fill,t<=0?null:Pen(edge??K,t),new(x,y),r,r);
    protected static void Oval(DrawingContext d,double x,double y,double rx,double ry,Brush fill,double t=0,Brush? edge=null)=>
        d.DrawEllipse(fill,t<=0?null:Pen(edge??K,t),new(x,y),rx,ry);
    protected static void Shine(DrawingContext d,double x,double y,double r,Brush fill)
    {
        d.PushOpacity(.072);O(d,x,y,r*1.58,fill);d.Pop();
        d.PushOpacity(.18);O(d,x,y,r*.86,fill);d.Pop();
        Glint(d,x,y,r,fill);
    }
    protected static void Orbit(DrawingContext d,double x,double y,double rx,double ry,double angle,Brush fill,double t)
    {
        At(d,x,y,angle);Oval(d,0,0,rx,ry,Brushes.Transparent,t,fill);d.Pop();
    }
    protected static void L(DrawingContext d,double x,double y,double u,double v,Brush fill,double t)=>
        d.DrawLine(Pen(fill,t),new(x,y),new(u,v));
    protected static void Burst(DrawingContext d,double x,double y,double r,Brush c,double t=0)
    {
        At(d,x,y,0,r*.1);
        P(d,"M0 -10 L3 -3.6 10 -3 4.9 1.8 6 8.4 0 5.3 -6 8.4 -4.9 1.8 -10 -3 -3 -3.6 Z",c,t*10/r);
        d.Pop();
    }
    protected static void Glint(DrawingContext d,double x,double y,double r,Brush c)
    {
        At(d,x,y,0,r);
        P(d,"M0 -1 C.22 -.27 .27 -.22 .93 0 C.27 .22 .22 .27 0 1 C-.22 .27 -.27 .22 -.93 0 C-.27 -.22 -.22 -.27 0 -1Z",c);
        d.Pop();
    }
    protected static double Frac(double p)=>p-Floor(p);
    protected static double Smooth(double p){p=Clamp(p,0,1);return p*p*(3-2*p);}
    protected static double Pulse(double p,double w){p=Frac(p);return Smooth(1-Min(p,1-p)/w);}
    protected static void GlassShine(DrawingContext d,string cut,double x,double y,double width,double h,double p)
    {
        d.PushClip(Shape(cut));
        double v=x+width*(.60+.175*Sin(Tau*p));
        At(d,v,y,0,h/16);
        P(d,"M-15 10 L3 -10 H10 L-8 10Z",B("68B3E5"));
        P(d,"M-4 10 L14 -10 H17 L-1 10Z",Aqua);d.Pop();d.Pop();
    }
    protected static void Lamp(DrawingContext d,double x,double y, double r,double p)
    {
        O(d,x,y,r,Sun,1.75);
        O(d,x-.1,y-.32,r*(.43+.23*Cos(Tau*p)),B("FFF9C4"));
    }
}
