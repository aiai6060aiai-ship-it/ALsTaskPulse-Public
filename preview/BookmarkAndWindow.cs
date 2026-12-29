// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BU. A single, travelling strip with a softened V cut. The two cut
    // edges are tangent to the bottom edge when the material goes flat.
    private static Geometry TailOutline(double w,double h,double r,double fold)
    {
        double bottom=Blend(r,9,fold);
        double tangent=bottom*(1+.23*fold);
        double rise=fold*Math.Min(w*.371,42);
        double dx=Math.Min(9,w*.087);
        double slope=rise/Math.Max(1,w*.5-bottom);
        const double q=.44771525;
        var path=new StreamGeometry();
        using(var g=path.Open())
        {
            g.BeginFigure(new(r,0),true,true);
            g.LineTo(new(w-r,0),true,true);
            g.BezierTo(new(w-r*q,0),new(w,r*q),new(w,r),true,true);
            g.LineTo(new(w,h-tangent),true,true);
            g.BezierTo(new(w,h-bottom*q),new(w-bottom*q,h+bottom*slope*.55),new(w-bottom,h),true,true);
            g.LineTo(new(w*.5+dx,h-rise+dx*slope),true,true);
            g.QuadraticBezierTo(new(w*.5,h-rise),new(w*.5-dx,h-rise+dx*slope),true,true);
            g.LineTo(new(bottom,h),true,true);
            g.BezierTo(new(bottom*q,h+bottom*slope*.55),new(0,h-bottom*q),new(0,h-tangent),true,true);
            g.LineTo(new(0,r),true,true);
            g.BezierTo(new(0,r*q),new(r*q,0),new(r,0),true,true);
        }
        path.Freeze();return path;
    }

    private static void BookmarkPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H;
        double k=Smooth(.013,.374,t)*(1-Smooth(.471,.845,t));
        double r=Blend(f.Radius,22,k);
        var shape=TailOutline(w,h,r,k);
        double cast=Smooth(.002,.105,k);
        d.Alpha(1-cast);d.Shadow(0,0,w,h,r);d.Pop();
        d.Alpha(cast);CastSilhouette(d,shape,6);d.Pop();
        d.PushClip(shape);
        Surface(d,skin,w,h,time,Smooth(.702,.851,t));
        if(skin==1)
        {
            // Low-contrast reflected light stays across the width of the strip.
            d.Alpha(k);
            d.Box(0,0,w,h+2,0,Alloy(new(0,.2),new(1,.17),
                (0,"#5587A8C9"),(.142,"#99FFFFFF"),(.439,"#27F8FCFF"),
                (.767,"#52C0D0E6"),(.954,"#88FFFFFF"),(1,"#65B5CBE7")));
            d.DrawEllipse(Glow("#77ADC7E9"),null,new(.41*w,.89*h),.66*w,.41*h);
            d.Pop();
        }
        double stripe=1-Smooth(.49,.667,t);
        if(stripe>0)
        {
            var a=f.Badge(false,RestingBadge(skin,false));var b=f.Badge(true,RestingBadge(skin,true));
            double y=.5*(a.Y+b.Y)-.25;
            double half=11+4*k;
            d.Alpha(stripe);
            d.Line(w*.5-half,y,w*.5+half,y,skin==1&&k>.2?"#9FB8D6":p.Line,.92);
            d.Pop();
        }
        EmergingText(d,s,skin,p,f,hover,time,Smooth(.709,.836,t),Smooth(.779,.924,t));
        double size=24+6*Smooth(.015,.496,t)+9*k;
        var mark=f.Logo;
        Mark(d,skin,mark.X-size*.5,mark.Y-size*.5,size);
        GlideBadge(d,f,skin,p,f.Badge(false,RestingBadge(skin,false)),false,s.Count.Value);
        GlideBadge(d,f,skin,p,f.Badge(true,RestingBadge(skin,true)),true,1);
        d.Pop();
        d.DrawGeometry(null,Edge(skin is 1 or 4?"#F0FFFFFF":p.Line,1.17),shape);
    }

    // BV. The hole is actual negative space through the panel, not a
    // coloured patch. Its left side follows the advancing task surface.
    private static void WindowPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H;
        double open=Smooth(.158,.364,t),fill=Smooth(.413,.787,t);
        double k=open*(1-fill);
        double r=f.Radius+8*k;
        double aperture=(w-28)*k;
        var done=f.Badge(true,RestingBadge(skin,true));
        var live=f.Badge(false,RestingBadge(skin,false));
        double maxY=Math.Min(done.Y-23,h-52);
        if(fill<.303)maxY=Math.Min(maxY,live.Y-23);
        double head=56;
        double available=Math.Max(0,maxY-head);
        double height=available*open;
        double x=14+(w-28-aperture)*(.5+.5*Smooth(.312,.447,t));
        double y=head+(available-height)*.5;
        double corner=Math.Min(Math.Min(aperture,height)*.5,r-11);
        var outer=new RectangleGeometry(new Rect(0,0,w,h),r,r);
        bool cut=aperture>.012&&height>.012;
        Geometry shell=outer;
        var inner=new RectangleGeometry(new Rect(x,y,aperture,height),corner,corner);
        if(cut)shell=new CombinedGeometry(GeometryCombineMode.Exclude,outer,inner);
        double shade=Smooth(.004,.188,k);
        d.Alpha(1-shade);d.Shadow(0,0,w,h,r);d.Pop();
        if(shade>0)
        {
            d.Alpha(shade);CastSilhouette(d,shell,4.5);d.Pop();
        }
        d.PushClip(shell);
        Surface(d,skin,w,h,time,Smooth(.734,.854,t));
        if(cut&&skin==1)
        {
            d.Alpha(shade);
            d.Box(x-2,y-2,aperture+4,height+4,corner+2,(Brush?)null,"#435F87BC",3);
            d.Box(x-.45,y-.45,aperture+.9,height+.9,corner+.45,(Brush?)null,"#FFFFFFFF",1.5);
            d.Pop();
        }
        double title=Smooth(.296,.439,t)*Smooth(160,195,w);
        Heading(d,skin,w,hover,title,title*Smooth(222,272,w));
        double body=Smooth(.653,.852,t);
        if(cut&&body>0)d.PushOpacityMask(new LinearGradientBrush
        {
            MappingMode=BrushMappingMode.Absolute,StartPoint=new(x-42,0),EndPoint=new(x+1,0),
            GradientStops={new(Colors.Black,0),new(Colors.Transparent,1)}
        });
        EmergingText(d,s,skin,p,f,hover,time,0,body);
        if(cut&&body>0)d.Pop();
        StatusPair(d,skin,p,f,Smooth(194,237,w)*(1-Smooth(.545,.646,t)));
        SeventeenthPins(d,s,skin,p,f);
        d.Pop();
        Border(d,skin,w,h,r);
    }
}
