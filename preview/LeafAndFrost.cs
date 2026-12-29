// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Effects;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BO. Opposite corner pairs have independent radii. Their horizontal
    // and vertical tangents stay matched even during direction changes.
    private static Geometry LeafOutline(Glide f,double k)
    {
        double w=f.W,h=f.H;
        double small=Blend(f.Radius,Math.Min(w,h)*.114,k);
        double rx=Blend(f.Radius,w-small,k),ry=Blend(f.Radius,h-small,k);
        const double a=.55228475;
        double b=Blend(a,.385,k);
        var shape=new StreamGeometry();
        using(var g=shape.Open())
        {
            g.BeginFigure(new(small,0),true,true);
            g.LineTo(new(w-rx,0),true,true);
            g.BezierTo(new(w-(1-b)*rx,0),new(w,ry*(1-b)),new(w,ry),true,true);
            g.LineTo(new(w,h-small),true,true);
            g.BezierTo(new(w,h-(1-a)*small),new(w-(1-a)*small,h),new(w-small,h),true,true);
            g.LineTo(new(rx,h),true,true);
            g.BezierTo(new((1-b)*rx,h),new(0,h-(1-b)*ry),new(0,h-ry),true,true);
            g.LineTo(new(0,small),true,true);
            g.BezierTo(new(0,(1-a)*small),new((1-a)*small,0),new(small,0),true,true);
        }
        shape.Freeze();
        return shape;
    }

    private static void LeafPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double k=Unfurl(f.T),w=f.W,h=f.H;
        var outline=LeafOutline(f,k);
        double raised=Smooth(0,.284,k);
        d.Alpha(1-raised);d.Shadow(0,0,w,h,f.Radius);d.Pop();
        d.Alpha(raised);CastSilhouette(d,outline,5.5);d.Pop();
        d.PushClip(outline);
        Surface(d,skin,w,h,time);
        if(skin==1)
        {
            d.Alpha(k);
            d.Box(0,0,w,h,0,Alloy(new(.19,.8),new(.804,.213),
                (0,"#80B5CBE5"),(.26,"#8BCDF3F4"),(.56,"#E7FFFFFF"),(1,"#958FADD5")));
            d.DrawEllipse(Glow("#9FD8E2FF"),null,new(w*.87,h*.91),w*.51,h*.66);
            d.Pop();
        }
        EmergingText(d,s,skin,p,f,hover,time,Smooth(.697,.839,f.T),Smooth(.767,.932,f.T));
        d.Pop();
        d.DrawGeometry(null,Edge(skin is 1 or 4?"#FBFFFFFF":p.Line,1.15),outline);
        SeventeenthPins(d,s,skin,p,f);
    }

    // BP. The sharp and defocused faces share one live drawing. Only the
    // frosted area is softened. The logo and both counters sit above it.
    private static void FocusPane(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H,r=f.Radius+7*Unfurl(t);
        d.Shadow(0,0,w,h,r);
        d.Clip(0,0,w,h,r);
        Surface(d,skin,w,h,time);
        double reveal=Smooth(.184,.412,t);
        if(reveal>0)
        {
            double z=w/300,sy=h/s.FullHeight;
            var page=new DrawingGroup();
            using(var ink=page.Open())
            {
                Heading(ink,skin,300,hover,1,1);
                DrawContent(ink,skin,p,s,hover,time,f.Left);
            }
            double travel=Smooth(.178,.896,t);
            double y=Blend(-39,h+45,travel);
            // A shallow, polished edge crosses the plane without moving
            // the underlying artwork or changing its layout.
            double tilt=19*Math.Sin(Math.PI*travel)*f.Hand;
            Point stop=new(.5*w,y);
            Vector normal=new(-tilt/w,1);
            LinearGradientBrush Mask(Color aa,Color bb)=>new()
            {
                MappingMode=BrushMappingMode.Absolute,StartPoint=stop-normal*14,EndPoint=stop+normal*14,
                GradientStops={new(aa,0),new(bb,1)}
            };
            var frame=new Rect(0,0,300,s.FullHeight);
            var source=new Rect(0,0,w,h);
            d.Alpha(reveal);
            if(travel<1)
            {
                var glass=new DrawingVisual
                {
                    Effect=new BlurEffect{Radius=11,KernelType=KernelType.Gaussian,RenderingBias=RenderingBias.Quality}
                };
                using(var g=glass.RenderOpen())g.DrawDrawing(page);
                var blur=new VisualBrush(glass){ViewboxUnits=BrushMappingMode.Absolute,Viewbox=frame,Stretch=Stretch.Fill};
                d.PushOpacityMask(Mask(Colors.Transparent,Colors.Black));
                d.Alpha(.79);
                d.DrawRectangle(blur,null,source);
                d.Pop();
                if(skin==1)
                {
                    d.Box(0,0,w,h,0,Tint("#53FFFFFF","#1EADCCEC",74));
                    d.DrawEllipse(Glow("#5DB9E3F7"),null,new(.89*w,.78*h),.61*w,.45*h);
                }
                d.Pop();
            }
            if(travel>0)
            {
                if(travel<1)d.PushOpacityMask(Mask(Colors.Black,Colors.Transparent));
                d.PushTransform(new ScaleTransform(z,sy));
                d.DrawDrawing(page);
                d.Pop();
                if(travel<1)d.Pop();
            }
            if(y>-22&&y<h+21)
            {
                var rim=Alloy(stop-normal*12,stop+normal*20,
                    (0,"#006B8DAA"),(.34,"#226790B8"),(.38,"#C8FFFFFF"),(.46,"#65FFFFFF"),(1,"#00FFFFFF")).Clone();
                rim.MappingMode=BrushMappingMode.Absolute;
                d.Alpha(skin==1?.78:.37);
                d.Box(0,0,w,h,0,rim);
                d.Pop();
            }
            d.Pop();
        }
        d.Pop();
        Border(d,skin,w,h,r);
        SeventeenthPins(d,s,skin,p,f);
    }
}
