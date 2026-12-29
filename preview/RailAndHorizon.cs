// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BM. The compact view is a window onto the very same moving task rows.
    // The title, status icons and time column are uncovered as it grows.
    private static void PullRail(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H,rail=Math.Min(w,RailWidth(t));
        double flat=Smooth(.442,.664,t);
        double seat=Smooth(.465,.754,t),align=Smooth(.654,.788,t);
        double label=skin switch{1=>61,2=>47,3=>53,_=>54};
        double z=Blend(Math.Clamp((w-rail-31)/(282-label),.49,1),f.Zoom,align);
        double inset=Math.Max(0,h-36-s.LiveHeight*z)*.5*(1-flat);
        double x=rail*.5*(1-flat),ph=h-2*inset;
        double appear=Smooth(0,17,w-rail);
        if(appear>0)
        {
            d.Alpha(appear);
            d.Shadow(x,inset,w-x,ph,f.Radius);
            d.Clip(x,inset,w-x,ph,f.Radius);
            Surface(d,skin,w,h,time);
            double readable=Smooth(205,249,w);
            if(readable>0)
            {
                // Anchor the timer to the right margin throughout. Only the
                // left icon strip is initially covered by the raised rail.
                double shift=Blend(w-15-282*z,0,align);
                double top=Blend((h-s.LiveHeight*z)*.5,58+36*z,seat);
                double edge=Smooth(.735,.877,t);
                d.Alpha(readable);
                d.At(shift,top-94*z);
                d.PushTransform(new ScaleTransform(z,z));
                var text=new DrawingGroup();
                using(var g=text.Open())DrawContent(g,skin,p,s,hover,time,f.Left);
                d.Clip(0,94,300,s.LiveHeight);
                if(edge<1)
                {
                    byte a=(byte)Math.Round(255*edge);
                    var clear=System.Windows.Media.Color.FromArgb(a,0,0,0);
                    d.PushOpacityMask(new LinearGradientBrush
                    {
                        MappingMode=BrushMappingMode.Absolute,StartPoint=new(label-12,0),EndPoint=new(label-3,0),
                        GradientStops={new(clear,0),new(Colors.Black,1)}
                    });
                }
                d.DrawDrawing(text);
                if(edge<1)d.Pop();
                d.Pop();
                if(edge>0)
                {
                    d.Alpha(edge);
                    d.Clip(0,58,300,36);d.DrawDrawing(text);d.Pop();
                    double bottom=94+s.LiveHeight;
                    d.Clip(0,bottom,300,s.FullHeight-bottom);d.DrawDrawing(text);d.Pop();
                    d.Pop();
                }
                d.Pop();d.Pop();d.Pop();
            }
            double title=Smooth(.685,.826,t);
            Heading(d,skin,w,hover,title,title);
            d.Pop();
            d.At(x,inset);Border(d,skin,w-x,ph,f.Radius);d.Pop();
            d.Pop();
        }
        double lift=1-Smooth(.658,.742,t);
        if(lift>0)
        {
            double r=Blend(f.Radius,rail*.5,Smooth(.005,.385,t));
            d.Alpha(lift);
            d.Shadow(0,0,rail,h,r,9);
            d.Clip(0,0,rail,h,r);
            Surface(d,skin,rail,h,time);
            if(skin==1)d.Box(0,0,rail,h,0,Tint("#69FFFFFF","#09F4FCFF",0));
            d.Pop();
            Border(d,skin,rail,h,r);
            d.Pop();
        }
        SeventeenthPins(d,s,skin,p,f);
    }

    // BN. A single hairline elongates behind the status capsule. It is
    // the panel seen at minimum height, and expands equally on both sides.
    private static void OpenHorizon(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H;
        double ph=Blend(2.2,h,Smooth(.421,.601,t));
        double top=(h-ph)*.5,r=Math.Min(f.Radius,ph*.5);
        double appear=Smooth(.04,.183,t);
        if(appear>0)
        {
            d.Alpha(appear);
            double height=Smooth(2.2,65,ph);
            d.Alpha(height);d.Shadow(0,top,w,ph,r);d.Pop();
            d.Clip(0,top,w,ph,r);
            Surface(d,skin,w,h,time);
            if(height<1)
            {
                d.Alpha(1-height);
                d.Box(0,top,w,ph,r,Alloy(new(0,0),new(1,0),
                    (0,"#FF9AB9EE"),(.23,"#FFFFFFFF"),(.71,"#FFF2F8FF"),(1,"#FF91AFD8")));
                d.Pop();
            }
            EmergingText(d,s,skin,p,f,hover,time,Smooth(.694,.82,t),Smooth(.751,.924,t));
            d.Pop();
            if(ph>3)
            {
                d.At(0,top);d.Alpha(height);Border(d,skin,w,ph,r);d.Pop();d.Pop();
            }
            d.Pop();
        }
        double unroll=Smooth(.495,.64,t);
        if(unroll<1)
        {
            double span=CentreSpan(f),ch=Blend(h,56,Smooth(.34,.483,t));
            double cr=Blend(15,28,Smooth(.006,.338,t));
            d.Alpha(1-unroll);
            d.At(.5*(w-span),.5*(h-ch));
            d.Shadow(0,0,span,ch,cr,8);
            d.Clip(0,0,span,ch,cr);
            Surface(d,skin,span,ch,time);
            d.Pop();
            Border(d,skin,span,ch,cr);
            d.Pop();d.Pop();
        }
        double divide=Smooth(.235,.344,t)*(1-Smooth(.499,.561,t));
        if(divide>0)
        {
            d.Alpha(divide);
            d.Line(w*.5+20.6,h*.5-7,w*.5+20.6,h*.5+7,skin==1?"#B6C8E0":p.Line,1);
            d.Pop();
        }
        SeventeenthPins(d,s,skin,p,f);
    }
}
