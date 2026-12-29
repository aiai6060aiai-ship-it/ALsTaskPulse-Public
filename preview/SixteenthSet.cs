// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // The four motions use the existing skin, typography and three live
    // landmarks. Geometry always comes from the reversible opening stroke.
    private static double Shape16(Glide f)=>f.Mode switch
    {
        Catalog.ArcLift=>Smooth(.029,.389,f.T)*(1-Smooth(.441,.813,f.T)),
        Catalog.RoundBloom=>Smooth(.014,.367,f.T)*(1-Smooth(.492,.881,f.T)),
        Catalog.Sections=>Smooth(.037,.336,f.T)*(1-Smooth(.474,.846,f.T)),
        _=>Smooth(.025,.369,f.T)*(1-Smooth(.414,.872,f.T))
    };

    private static Point SixteenthPin(Glide f,int pin,double home)
    {
        double t=f.T,w=f.W,h=f.H,k=Shape16(f);
        Point seed=new(w*.5,h*.5+(pin switch{0=>-23,1=>1,_=>24.5}));
        Point seat=pin==0?new(30,29):new(home*f.Zoom,pin==1?f.LiveY:f.DoneY);
        if(f.Mode==Catalog.Sections)return BandAnchor(f,pin,home);
        if(f.Mode==Catalog.RoundBloom)
        {
            double spread=Smooth(.071,.318,t);
            double x=w*(.5+(pin==0?0:pin==1?-.178:.178)*spread);
            double y=Blend(seed.Y,h*(pin==0?.348:.647),Smooth(.209,.386,t));
            Point focus=new(x,y);
            double land=pin switch{0=>Smooth(.493,.765,t),1=>Smooth(.524,.752,t),_=>Smooth(.506,.796,t)};
            if(pin==0)seat+=new Vector(w*.136*k,h*.096*k);
            return focus+(seat-focus)*land;
        }
        if(f.Mode==Catalog.ArcLift)
        {
            double rise=Smooth(.021,.345,t);
            double y=pin switch{0=>29,1=>f.LiveY,_=>Math.Max(.714*h,f.DoneY)};
            y=Blend(seed.Y,y,rise);
            double edge=ArcInset(f,k,y/h);
            double x=pin==0?(f.Left?30:edge+30):edge*.5*(f.Left?-1:1)+w*.5;
            if(pin==1)x=f.Left?Math.Min(w-edge-18,home*f.Zoom):Math.Max(edge+23,home*f.Zoom);
            double land=pin==2?Smooth(.471,.813,t):Smooth(.262,.503,t);
            if(pin!=2)x=Blend(x,seat.X,land);
            var p=new Point(Blend(seed.X,x,rise),y);
            if(pin==2)
            {
                p+=(seat-p)*land;
                double narrow=ArcInset(f,k,p.Y/h);
                p.X=f.Left?Math.Min(p.X,w-narrow-19):Math.Max(p.X,narrow+19);
            }
            return p;
        }
        double travel=Smooth(.021,pin==2?.543:.456,t);
        return seed+(seat-seed)*travel;
    }

    private static Brush SixteenthMask(Glide f,double q)
    {
        GradientBrush mask=f.Mode switch
        {
            Catalog.RoundBloom=>new RadialGradientBrush
            {
                Center=new(f.W*.5,f.H*.43),GradientOrigin=new(f.W*.5,f.H*.43),
                RadiusX=f.W*.77,RadiusY=f.H*.77
            },
            Catalog.GlidePlane=>new LinearGradientBrush
            {
                StartPoint=new(f.Left?0:f.W,0),EndPoint=new(f.Left?f.W:0,f.H*.57)
            },
            _=>new LinearGradientBrush{StartPoint=new(0,54),EndPoint=new(0,f.H)}
        };
        mask.MappingMode=BrushMappingMode.Absolute;
        mask.GradientStops.Add(new(Colors.Black,1.334*q-.334));
        mask.GradientStops.Add(new(Colors.Transparent,1.334*q));
        return mask;
    }

    // BI. The leading edge is one tangent-continuous curve. Its lower
    // end stays against the dock while the upper corner carries the title.
    private static double ArcInset(Glide f,double k,double v)=>
        Math.Max(0,f.W-92)*k*Smooth(.197,.936,v);

    private static void DrawSixteenth(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double k=Shape16(f),w=f.W,h=f.H,r=f.Radius;
        if(k<.00001)
        {
            d.Shadow(0,0,w,h,r);
            d.Clip(0,0,w,h,r);
            Surface(d,skin,w,h,time);
            DrawLandmarks(d,s,skin,p,f,hover,time);
            d.Pop();
            Border(d,skin,w,h,r);
            return;
        }
        if(f.Mode==Catalog.Sections)
        {
            SectionBands(d,s,skin,p,f,k,hover,time);
            return;
        }
        if(f.Mode==Catalog.GlidePlane)
        {
            TurnPlane(d,s,skin,p,f,k,hover,time);
            return;
        }
        if(f.Mode==Catalog.RoundBloom)
        {
            // BJ. The same corners meet at the midpoints and separate again.
            r=Blend(r,Math.Min(w,h)*.5,k);
            d.Shadow(0,0,w,h,r);
            d.Clip(0,0,w,h,r);
            Surface(d,skin,w,h,time);
            if(skin==1)
            {
                d.Alpha(k);
                d.DrawEllipse(Glow("#84B6DAFF"),null,new(w*.732,h*.876),w*.61,h*.626);
                d.DrawEllipse(Glow("#B9FFFFFF"),null,new(w*.343,h*.103),w*.418,h*.535);
                d.Pop();
            }
            double divider=Smooth(.291,.421,f.T)*(1-Smooth(.478,.568,f.T));
            if(divider>0)
            {
                d.Alpha(divider);
                d.Line(w*.5,h*.647-7,w*.5,h*.647+7,skin==1?"#BDCEE8":p.Line,.97);
                d.Pop();
            }
            DrawLandmarks(d,s,skin,p,f,hover,time);
            d.Pop();
            Border(d,skin,w,h,r);
            return;
        }
        double corner=Blend(r,Math.Min(42,w*.435),k);
        Point At(double x,double y)
        {
            double a=ArcInset(f,k,y/h);
            double span=w-a;
            double curve=Math.Min(corner,span*.477);
            double into=x<corner?x*curve/corner:x>w-corner?span-(w-x)*curve/corner:
                curve+(x-corner)*(span-2*curve)/Math.Max(.01,w-2*corner);
            return new((f.Left?0:a)+into,y);
        }
        var profile=ProjectedOutline(w,h,corner,At);
        double lift=Smooth(.001,.164,k);
        d.Alpha(1-lift);d.Shadow(0,0,w,h,r);d.Pop();
        d.Alpha(lift);CastSilhouette(d,profile,5);d.Pop();
        d.PushClip(profile);
        Surface(d,skin,w,h,time);
        if(skin==1)
        {
            d.Alpha(.86*k);
            d.DrawEllipse(Glow("#9BB4CDFA"),null,At(w*.342,h*.542),w*.658,h*.567);
            d.DrawEllipse(Glow("#CCFFFFFF"),null,At(w*.62,h*.813),w*.433,h*.419);
            d.Pop();
        }
        DrawLandmarks(d,s,skin,p,f,hover,time);
        d.Pop();
        d.DrawGeometry(null,Edge(skin==1?"#F9FFFFFF":p.Line,1.18),profile);
    }

    private static void SixteenthRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double tail=1-q,sign=fromTop?-1:1;
        d.Alpha(Smooth(.042,.781,q));
        switch(mode)
        {
            case Catalog.ArcLift:
                d.At(-hand*18*tail,sign*6*tail);
                break;
            case Catalog.RoundBloom:
                d.PushTransform(new ScaleTransform(1-.13*tail,1-.13*tail,150,27));
                break;
            case Catalog.Sections:
                d.At(hand*7*tail,sign*11*tail);
                break;
            default:
                d.PushTransform(new SkewTransform(0,sign*hand*tail*2.82,150,27));
                break;
        }
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();
    }
}
