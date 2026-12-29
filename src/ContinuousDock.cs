// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static ALsTaskPulse.RevealMotion;

namespace ALsTaskPulse;

internal sealed partial class DockTransition
{
    // The small and large rectangles are the actual two resting poses. Their
    // centres can differ near the taskbar, at a display edge or at high DPI.
    private readonly record struct Stroke(MotionPreset Mode,double T,Rect Box,Rect Page,Rect Handle,
        bool Left,bool HasMark,double Radius,double Lift)
    {
        public double W=>Box.Width;
        public double H=>Box.Height;
        public double Hand=>Left?1:-1;
        public double Inset(double y)=>Math.Max(0,W-92)*Lift*Smooth(.197,.936,y/H);
    }
    private static double Mix(double a,double b,double t)=>a+(b-a)*t;
    private static Point Between(Point a,Point b,double t)=>a+(b-a)*t;
    private Stroke Pose(MotionPreset mode,Rect small,Rect large,double p,bool left,bool hasMark)
    {
        double t=p+(mode==MotionPreset.PulseBanner?.036:.048)*Math.Sin(Math.Tau*p);
        double width,height,lift;
        if(mode==MotionPreset.ArcLift)
        {
            width=.829*Smooth(0,.493,t)+.171*Smooth(.252,.943,t);
            height=.596*Smooth(.016,.509,t)+.404*Smooth(.348,.931,t);
            lift=Smooth(.029,.389,t)*(1-Smooth(.441,.813,t));
        }
        else if(mode==MotionPreset.GlidePlane)
        {
            width=.75*Smooth(.001,.506,t)+.25*Smooth(.302,.942,t);
            height=.742*Smooth(.009,.517,t)+.258*Smooth(.379,.931,t);
            lift=Smooth(.025,.369,t)*(1-Smooth(.414,.872,t));
        }
        else
        {
            width=.853*Smooth(.024,.448,t)+.147*Smooth(.369,.889,t);
            double distance=large.Height-small.Height;
            double first=distance<=0?0:Math.Clamp((157-small.Height)/distance,0,1);
            height=first*Smooth(.021,.442,t)+(1-first)*Smooth(.421,.902,t);
            lift=Smooth(.041,.408,t)*(1-Smooth(.462,.783,t));
        }
        double edge=Mix(left?small.Left:small.Right,left?large.Left:large.Right,Smooth(0,1,width));
        double w=Mix(small.Width,large.Width,width),h=Mix(small.Height,large.Height,height);
        var box=new Rect(left?edge:edge-w,Mix(small.Top,large.Top,height),w,h);
        double radius=Mix(15,skin.Radius,Smooth(0,.921,t))+(mode==MotionPreset.PulseBanner?6*lift:0);
        return new(mode,t,box,large,small,left,hasMark,Math.Min(radius,Math.Min(w,h)*.5),lift);
    }
    private Rect DrawContinuous(DrawingContext dc,MotionPreset mode,Rect small,Rect large,double p,bool left,bool hasMark,double viewportHeight)
    {
        digits.Viewbox=new Rect(small.Size);
        rows.Viewbox=new Rect(large.Size);
        // The mouse can still be over the original badge when a tilted edge
        // lifts away from it. Keep that contact with the same layered HWND.
        dc.DrawEllipse(Anchor,null,new Point(small.X+small.Width/2,small.Y+small.Height/2),9,11);
        if(mode==MotionPreset.QuarterTurn)
            return DrawQuarterTurn(dc,small,large,p,left,hasMark,viewportHeight);
        var f=Pose(mode,small,large,p,left,hasMark);
        dc.PushTransform(new TranslateTransform(f.Box.X,f.Box.Y));
        var surface=new RectangleGeometry(new Rect(f.Box.Size),f.Radius,f.Radius);
        if(mode==MotionPreset.GlidePlane&&f.Lift>.00001)
            DrawPlane(dc,f,surface);
        else
        {
            Geometry clip=surface;
            bool arc=mode==MotionPreset.ArcLift&&f.Lift>.00001;
            if(arc)clip=ArcProfile(f);
            Cast(dc,f,clip,arc?Smooth(.001,.164,f.Lift):0);
            dc.PushClip(clip);
            DrawFace(dc,f,surface);
            DrawPins(dc,f,null);
            dc.Pop();
            if(arc)
            {
                dc.PushOpacity(f.Lift);
                dc.DrawGeometry(null,new Pen(skin.FrameBrush,1.15),clip);
                dc.Pop();
            }
        }
        dc.Pop();
        return f.Box;
    }

    private static readonly Pen[] Silhouette=new[]{17d,12,8,5,2}.Select(w=>
        Motion.Freeze(new Pen(Skin.ColorOf("#08122249"),w){LineJoin=PenLineJoin.Round})).ToArray();
    private void Cast(DrawingContext dc,Stroke f,Geometry shape,double opacity)
    {
        if(opacity<1)
        {
            dc.PushOpacity(1-opacity);
            Skin.DrawHalo(dc,new Rect(f.Box.Size),f.Radius,skin);
            dc.Pop();
        }
        if(opacity==0)return;
        dc.PushOpacity(opacity);
        dc.PushTransform(new TranslateTransform(0,3+f.Lift*2));
        foreach(var pen in Silhouette)dc.DrawGeometry(null,pen,shape);
        dc.Pop();dc.Pop();
    }

    private static Geometry ArcProfile(Stroke f)
    {
        double w=f.W,h=f.H;
        double r=Math.Min(h*.485,Mix(f.Radius,Math.Min(42,w*.435),f.Lift));
        // Sample the moving side at the same heights on the left and right.
        // The mask, the bevel and the shadow share this path.
        Point Map(double x,double y)
        {
            double a=f.Inset(y),span=w-a,corner=Math.Min(r,span*.477);
            double u=x<r?x*corner/r:x>w-r?span-(w-x)*corner/r:
                corner+(x-r)*(span-2*corner)/(w-2*r);
            return new((f.Left?0:a)+u,y);
        }
        return ProfilePath(w,h,r,Map);
    }
    private static Geometry ProfilePath(double w,double h,double r,Func<double,double,Point> map)
    {
        var geo=new StreamGeometry();
        using(var g=geo.Open())
        {
            for(int side=0;side<4;side++)
            {
                double x=side<2?w-r:r,y=side is 1 or 2?h-r:r;
                for(int i=0;i<=10;i++)
                {
                    var (s,c)=Math.SinCos((side-1+i*.1)*Math.PI*.5);
                    Point at=map(x+r*c,y+r*s);
                    if(side==0&&i==0)g.BeginFigure(at,true,true);
                    else g.LineTo(at,true,true);
                }
                if(side%2==0)
                    for(int i=1;i<44;i++)
                    {
                        double v=r+(h-2*r)*i/44;
                        g.LineTo(side==0?map(w,v):map(0,h-v),true,true);
                    }
            }
        }
        geo.Freeze();return geo;
    }

    private readonly LinearGradientBrush revealMask=new(Colors.Black,Colors.Transparent,90)
        {MappingMode=BrushMappingMode.Absolute};
    private void DrawFace(DrawingContext dc,Stroke f,RectangleGeometry surface)
    {
        double t=f.T,w=f.W,h=f.H;
        bool arc=f.Mode==MotionPreset.ArcLift,banner=f.Mode==MotionPreset.PulseBanner;
        skin.DrawShell(dc,surface,f.HasMark,f.Handle.Size);
        if(banner&&skin.Illustrated)
        {
            // Leave a clear surface under the two captions while the logo is
            // a wide pulse. Otherwise a vertical ribbon cuts through the type.
            dc.PushOpacity(Smooth(.126,.311,t)*(1-Smooth(.555,.765,t)));
            dc.DrawRoundedRectangle(skin.Paper,new Pen(skin.FrameBrush,1),surface.Rect,f.Radius,f.Radius);
            dc.Pop();
        }
        if(skin.Kind==SkinKind.Cloud&&f.Lift>.001)
        {
            dc.PushOpacity(f.Lift);
            if(arc)
            {
                dc.DrawEllipse(BlueLight,null,new(.37*w,.54*h),.66*w,.57*h);
                dc.DrawEllipse(SoftLight,null,new(.63*w,.81*h),.44*w,.42*h);
            }
            if(f.Mode==MotionPreset.GlidePlane)
            {
                double x=1.26-1.75*Smooth(.011,.912,t);
                var shine=new LinearGradientBrush{StartPoint=new(x-.491,.25),EndPoint=new(x+.325,.651),
                    GradientStops={new(Colors.Transparent,0),new(Color.FromArgb(136,255,255,255),.558),new(Colors.Transparent,1)}};
                dc.DrawRectangle(shine,null,surface.Rect);
            }
            dc.Pop();
        }
        DrawPage(dc,f);
    }
    private void DrawPage(DrawingContext dc,Stroke f)
    {
        double t=f.T,w=f.W,h=f.H;
        bool arc=f.Mode==MotionPreset.ArcLift,banner=f.Mode==MotionPreset.PulseBanner,turn=f.Mode==MotionPreset.QuarterTurn;
        double title=turn?Smooth(.494,.625,t):banner?Smooth(.745,.846,t):arc?Smooth(.361,.568,t):Smooth(.321,.514,t);
        double reveal=turn?Smooth(.742,.886,t):banner?Smooth(.745,.899,t):arc?Smooth(.508,.915,t):Smooth(.313,.801,t);
        if(turn)drawer.Actions.Opacity=Smooth(.752,.855,t);
        if(arc)reveal*=Smooth(134,239,w-f.Inset(h));
        // The two live regions share their 300-DIP design grid. Fit the full
        // viewport so trailing times and header buttons never cross the edge.
        double top=skin.BodyTop;
        if(title>0)
        {
            dc.PushClip(new RectangleGeometry(new Rect(0,0,w,top)));
            dc.PushOpacity(title*Smooth(185,235,w));
            double start=skin.HeaderMarkX+skin.HeaderMarkSize*.5;
            dc.PushTransform(new ScaleTransform((w-start)/(f.Page.Width-start),1,start,0));
            dc.DrawRectangle(rows,null,new Rect(f.Page.Size));
            dc.Pop();dc.Pop();dc.Pop();
        }
        if(reveal<=0||h<=top)return;
        dc.PushClip(new RectangleGeometry(new Rect(0,top,w,h-top)));
        if(reveal<1)
        {
            if(banner||turn)dc.PushOpacity(reveal);
            else
            {
                Point a=arc?new(0,54):new(f.Left?0:w,0),b=arc?new(0,h):new(f.Left?w:0,h*.57);
                revealMask.StartPoint=Between(a,b,1.334*reveal-.334);
                revealMask.EndPoint=Between(a,b,1.334*reveal);
                dc.PushOpacityMask(revealMask);
            }
        }
        dc.PushTransform(new ScaleTransform(w/f.Page.Width,(h-top)/(f.Page.Height-top),0,top));
        dc.DrawRectangle(rows,null,new Rect(f.Page.Size));
        dc.Pop();
        if(reveal<1)dc.Pop();
        dc.Pop();
    }
    private static readonly Brush BlueLight=Glow(0x99,180,205,250),SoftLight=Glow(0xC0,255,255,255);
    private static Brush Glow(byte alpha,byte r,byte g,byte b)=>Motion.Freeze(
        new RadialGradientBrush(Color.FromArgb(alpha,r,g,b),Color.FromArgb(0,r,g,b)));
}
