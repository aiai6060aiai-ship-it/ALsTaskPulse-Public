// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    private static double PearlPhase(double t)=>Smooth(.038,.375,t)*(1-Smooth(.472,.782,t));
    private static double OffsetPhase(double t)=>Smooth(.047,.398,t)*(1-Smooth(.436,.762,t));
    private static double RollPhase(double t)=>Smooth(.07,.387,t)*(1-Smooth(.434,.883,t));
    private static double NumberPhase(double t)=>Smooth(.092,.401,t)*(1-Smooth(.474,.798,t));

    // Every intermediate pose is a function of the current opening spring.
    // There is no direction flag, separate exit animation or handoff frame.
    private static Point EighteenthPin(Glide f,int pin,double home)
    {
        double w=f.W,h=f.H,t=f.T;
        Point start=new(w*.5,h*.5+(pin switch{0=>-23,1=>1,_=>24.5}));
        Point seat=pin==0?new(30,29):new(home*f.Zoom,pin==1?f.LiveY:f.DoneY);
        if(f.Mode==Catalog.Pearls)
        {
            double s=Smooth(.012,.396,t);
            Point mid=new(w*(pin switch{0=>.5,1=>.227,_=>.773}),h*(pin==0?.263:.756));
            double depart=pin==0?s:Smooth(.028,.334,t);
            var pt=new Point(Blend(start.X,mid.X,depart),Blend(start.Y,mid.Y,s));
            return pt+(seat-pt)*Smooth(.518,pin==0?.765:.797,t);
        }
        if(f.Mode==Catalog.Diagonal)
        {
            double a=Smooth(.014,.383,t),k=OffsetPhase(t);
            double room=Smooth(.015,.135,t)*(1-Smooth(.183,.312,t));
            if(pin<=1)return start+(seat-start)*a+new Vector(pin==1?7*k:0,-7*room);
            var at=new Point(Blend(w*.5,w-34,a),Blend(start.Y,h-42,a));
            return at+(seat-at)*Smooth(.453,.784,t)+new Vector(0,4*k+6*room);
        }
        if(f.Mode==Catalog.SoftRoll)
        {
            double a=Smooth(.011,.388,t);
            Point printed=pin==0?seat:new Point(home*f.Zoom,79*f.Zoom);
            if(pin==2)
            {
                double move=Smooth(.478,.733,t);
                printed=new Point(Blend(w*.76,seat.X,move),Blend(h*.394,seat.Y,move));
            }
            var at=start+(printed-start)*a;
            at.Y+=(pin==0?-8:pin==1?9:10)*Smooth(.012,.163,t)*(1-Smooth(.213,.354,t));
            if(pin==1)at.X+=16*RollPhase(t)*(1-Smooth(.51,.739,t));
            return at;
        }
        double outwards=Smooth(.013,.366,t);
        double x=pin==0?w*.5-59*outwards:w*(pin==1?.263:.737);
        Point middle=new(x,pin==0?22:h*.572);
        Point group=new(Blend(start.X,middle.X,outwards),Blend(start.Y,middle.Y,Smooth(.081,.371,t)));
        return group+(seat-group)*Smooth(.463,pin==0?.742:.809,t);
    }

    private static void DrawEighteenth(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time,bool darkStage)
    {
        if(f.T==0||f.T>=.947)
        {
            d.Shadow(0,0,f.W,f.H,f.Radius);
            d.Clip(0,0,f.W,f.H,f.Radius);
            Surface(d,skin,f.W,f.H,time);
            DrawLandmarks(d,s,skin,p,f,hover,time);
            d.Pop();Border(d,skin,f.W,f.H,f.Radius);
        }
        else if(f.Mode==Catalog.Pearls)PearlPanel(d,s,skin,p,f,hover,time);
        else if(f.Mode==Catalog.Diagonal)DiagonalPanel(d,s,skin,p,f,hover,time);
        else if(f.Mode==Catalog.SoftRoll)RollPanel(d,s,skin,p,f,hover,time);
        else TypePanel(d,s,skin,p,f,hover,time,darkStage);
    }

    private static void EighteenthRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double a=1-q,sign=fromTop?-1:1;
        d.Alpha(Smooth(.025,.79,q));
        if(mode==Catalog.Pearls)d.PushTransform(new ScaleTransform(1-.085*a,1-.085*a,32,27));
        else if(mode==Catalog.Diagonal)d.At(18*a*hand,sign*6*a);
        else if(mode==Catalog.SoftRoll)d.PushTransform(new ScaleTransform(1,1-.26*a,150,fromTop?54:0));
        else d.At(0,sign*9*a);
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();
    }

    private static void StatusWord(DrawingContext d,Glide f,int skin,Palette p,bool done,double alpha,Point point)
    {
        if(alpha<=0)return;
        double z=f.Zoom;
        d.Alpha(alpha);
        double space=(7+9*(1-z))*(1-Smooth(.495,.775,f.T));
        d.At(point.X-RestingBadge(skin,done)*z-space,point.Y);
        d.PushTransform(new ScaleTransform(z,z));
        d.Clip(0,-14,142,28);
        SectionTitle(d,p,skin,0,done,1,false);
        d.Pop();d.Pop();d.Pop();d.Pop();
    }
}
