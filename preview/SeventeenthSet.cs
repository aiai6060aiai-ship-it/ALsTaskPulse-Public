// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // All positions, including the moving text, come from one reversible
    // spring. The end poses use the standard panel's exact type coordinates.
    private static double RailWidth(double t)=>42+16*Smooth(.009,.328,t);
    private static double CentreSpan(Glide f)=>Math.Min(f.W,42+90*Smooth(.002,.314,f.T));
    private static double Unfurl(double t)=>Smooth(.02,.412,t)*(1-Smooth(.48,.861,t));

    private static Point SeventeenthPin(Glide f,int pin,double home)
    {
        double w=f.W,h=f.H,t=f.T;
        Point start=new(w*.5,h*.5+(pin switch{0=>-23,1=>1,_=>24.5}));
        Point seat=pin==0?new(30,29):new(home*f.Zoom,pin==1?f.LiveY:f.DoneY);
        switch(f.Mode)
        {
            case Catalog.GuideRail:
            {
                double y=pin switch{0=>31,1=>h*.433,_=>h*.715};
                double land=Smooth(.635,.787,t);
                double cx=Math.Min(w,RailWidth(t))*.5;
                double cy=Blend(start.Y,y,Smooth(.009,.387,t));
                return new(Blend(cx,seat.X,land),Blend(cy,seat.Y,Smooth(.464,.666,t)));
            }
            case Catalog.Horizon:
            {
                double x=w*.5+(CentreSpan(f)-42)*(pin switch{0=>-.458,1=>.018,_=>.44});
                double y=Blend(start.Y,h*.5,Smooth(.089,.319,t));
                var group=new Point(x,y);
                double move=pin switch{0=>Smooth(.505,.713,t),1=>Smooth(.548,.781,t),_=>Smooth(.544,.79,t)};
                return group+(seat-group)*move;
            }
            case Catalog.Leaf:
            {
                double u=pin switch{0=>.208,1=>.502,_=>.797};
                double spread=Smooth(.002,.339,t);
                Point branch=new(w*u,h*u);
                Point pt=start+(branch-start)*spread;
                double land=Smooth(.438,pin==0?.74:.815,t);
                return pt+(seat-pt)*land;
            }
            default:
            {
                // The glass reveals a normal 300-wide page at its current size.
                double y=(pin switch{0=>29,1=>79,_=>f.NativeHeight-77.5})*h/f.NativeHeight;
                double move=Smooth(.024,pin==0?.36:.345,t);
                var printed=new Point(pin==0?30*f.Zoom:seat.X,y);
                var at=start+(printed-start)*move;
                // Open a little vertical space before the two columns diverge.
                double room=Smooth(.016,.16,t)*(1-Smooth(.194,.307,t));
                at.Y+=room*(pin==0?-4.4:pin==1?6.1:0);
                return at;
            }
        }
    }

    private static void DrawSeventeenth(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        if(f.T==0||f.T>=.944)
        {
            d.Shadow(0,0,f.W,f.H,f.Radius);
            d.Clip(0,0,f.W,f.H,f.Radius);
            Surface(d,skin,f.W,f.H,time);
            DrawLandmarks(d,s,skin,p,f,hover,time);
            d.Pop();
            Border(d,skin,f.W,f.H,f.Radius);
            return;
        }
        if(f.Mode==Catalog.GuideRail)PullRail(d,s,skin,p,f,hover,time);
        else if(f.Mode==Catalog.Horizon)OpenHorizon(d,s,skin,p,f,hover,time);
        else if(f.Mode==Catalog.Leaf)LeafPanel(d,s,skin,p,f,hover,time);
        else FocusPane(d,s,skin,p,f,hover,time);
    }

    // The initial divider follows the two counter positions as they separate.
    private static void SeventeenthPins(DrawingContext d,Pose s,int skin,Palette p,Glide f)
    {
        double cap=1-Smooth(.006,.182,f.T);
        if(cap>0)
        {
            var a=f.Badge(false,RestingBadge(skin,false));
            var b=f.Badge(true,RestingBadge(skin,true));
            double x=(a.X+b.X)*.5,y=(a.Y+b.Y)*.5-.25;
            d.Alpha(cap);d.Line(x-11,y,x+11,y,p.Line);d.Pop();
        }
        UprightPins(d,s,skin,p,f,static point=>point);
    }

    private static void EmergingText(DrawingContext d,Pose s,int skin,Palette p,Glide f,
        int hover,double time,double title,double body)
    {
        if(title>0)Heading(d,skin,f.W,hover,title,title*Smooth(246,286,f.W)*Smooth(.752,.855,f.T));
        if(body<=0)return;
        double z=f.Zoom;
        // Keep the live and completed labels seated on their own baselines.
        var page=new DrawingGroup();
        using(var g=page.Open())DrawContent(g,skin,p,s,hover,time,f.Left);
        for(int i=0;i<2;i++)
        {
            double top=i==0?58:f.DoneTop;
            double bottom=i==0?f.DoneTop:f.H;
            if(bottom<=top)continue;
            double a=i==0?body:Smooth(.147,1,body);
            d.Alpha(a);
            d.Clip(0,top,f.W,bottom-top);
            double sy=i==0?(bottom-top)/(s.FullHeight-159):z;
            d.At(0,top-sy*(i==0?58:s.FullHeight-101));
            d.PushTransform(new ScaleTransform(z,sy));
            d.DrawDrawing(page);
            d.Pop();d.Pop();d.Pop();d.Pop();
        }
    }

    private static void SeventeenthRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double tail=1-q,dir=fromTop?-1:1;
        d.Alpha(Smooth(.037,.825,q));
        if(mode==Catalog.GuideRail)d.At(hand*17*tail,0);
        else if(mode==Catalog.Horizon)d.At(0,dir*13*tail);
        else if(mode==Catalog.Leaf)d.At(hand*12*tail,dir*9*tail);
        else d.PushTransform(new ScaleTransform(1-.039*tail,1-.039*tail,150,27));
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();
    }
}
