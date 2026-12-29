// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // The clock is reversible. All of the geometry, including the highlights,
    // is a function of the current pose, independent of the last mouse event.
    private static double Relief(Glide f)=>f.Mode switch
    {
        Catalog.Quicksilver=>Smooth(.058,.401,f.T)*(1-Smooth(.463,.837,f.T)),
        Catalog.Harp=>Smooth(.013,.407,f.T)*(1-Smooth(.448,.856,f.T)),
        Catalog.Arcade=>Smooth(.032,.397,f.T)*(1-Smooth(.446,.862,f.T)),
        _=>Smooth(.026,.397,f.T)*(1-Smooth(.49,.882,f.T))
    };

    private static Point FifteenthPin(Glide f,int pin,double home)
    {
        double t=f.T,w=f.W,h=f.H,k=Relief(f);
        Point start=new(w*.5,h*.5+(pin switch{0=>-23,1=>1,_=>24.5}));
        Point seat=pin==0?new(30,29):new(home*f.Zoom,pin==1?f.LiveY:f.DoneY);
        Point at;
        double release,land;
        switch(f.Mode)
        {
            case Catalog.Quicksilver:
            {
                double lead=Math.Max(19,.246*w),tail=Math.Max(20,.14*w);
                double x=pin==0?lead:w-tail;
                double y=h*(pin switch{0=>.466,1=>.351,_=>.674});
                x=Blend(start.X,f.Left?w-x:x,Smooth(.012,.164,t));
                y=Blend(start.Y,y,Smooth(.142,.307,t));
                land=pin==0?Smooth(.458,.753,t):Smooth(.479,.782,t);
                if(f.Left&&pin==0)
                    return new(Blend(x,seat.X,Smooth(.526,.766,t)),Blend(y,seat.Y,Smooth(.633,.774,t)));
                if(f.Left&&pin==1)
                    y+=h*.21*Smooth(.441,.605,t)*(1-Smooth(.61,.754,t));
                double neck=Smooth(.469,.578,t)*(1-Smooth(.587,.692,t));
                double shift=pin==0||f.Left?0:h*neck*(pin==1?.112:-.011);
                return new(Blend(x,seat.X,land),Blend(y,seat.Y,land)+shift);
            }
            case Catalog.Harp:
            {
                var rail=pin switch{0=>(.151,.241),1=>(.505,.48),_=>(.845,.69)};
                at=new(w*(f.Left?1-rail.Item1:rail.Item1),rail.Item2*h);
                release=Smooth(.051,.325,t);
                land=pin==0?Smooth(.437,.744,t):Smooth(.501,.787,t);
                var initial=start+(at-start)*release;
                var panel=initial+(seat-initial)*land;
                return StringPoint(f,k,f.Left?1-panel.X/w:panel.X/w,panel.Y/h);
            }
            case Catalog.Arcade:
            {
                var innermost=new GalleryProjection(f,k);
                release=Smooth(.001,.292,t);
                land=Smooth(.444,pin==0?.744:.791,t);
                var face=new Point(w*.5,h*(pin switch{0=>.197,1=>.503,_=>.803}));
                var dest=face+(seat-face)*land;
                at=innermost.Screen(dest.X,dest.Y,1);
                return start+(at-start)*release;
            }
            default:
            {
                // Keep the emblem at the pivot. The two numbers approach
                // opposite ends of the same diameter without crossing it.
                double angle=-Math.PI*.5+.83*Smooth(.3,.626,t);
                double radial=pin==0?0:pin==1?-.236:.236;
                at=new(w*(.5+radial*Math.Sin(angle)*Smooth(.037,.214,t)),h*(.5+radial*Math.Cos(angle)));
                at.Y=Blend(start.Y,at.Y,Smooth(.207,.346,t));
                release=1;
                if(pin==0)seat+=new Vector(w*.269*k,h*.269*k);
                land=pin==1?Smooth(.628,.835,t):Smooth(.535,pin==0?.811:.818,t);
                break;
            }
        }
        var middle=start+(at-start)*release;
        return middle+(seat-middle)*land;
    }

    private static Brush FifteenthMask(Glide f,double q)
    {
        double w=f.W,h=f.H;
        Point outer=new(f.Left?w:0,0),inner=new(f.Left?0:w,0);
        GradientBrush brush=f.Mode switch
        {
            Catalog.Quicksilver=>new LinearGradientBrush{StartPoint=outer,EndPoint=inner},
            Catalog.Harp=>new LinearGradientBrush{StartPoint=outer,EndPoint=new(inner.X*.41+outer.X*.59,h)},
            Catalog.Arcade=>new RadialGradientBrush{Center=new(w*.5,h*.5),GradientOrigin=new(w*.5,h*.5),
                RadiusX=w*.713,RadiusY=h*.713},
            _=>new RadialGradientBrush{Center=new(w*.373,h*.316),GradientOrigin=new(w*.373,h*.316),
                RadiusX=w*.96,RadiusY=h*.96}
        };
        brush.MappingMode=BrushMappingMode.Absolute;
        brush.GradientStops.Add(new(Colors.Black,1.38*q-.38));
        brush.GradientStops.Add(new(Colors.Transparent,1.38*q));
        return brush;
    }

    private static LinearGradientBrush Alloy(Point a,Point b,params (double offset,string color)[] stops)
    {
        var gradient=new LinearGradientBrush{StartPoint=a,EndPoint=b};
        foreach(var (offset,color) in stops)
            gradient.GradientStops.Add(new(((SolidColorBrush)Fill(color)).Color,offset));
        gradient.Freeze();
        return gradient;
    }

    private static void DrawFifteenth(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double k=Relief(f),w=f.W,h=f.H;
        if(k<.00001)
        {
            d.Shadow(0,0,w,h,f.Radius);
            d.Clip(0,0,w,h,f.Radius);
            Surface(d,skin,w,h,time);
            DrawLandmarks(d,s,skin,p,f,hover,time);
            d.Pop();
            Border(d,skin,w,h,f.Radius);
            return;
        }
        var gallery=new GalleryProjection(f,k);
        Geometry contour=f.Mode switch
        {
            Catalog.Quicksilver=>SilverEdge(f,k),
            Catalog.Harp=>HarpEdge(f,k),
            Catalog.Arcade=>gallery.Frame(0),
            _=>OrreryDisc(f,k)
        };
        double shaped=Smooth(.001,.063,k);
        d.Alpha(1-shaped);d.Shadow(0,0,w,h,f.Radius);d.Pop();
        d.Alpha(shaped);
        CastSilhouette(d,contour,4+5*k);
        d.Pop();
        if(f.Mode==Catalog.Armillary)OrbitBands(d,f,k,false);
        d.PushClip(contour);
        Surface(d,skin,w,h,time);
        d.Alpha(f.Mode is Catalog.Arcade or Catalog.Armillary?Smooth(.086,.926,k):k);
        switch(f.Mode)
        {
            case Catalog.Quicksilver:LiquidMetal(d,f,k);break;
            case Catalog.Harp:HarpStrings(d,f,k);break;
            case Catalog.Arcade:GalleryFrames(d,f,gallery);break;
            case Catalog.Armillary:Dial(d,f,k);break;
        }
        d.Pop();
        DrawLandmarks(d,s,skin,p,f,hover,time,false);
        d.Pop();
        if(f.Mode==Catalog.Armillary)OrbitBands(d,f,k,true);
        d.Alpha(shaped);
        d.DrawGeometry(null,Edge(f.Mode==Catalog.Armillary?"#CFFFE3B9":"#D2FCFEFF",1.17),contour);
        d.Pop();
        d.Alpha(1-shaped);
        d.DrawGeometry(null,Edge(skin switch{2=>"#49605D",3=>"#B7AB99",4=>"#99DAD5FF",_=>"#FCFFFFFF"},1.17),contour);
        d.Pop();
        UprightPins(d,s,skin,p,f,static point=>point);
    }

    private static void FifteenthRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double tail=1-q,sign=fromTop?-1:1;
        d.Alpha(Smooth(.051,.796,q));
        switch(mode)
        {
            case Catalog.Quicksilver:
                d.At(-hand*17*tail,0);
                d.PushTransform(new ScaleTransform(1-.14*tail,1,hand<0?280:20,27));
                break;
            case Catalog.Harp:
                d.At(-hand*24*tail,sign*4*tail);
                d.PushTransform(new SkewTransform(0,hand*sign*3.1*tail,150,27));
                break;
            case Catalog.Arcade:
                d.At(-hand*7*tail,0);
                d.PushTransform(new ScaleTransform(1-tail*.223,1-tail*.223,150,27));
                break;
            default:
                d.At(0,sign*6*tail);
                d.PushTransform(new RotateTransform(hand*sign*7.3*tail,hand<0?250:50,27));
                break;
        }
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();d.Pop();
    }
}
