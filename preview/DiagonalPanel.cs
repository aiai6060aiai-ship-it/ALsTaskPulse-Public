// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BR. An oblique joint with rounded ends. Each plate moves parallel
    // to the other. The inner radii vanish as their two edges make contact.
    private static Geometry RoundedPlate(Point[] corners,double[] radii)
    {
        var path=new StreamGeometry();
        using(var g=path.Open())
        {
            for(int i=0;i<4;i++)
            {
                var c=corners[i];
                var u=corners[(i+3)%4]-c;
                var v=corners[(i+1)%4]-c;
                double half=Math.Abs(Vector.AngleBetween(u,v))*Math.PI/360;
                double span=Math.Min(.492*Math.Min(u.Length,v.Length),radii[i]/Math.Tan(half));
                u.Normalize();v.Normalize();
                double reach=span*(1-4d/3*Math.Tan(half)*Math.Tan((Math.PI/2-half)/2));
                if(i==0)g.BeginFigure(c+u*span,true,true);
                else g.LineTo(c+u*span,true,true);
                g.BezierTo(c+u*reach,c+v*reach,c+v*span,true,true);
            }
        }
        path.Freeze();
        return path;
    }

    private static void DiagonalPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double w=f.W,h=f.H,k=OffsetPhase(f.T),t=f.T;
        double dx=.185*w*k,gap=.104*h*k;
        double r=f.Radius+4*k,inside=21*k;
        double Joint(double x)=>h*(.5+.389*k*(.5-x/w))+12.5*(1-Smooth(.046,.355,t));
        double title=Smooth(160,199,w-dx)*Smooth(.276,.473,t);
        Point live=f.Badge(false,RestingBadge(skin,false)),done=f.Badge(true,RestingBadge(skin,true));
        double body=Smooth(.765,.925,t);
        double show=Smooth(146,216,w)*(1-body);
        if(k==0)
        {
            d.Shadow(0,0,w,h,r);
            d.Clip(0,0,w,h,r);
            Surface(d,skin,w,h,time,Smooth(.623,.823,t));
            EmergingText(d,s,skin,p,f,hover,time,title,body);
            d.Pop();Border(d,skin,w,h,r);
        }
        else
        {
            var upper=RoundedPlate([new(0,0),new(w-dx,0),new(w-dx,Joint(w-dx)-gap*.5),new(0,Joint(0)-gap*.5)],
                [r,r,inside,inside]);
            var lower=RoundedPlate([new(dx,Joint(dx)+gap*.5),new(w,Joint(w)+gap*.5),new(w,h),new(dx,h)],
                [inside,inside,r,r]);
            double split=Smooth(.003,.123,k);
            if(split<1)
            {
                d.Alpha(1-split);
                d.Shadow(0,0,w,h,r);d.Clip(0,0,w,h,r);Surface(d,skin,w,h,time,Smooth(.623,.823,t));d.Pop();
                Border(d,skin,w,h,r);d.Pop();
            }
            foreach(var shape in new[]{lower,upper})
            {
                d.Alpha(split);CastSilhouette(d,shape,4.1);d.Pop();
                d.PushClip(shape);
                Surface(d,skin,w,h,time,Smooth(.623,.823,t));
                if(skin==1)
                {
                    d.Alpha(k);
                    d.Box(0,0,w,h,0,shape==upper?Tint("#85FFFFFF","#81A8C3EC",71):Tint("#BFD9EEFF","#8DFFFFFF",63));
                    d.Pop();
                }
                if(shape==upper)Heading(d,skin,w-dx,hover,title,0);
                d.Pop();
                d.Alpha(split);
                d.DrawGeometry(null,Edge(skin==1?"#FBFFFFFF":p.Line,1.14),shape);
                d.Pop();
            }
        }
        StatusWord(d,f,skin,p,false,show,live);
        StatusWord(d,f,skin,p,true,show,done);
        SeventeenthPins(d,s,skin,p,f);
    }
}
