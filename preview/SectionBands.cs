// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BK. The three pieces are actual regions of the task list. Their
    // boundaries meet at y=58 and y=h-101, exactly as in the open panel.
    private static Rect SectionBox(Glide f,int index)
    {
        double k=Shape16(f),t=f.T;
        double join=k*Smooth(.015,.227,k);
        double gap=11*join;
        double top=30+28*Smooth(.016,.427,t);
        double end=27+27*Smooth(.031,.449,t)+47*Smooth(.481,.911,t);
        double mid=f.H-top-end-2*gap;
        double offset=index switch
        {
            0=>0,
            1=>.242*(f.W-42)*join,
            _=>.418*(f.W-42)*join
        };
        return new Rect(f.Left?0:offset,index switch{0=>0,1=>top+gap,_=>f.H-end},
            f.W-offset,index switch{0=>top,1=>Math.Max(1,mid),_=>end});
    }
    private static Point BandAnchor(Glide f,int index,double x)
    {
        var area=SectionBox(f,index);
        double reveal=index switch
        {
            0=>Smooth(47,166,area.Width),
            1=>Smooth(61,109,area.Width),
            _=>Smooth(92,137,area.Width)
        };
        double align=Smooth(.48,.737,f.T);
        double y=index switch
        {
            0=>area.Height*.5+4*(1-reveal),
            1=>Blend(Math.Min(29,area.Height*.5)-.5*(1-reveal),21,align),
            _=>Blend(Math.Min(27,area.Height*.5)-4*(1-reveal),23.5,align)
        };
        if(index>0)x+=5*Shape16(f);
        return new(area.Left+Blend(area.Width*.5,x,reveal),area.Top+y);
    }
    private static void SectionBands(DrawingContext d,Pose s,int skin,Palette p,Glide f,double k,int hover,double time)
    {
        double slide=Smooth(.513,.834,f.T);
        double separate=Smooth(.023,.158,k);
        double join=1-Smooth(.015,.079,k);
        var face=new DrawingGroup();
        using(var paint=face.Open())DrawContent(paint,skin,p,s,hover,time,f.Left);
        if(join>0)
        {
            d.Alpha(join);d.Shadow(0,0,f.W,f.H,f.Radius);
            d.Clip(0,0,f.W,f.H,f.Radius);
            Surface(d,skin,f.W,f.H,time);
            d.Pop();d.Pop();
        }
        for(int i=2;i>=0;i--)
        {
            Rect box=SectionBox(f,i);
            double w=box.Width,h=box.Height;
            double corner=Blend(f.Radius,Math.Min(28,h*.5),k);
            double upper=i==0?corner:corner*separate,lower=i==2?corner:corner*separate;
            var shell=BandOutline(box,upper,lower);
            d.Alpha(separate*.78);CastSilhouette(d,shell,3.52);d.Pop();
            d.PushClip(shell);
            Surface(d,skin,f.W,f.H,time);
            if(skin==1)
            {
                d.Alpha(k*.64);
                d.Box(box.Left,box.Top,w,h,0,Tint("#FEFFFF","#E4EDFC",60));
                d.Pop();
            }
            d.At(box.Left,box.Top);
            if(i==0)
            {
                d.At(0,h*.5-29);
                Heading(d,skin,w,hover,Smooth(154,209,w),Smooth(239,283,w));
                d.Pop();
            }
            else
            {
                bool done=i==2;
                double baseline=BandAnchor(f,i,RestingBadge(skin,done)).Y-box.Top;
                double entry=done?Smooth(129,154,w):Smooth(103,133,w);
                d.Clip(0,0,Math.Min(w,161),h);
                d.Alpha(entry);
                SectionTitle(d,p,skin,baseline,done,done?1:s.Target.Count,false);
                d.Pop();d.Pop();
                if(w>185)
                {
                    d.Clip(w-91,0,91,h);
                    d.At(w-300,0);
                    d.Alpha(Smooth(185,251,w));
                    SectionTitle(d,p,skin,baseline,done,done?1:s.Target.Count,false);
                    d.Pop();d.Pop();d.Pop();
                }
                double start=(done?38:36)+9*(1-slide);
                if(slide>0&&h>start)
                {
                    d.Clip(0,start-1,w,h-start+1);
                    d.Alpha(slide);
                    double depth=37*(1-Smooth(.711,.835,f.T));
                    if(depth>.01)d.PushOpacityMask(new LinearGradientBrush(Colors.Black,Colors.Transparent,90)
                        {MappingMode=BrushMappingMode.Absolute,StartPoint=new(0,h-depth),EndPoint=new(0,h)});
                    d.At(0,(done?101-s.FullHeight:-58)+9*(1-slide));
                    d.PushTransform(new ScaleTransform(w/300,1));
                    d.DrawDrawing(face);
                    d.Pop();d.Pop();
                    if(depth>.01)d.Pop();
                    d.Pop();d.Pop();
                }
            }
            d.Pop();d.Pop();
            d.Alpha(separate);
            d.DrawGeometry(null,Edge(skin is 1 or 4?"#E7FFFFFF":p.Line,1.16),shell);
            d.Pop();
        }
        if(join>0){d.Alpha(join);Border(d,skin,f.W,f.H,f.Radius);d.Pop();}
        UprightPins(d,s,skin,p,f,static pt=>pt);
    }

    private static Geometry BandOutline(Rect rect,double a,double b)
    {
        double x=rect.Left,y=rect.Top,w=rect.Right,h=rect.Bottom;
        a=Math.Min(a,Math.Min(rect.Width,rect.Height)*.5);
        b=Math.Min(b,Math.Min(rect.Width,rect.Height)*.5);
        const double q=.44771525;
        var shape=new StreamGeometry();
        using(var g=shape.Open())
        {
            g.BeginFigure(new(x+a,y),true,true);
            g.LineTo(new(w-a,y),true,true);
            g.BezierTo(new(w-a*q,y),new(w,y+a*q),new(w,y+a),true,true);
            g.LineTo(new(w,h-b),true,true);
            g.BezierTo(new(w,h-b*q),new(w-b*q,h),new(w-b,h),true,true);
            g.LineTo(new(x+b,h),true,true);
            g.BezierTo(new(x+b*q,h),new(x,h-b*q),new(x,h-b),true,true);
            g.LineTo(new(x,y+a),true,true);
            g.BezierTo(new(x,y+a*q),new(x+a*q,y),new(x+a,y),true,true);
        }
        return shape;
    }
}
