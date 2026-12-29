// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static ALsTaskPulse.RevealMotion;

namespace ALsTaskPulse;

internal sealed partial class DockTransition
{
    // CK uses a local coordinate system along the length of the bar.
    // At 90 degrees its x axis is the original handle's vertical axis.
    internal readonly record struct TurnFrame(double T,double Length,double Depth,Rect Bounds,Matrix Transform);
    internal static TurnFrame QuarterFrame(Rect handle,Rect page,double p,bool left,double viewportHeight)
    {
        double t=p+.036*Math.Sin(Math.Tau*p);
        double across=.857*Smooth(.003,.527,t)+.143*Smooth(.483,.874,t);
        double open=Smooth(.487,.894,t);
        double length=Mix(handle.Height,page.Width,across);
        // The narrow bar is 63 DIPs in the standard preview. Larger emblems
        // need a few more DIPs while turning from their 50-DIP handles.
        double depth=Mix(handle.Height,page.Height,open)-
            (handle.Height-handle.Width-21*Smooth(.003,.375,t))*(1-Smooth(.486,.827,t));
        double angle=Math.PI*.5*(1-Smooth(.004,.606,t));
        var (sin,cos)=Math.SinCos(angle);
        double w=length*cos+depth*sin,h=length*sin+depth*cos;
        double edge=Mix(left?handle.Left:handle.Right,left?page.Left:page.Right,Smooth(0,1,across));
        double x=left?edge:edge-w;
        double cy=Mix(handle.Top+handle.Height*.5,page.Top+page.Height*.5,open);
        // Clamp the projected silhouette, not the unrotated bar. This also
        // covers a 40-DIP unread-only handle at the edge of a work area.
        double y=Math.Clamp(cy-h*.5,0,Math.Max(0,viewportHeight-h));
        return new(t,length,depth,new(x,y,w,h),new(cos,sin,-sin,cos,x+depth*sin,y));
    }

    private static readonly Brush TurnLine=Motion.Freeze(new LinearGradientBrush(new GradientStopCollection
    {
        new(Skin.ColorOf("#4590AFFF").Color,0),new(Skin.ColorOf("#988AAAF1").Color,.48),
        new(Skin.ColorOf("#6335CBA9").Color,1)
    },new Point(0,0),new Point(1,0)));

    private Rect DrawQuarterTurn(DrawingContext dc,Rect small,Rect large,double p,bool left,bool hasMark,double viewportHeight)
    {
        var bar=QuarterFrame(small,large,p,left,viewportHeight);
        double t=bar.T,w=bar.Length,h=bar.Depth;
        var box=bar.Bounds;
        double lift=Smooth(0,.133,t)*(1-Smooth(.5,.726,t));
        double r=Math.Min(Math.Min(w,h)*.5,
            Mix(15,skin.Radius,Smooth(0,.921,t))+6*Smooth(.05,.38,t)*(1-Smooth(.47,.69,t)));
        var f=new Stroke(MotionPreset.QuarterTurn,t,new Rect(0,0,w,h),large,small,left,hasMark,r,lift);
        var transform=new MatrixTransform(bar.Transform);
        var profile=new RectangleGeometry(f.Box,r,r,transform);
        if(lift<1)
        {
            dc.PushOpacity(1-lift);Skin.DrawHalo(dc,box,r,skin);dc.Pop();
        }
        if(lift>0)Cast(dc,f,profile,1);
        // Surface lighting and detailed cover artwork stay in screen space.
        // Only the bar and its hairline turn. Text and emblems stay upright.
        double cover=skin.Illustrated?Smooth(.006,.202,t)*(1-Smooth(.425,.623,t)):0;
        dc.PushClip(profile);
        if(cover<1)skin.DrawShell(dc,new RectangleGeometry(box,r,r),hasMark,small.Size);
        if(cover>0)
        {
            dc.PushOpacity(cover);
            dc.DrawRectangle(skin.Paper,null,box);
            dc.Pop();
        }
        dc.PushTransform(transform);
        double strength=Smooth(.185,.354,t)*(1-Smooth(.433,.568,t));
        if(strength>0)
        {
            double start=Math.Max(59,skin.HeaderMarkX+skin.HeaderMarkSize*.5+12);
            double end=w-104;
            if(end>start)
            {
                dc.PushOpacity(strength);
                dc.DrawRoundedRectangle(TurnLine,null,new Rect(start,h*.5-1.2,end-start,2.4),1.2,1.2);
                dc.Pop();
            }
        }
        DrawPage(dc,f);
        dc.Pop();
        DrawPins(dc,f,(x,y)=>bar.Transform.Transform(new Point(x,y)));
        dc.Pop();
        if(lift>0)
        {
            dc.PushOpacity(lift);dc.DrawGeometry(null,new Pen(skin.FrameBrush,1.1),profile);dc.Pop();
        }
        return box;
    }
}
