// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // CO. Midpoints grow into four new corners, while the old corners slide
    // inwards to the bevel. Straight edges appear without rotating the type.
    private static double GemAmount(double t)=>Smooth(.003,.398,t)*(1-Smooth(.459,.776,t));
    private static Geometry DiamondOutline(Glide f)
    {
        double w=f.W,h=f.H,k=GemAmount(f.T);
        double x=k*w*.25,y=k*h*.25;
        Point[] vertices=[new(w*.5,0),new(w-x,y),new(w,h*.5),new(w-x,h-y),
            new(w*.5,h),new(x,h-y),new(0,h*.5),new(x,y)];
        var outline=new StreamGeometry();
        using var g=outline.Open();
        for(int i=0;i<8;i++)
        {
            var center=vertices[i];
            var a=vertices[(i+7)%8]-center;
            var b=vertices[(i+1)%8]-center;
            double trim=i%2==0?k*28:f.Radius*(1-k);
            Point before=center+a*Math.Min(.86,trim/a.Length);
            Point after=center+b*Math.Min(.86,trim/b.Length);
            if(i==0)g.BeginFigure(before,true,true);
            else g.LineTo(before,true,true);
            g.BezierTo(center+(before-center)*.448,center+(after-center)*.448,after,true,true);
        }
        return outline;
    }

    private static readonly Brush CutEdge=Alloy(new(.12,0),new(.83,1),
        (0,"#007B9DE4"),(.295,"#376590D2"),(.5,"#BFFFFFFF"),(.69,"#193483C3"),(1,"#5C79CFC8"));
    private static void GemLight(DrawingContext d,Glide f,Geometry edge,int skin,double k)
    {
        if(k<=0)return;
        double w=f.W,h=f.H;
        d.Alpha(k*(skin==1?.93:skin==2?.19:.34));
        d.DrawGeometry(null,new Pen(CutEdge,17),edge);
        d.PushTransform(new ScaleTransform(1-14/w,1-14/h,w*.5,h*.5));
        d.DrawGeometry(null,Edge("#ACFFFFFF",1),edge);d.Pop();
        // The two planes rake the light at different angles.
        var facet=new StreamGeometry();
        using(var g=facet.Open())
        {
            g.BeginFigure(new(0,h*.5),true,true);
            g.LineTo(new(w*.5,0),false,false);
            g.LineTo(new(w,h*.5),false,false);
            g.LineTo(new(.5*w,h*.69),false,false);
        }
        d.DrawGeometry(Tint("#04FFFFFF","#A3FFFFFF",54),null,facet);
        d.DrawEllipse(Glow("#7BCEEBFF"),null,new(w*.48,h*.195),.38*w,.29*h);
        d.Pop();
    }

    // CP. The opening comes from the bottom edge of one outline. Its two
    // supports remain attached while a continuous inner arch descends.
    private readonly record struct ArchSpan(double Amount,double Hole,double Crown,double Shoulder);
    private static ArchSpan Arch(Glide f)
    {
        double t=f.T,w=f.W,h=f.H;
        double dome=Smooth(0,.358,t)*(1-Smooth(.433,.768,t));
        double k=Smooth(.107,.412,t)*(1-Smooth(.465,.692,t));
        double half=(w*.5-Math.Min(54,w*.25))*k;
        double rise=Math.Min(h*.705,h-51)*k;
        double shoulder=Blend(f.Radius,Math.Min(h*.78,w*.499),dome);
        return new(dome,half,h-rise,shoulder);
    }
    private static Geometry ArchOpening(Glide f)
    {
        double w=f.W,h=f.H,c=w*.5;
        var arch=Arch(f);
        double r=arch.Shoulder,u=arch.Hole;
        double hem=Blend(f.Radius,Math.Min(23,(c-u)*.414),arch.Amount);
        double dip=h-arch.Crown;
        double fillet=Math.Min(Math.Min(hem,u*.66),dip*.27);
        double arc=Math.Min(u*1.083,dip-fillet);
        const double q=.5522847498;
        var outline=new StreamGeometry();
        using var g=outline.Open();
        void L(double x,double y)=>g.LineTo(new(x,y),true,true);
        void C(double x,double y,double a,double b,double ex,double ey)=>
            g.BezierTo(new(x,y),new(a,b),new(ex,ey),true,true);
        g.BeginFigure(new Point(r,0),true,true);
        L(w-r,0);
        C(w-r+r*q,0,w,r-r*q,w,r);
        L(w,h-hem);
        C(w,h-hem+q*hem,w-hem+q*hem,h,w-hem,h);
        if(u>.001)
        {
            double b=c+u,a=c-u,tip=arch.Crown;
            L(b+fillet,h);
            C(b+fillet-q*fillet,h,b,h-fillet+q*fillet,b,h-fillet);
            L(b,tip+arc);
            C(b,tip+arc*(1-q),c+u*q,tip,c,tip);
            C(c-u*q,tip,a,tip+arc*(1-q),a,tip+arc);
            L(a,h-fillet);
            C(a,h-fillet+q*fillet,a-fillet+q*fillet,h,a-fillet,h);
        }
        L(hem,h);
        C(hem-q*hem,h,0,h-hem+q*hem,0,h-hem);
        L(0,r);
        C(0,r-q*r,r-q*r,0,r,0);
        return outline;
    }

    private static void BridgeLight(DrawingContext d,Glide f,int skin,double k)
    {
        var a=Arch(f);
        if(a.Hole<.01)return;
        double u=a.Hole,c=f.W*.5,y=a.Crown;
        double radius=Math.Min(u*1.083,(f.H-y)*.73);
        d.Alpha(k*Smooth(0,21,u)*(skin==1?1:.49));
        // Modulate the underside of the arch and leave a hairline inset.
        var rim=new StreamGeometry();
        using(var g=rim.Open())
        {
            const double q=.5522847498;
            double b=radius+5,w=u+5;
            g.BeginFigure(new(c-w,f.H-17),false,false);
            g.LineTo(new(c-w,y-5+b),true,true);
            g.BezierTo(new(c-w,y-5+b*(1-q)),new(c-w*q,y-5),new(c,y-5),true,true);
            g.BezierTo(new(c+w*q,y-5),new(c+w,y-5+b*(1-q)),new(c+w,y-5+b),true,true);
            g.LineTo(new(c+w,f.H-17),true,true);
        }
        d.DrawGeometry(null,new Pen(Tint("#364770BC","#0073BED5"),14),rim);
        d.DrawGeometry(null,new Pen(Tint("#D6FFFFFF","#00FFFFFF"),1.2),rim);
        d.Pop();
    }
}
