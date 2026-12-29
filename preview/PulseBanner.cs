// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BW. Carry the six landmarks of the app's own mark between the
    // docked icon and the extended header, keeping its stroke round.
    private static double BannerAmount(double t)=>Smooth(.041,.408,t)*(1-Smooth(.462,.783,t));

    private static Rect BannerMark(Glide f)
    {
        double w=f.W,h=f.H,t=f.T,k=BannerAmount(t);
        double side=24+6*Smooth(.009,.517,t);
        double span=Blend(side,w-20,k);
        double tall=Blend(side,Math.Min(99,h-62),k);
        double x=Blend((w-span)*.5,15,Smooth(.429,.784,t));
        double y=Blend(h*.5-23-side*.5,10,Smooth(.004,.364,t))+4*Smooth(.457,.771,t);
        return new Rect(x,y,span,tall);
    }

    private static void LongPulse(DrawingContext d,Glide f,int skin)
    {
        var rect=BannerMark(f);
        double t=f.T,k=BannerAmount(t),w=rect.Width,h=rect.Height;
        if(k<.00001)
        {
            Mark(d,skin,rect.X,rect.Y,w);
            return;
        }
        double r=Blend(.282*h,18,k);
        double v=h*.5;
        double a=h*.25*(1-.139*k);
        double cx=w*(.498+.068*k*Math.Cos(Math.PI*Smooth(.053,.784,t)));
        double sx=h*(.613+.387*k);
        double stroke=Blend(h*.059,3.65,k);
        string white=skin==2?"#0D362A":"#FFFFFF";
        Brush ink=skin switch
        {
            2=>Tint("#ADFFD3","#54EAB6",48),
            3=>Tint("#BB3C2B","#D55D45",17),
            4=>Tint("#CCB8FBFF","#83A58BFF",18),
            _=>Alloy(new(.036,.05),new(.954,.847),
                (0,"#6D4EFF"),(.41,"#495CEB"),(.71,"#377BEA"),(1,"#1BBADB"))
        };
        d.At(rect.X,rect.Y);
        d.Clip(0,0,w,h,r);
        d.Box(0,0,w,h,0,ink);
        if(skin==1)
        {
            d.Alpha(k*.61);
            d.DrawEllipse(Glow("#7516E1DB"),null,new(.8*w,1.21*h),.55*w,.79*h);
            d.DrawEllipse(Glow("#48A8B6FD"),null,new(.47*w,-.47*h),.425*w,.91*h);
            d.Pop();
        }
        double rim=Blend(.174*h,19,k);
        var wave=new StreamGeometry();
        using(var g=wave.Open())
        {
            g.BeginFigure(new(rim,v),false,false);
            g.LineTo(new(cx-.267*sx,v),true,true);
            g.LineTo(new(cx-.125*sx,v-a),true,true);
            g.LineTo(new(cx+.125*sx,v+a),true,true);
            g.LineTo(new(cx+.267*sx,v),true,true);
            g.LineTo(new(w-rim,v),true,true);
        }
        d.DrawGeometry(null,Edge(white,Math.Round(stroke,2)),wave);
        d.Pop();d.Pop();
    }

    private static void BannerPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double w=f.W,h=f.H,t=f.T,k=BannerAmount(t);
        double r=f.Radius+6*k;
        d.Shadow(0,0,w,h,r);
        d.Clip(0,0,w,h,r);
        Surface(d,skin,w,h,time,Smooth(.771,.888,t));
        EmergingText(d,s,skin,p,f,hover,time,Smooth(.745,.846,t),Smooth(.745,.899,t));
        double alpha=Smooth(193,241,w)*(1-Smooth(.47,.59,t));
        StatusPair(d,skin,p,f,alpha);
        if(alpha>0)
        {
            d.Alpha(alpha);
            d.Line(.454*w,h-35,.454*w,h-20,skin==1?"#B3C7DE":p.Line,1);
            d.Pop();
        }
        if(t<.221)
        {
            double cap=1-Smooth(.003,.151,t);
            d.Alpha(cap);d.Line(w*.5-11,h*.5+12.5,w*.5+11,h*.5+12.5,p.Line);d.Pop();
        }
        LongPulse(d,f,skin);
        GlideBadge(d,f,skin,p,f.Badge(false,RestingBadge(skin,false)),false,s.Count.Value);
        GlideBadge(d,f,skin,p,f.Badge(true,RestingBadge(skin,true)),true,1);
        d.Pop();Border(d,skin,w,h,r);
    }
}
