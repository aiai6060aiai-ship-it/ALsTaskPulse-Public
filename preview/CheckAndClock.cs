// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // CS. The inner elbow is a genuine concave corner of the original bar.
    // The six tangents collapse to four rounded corners at either endpoint.
    private static double CheckBend(double t)=>Smooth(.058,.397,t)*(1-Smooth(.454,.758,t));
    private static Geometry TickOutline(Glide f)
    {
        double w=f.W,h=f.H,k=CheckBend(f.T);
        Point A(double x,double y,double u,double v)=>new(w*Blend(x,u,k),h*Blend(y,v,k));
        Point[] point=[A(0,0,.12,.242),A(.38,0,.377,.558),A(1,0,.861,-.053),
                       A(1,1,1.04,.177),A(.38,1,.38,1.049),A(0,1,-.041,.48)];
        var edge=new StreamGeometry();
        using var g=edge.Open();
        for(int i=0;i<point.Length;i++)
        {
            Point p=point[i];
            Vector a=point[(i+5)%6]-p,b=point[(i+1)%6]-p;
            double r=i switch{1=>19*k,4=>41*k,_=>Blend(f.Radius,37,k)};
            double ta=Math.Min(r/a.Length,i is 1 or 4?.39:.95);
            double tb=Math.Min(r/b.Length,i is 1 or 4?.39:.95);
            if((i is 0 or 3)&&k>.01)ta=Math.Min(ta,Blend(.95,.49,Smooth(.06,.41,k)));
            if((i is 2 or 5)&&k>.01)tb=Math.Min(tb,Blend(.95,.49,Smooth(.06,.41,k)));
            Point from=p+a*ta,to=p+b*tb;
            if(i==0)g.BeginFigure(from,true,true);
            else g.LineTo(from,true,true);
            g.BezierTo(p+(from-p)*.448,p+(to-p)*.448,to,true,true);
        }
        return edge;
    }

    private static void CheckLight(DrawingContext d,Glide f,int skin,double k)
    {
        double w=f.W,h=f.H;
        d.Alpha(k*(skin==1?1:.49));
        // A shallow fold catches light only where the two arms meet.
        var fold=new StreamGeometry();
        using(var g=fold.Open())
        {
            g.BeginFigure(new Point(.373*w,.532*h),true,true);
            g.LineTo(new(.556*w,.818*h),true,true);
            g.LineTo(new(.364*w,1.03*h),true,true);
            g.LineTo(new(.114*w,.663*h),true,true);
        }
        d.DrawGeometry(Tint("#005777CF","#4A577DC6",143),null,fold);
        d.DrawEllipse(Glow("#8B7EF1D2"),null,new(w*.835,h*.16),w*.56,h*.61);
        d.DrawEllipse(Glow("#874EACFE"),null,new(w*.35,h*.91),w*.48,h*.59);
        d.Pop();
    }

    // CV. Curves of constant tangency join the waist to the top and bottom.
    private static double ClockBend(double t)=>Smooth(.008,.361,t)*(1-Smooth(.438,.783,t));
    private static Geometry ClockOutline(Glide f)
    {
        double w=f.W,h=f.H,k=ClockBend(f.T);
        double r=Blend(f.Radius,Math.Min(23,w*.47),k);
        double pinch=(w*.5-17)*k,c=h*.5;
        double shoulder=Blend(r,Math.Max(r,.166*h),k);
        double half=c-shoulder;
        const double u=.44771525;
        var shell=new StreamGeometry();
        using var g=shell.Open();
        void L(double x,double y)=>g.LineTo(new(x,y),true,true);
        void C(double x,double y,double v,double z,double a,double b)=>
            g.BezierTo(new(x,y),new(v,z),new(a,b),true,true);
        g.BeginFigure(new(r,0),true,true);
        L(w-r,0);C(w-u*r,0,w,u*r,w,r);
        L(w,shoulder);
        C(w,c-.48*half,w-pinch,c-.28*half,w-pinch,c);
        C(w-pinch,c+.28*half,w,c+.48*half,w,h-shoulder);
        L(w,h-r);C(w,h-u*r,w-u*r,h,w-r,h);
        L(r,h);C(u*r,h,0,h-u*r,0,h-r);
        L(0,h-shoulder);
        C(0,c+.48*half,pinch,c+.28*half,pinch,c);
        C(pinch,c-.28*half,0,c-.48*half,0,shoulder);
        L(0,r);C(0,u*r,u*r,0,r,0);
        return shell;
    }
    private static readonly Brush UpperWater=Alloy(new(0,0),new(.12,1),
        (0,"#9F8AB4FF"),(.57,"#658DBBFF"),(1,"#81B7ECFB"));
    private static readonly Brush LowerWater=Alloy(new(.33,0),new(.63,1),
        (0,"#9C7EE4DE"),(1,"#6970CDDA"));
    private static void Pour(DrawingContext d,Glide f,int skin)
    {
        double w=f.W,h=f.H,t=f.T,c=w*.5;
        double flow=Smooth(.158,.684,t);
        double high=h*(.166+.279*flow),low=h*(.925-.251*flow);
        double slope=Math.Sin((1.1+flow*2.53)*Math.PI)*h*.019;
        double weight=Smooth(.112,.311,t)*(1-Smooth(.529,.707,t));
        if(weight<=0)return;
        d.Alpha(weight*(skin is 1 or 3?1:.65));
        // Both menisci are locked to the reversible stroke, never wall time.
        void Pool(double y,double floor,double wave,Brush paint)
        {
            var glass=new StreamGeometry();
            using(var g=glass.Open())
            {
                g.BeginFigure(new(-2,y),true,true);
                g.BezierTo(new(w*.36,y+wave*2),new(w*.59,y-wave*2),new(w+2,y),true,true);
                g.LineTo(new(w+2,floor),false,false);
                g.LineTo(new(-2,floor),false,false);
            }
            d.DrawGeometry(paint,Edge("#90FFFFFF",1.25),glass);
        }
        Pool(high,h*.467,slope,UpperWater);
        Pool(low,h+2,-slope,LowerWater);
        // The stream narrows smoothly out of the reservoir.
        double neck=Math.Min(12,w*.074),a=.463*h;
        var stream=new StreamGeometry();
        using(var g=stream.Open())
        {
            g.BeginFigure(new(c-neck,a),true,true);
            g.BezierTo(new(c-2,a+6),new(c-1.5,a+9),new(c-1.5,h*.56),false,true);
            g.LineTo(new(c-1.5,low-3),false,false);
            g.QuadraticBezierTo(new(c,low+4),new(c+1.5,low-3),false,false);
            g.LineTo(new(c+1.5,h*.56),false,false);
            g.BezierTo(new(c+1.5,a+9),new(c+2,a+6),new(c+neck,a),false,true);
        }
        d.DrawGeometry(Tint("#97A4DCFA","#C747BFB9"),null,stream);
        d.DrawEllipse(Glow("#8BFFFFFF"),null,new(c,low),23,5);
        d.Pop();
    }
    private static void DrawTraceFace(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        bool tick=f.Mode==Catalog.CheckStroke;
        double w=f.W,h=f.H,r=f.Radius;
        double k=tick?CheckBend(f.T):ClockBend(f.T);
        double amount=Smooth(.0001,.009,k);
        Geometry edge=tick?TickOutline(f):ClockOutline(f);
        if(amount<1){d.Alpha(1-amount);d.Shadow(0,0,w,h,r);d.Pop();}
        if(amount>0){d.Alpha(amount);CastSilhouette(d,edge,4);d.Pop();}
        d.PushClip(edge);
        Surface(d,skin,w,h,time,Smooth(.666,.841,f.T));
        if(k>0)
        {
            if(tick)CheckLight(d,f,skin,k);
            else Pour(d,f,skin);
        }
        TracePage(d,s,skin,p,f,hover,time);
        d.Pop();
        if(amount>0)
        {
            d.Alpha(amount);
            d.DrawGeometry(null,Edge(skin is 1 or 4?"#F7FFFFFF":p.Line,1.32),edge);
            d.Pop();
        }
        if(amount<1){d.Alpha(1-amount);Border(d,skin,w,h,r);d.Pop();}
    }
}
