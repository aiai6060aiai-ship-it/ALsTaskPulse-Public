// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // One travel value drives the complete pose. Turning back during the
    // stroke follows the same geometry instead of replaying an entrance.
    private static double WingLift(double t)=>Smooth(.07,.418,t)*(1-Smooth(.461,.775,t));
    private static double BubbleLift(double t)=>Smooth(.009,.38,t)*(1-Smooth(.45,.753,t));
    private static double AccordionLift(double t)=>Smooth(.018,.347,t)*(1-Smooth(.465,.781,t));

    private static Point FlightPin(Glide f,int i,double home)
    {
        double t=f.T,w=f.W,h=f.H;
        Point start=new(w*.5,h*.5+(i switch{0=>-23,1=>1,_=>24.5}));
        Point seat=i==0?new(30,29):new(home*f.Zoom,i==1?f.LiveY:f.DoneY);
        if(t<=0)return start;
        if(t>=.871)return seat;
        if(f.Mode==Catalog.Glider)
        {
            // The flight path mirrors with the dock. The final type layout
            // always reads left to right, so the marks land independently.
            double x=i switch{0=>.36,1=>.717,_=>.327};
            double y=i switch{0=>.275,1=>.393,_=>.736};
            Point aim=new(w*(f.Left?1-x:x),h*y);
            double fly=Smooth(.004,.308,t);
            Point p=new(Blend(start.X,aim.X,fly),Blend(start.Y,aim.Y,Smooth(.098,.373,t)));
            if(i==0)p.Y-=4.5*Smooth(.009,.169,t)*(1-Smooth(.193,.343,t));
            double u=Smooth(.453+.018*i,.76+.022*i,t);
            if(i==0&&f.Left)
                return new(Blend(p.X,seat.X,u),Blend(p.Y,seat.Y,u)+5.5*Math.Sin(Math.PI*u));
            return p+(seat-p)*u;
        }
        if(f.Mode==Catalog.TimerTrack)
        {
            double across=Smooth(.005,.318,t);
            double x=Blend(start.X,w*(i==0?.167:.835),across);
            double y=Blend(start.Y,h*.5+(i switch{0=>0,1=>-16,_=>16}),Smooth(.153,.369,t));
            if(i==0)return new(Blend(x,30,Smooth(.402,.697,t)),Blend(y,29,Smooth(.391,.65,t)));
            double by=Smooth(.451,i==1?.721:.764,t);
            double bx=Smooth(i==1?.472:.52,i==1?.731:.783,t);
            return new(Blend(x,seat.X,bx),Blend(y,seat.Y,by)+(i==1?-21:21)*Math.Sin(Math.PI*by));
        }
        if(f.Mode==Catalog.Concertina)
        {
            Point mark=MapCrease(f,i+.5,.49);
            double x=Blend(start.X,mark.X,Smooth(.004,.243,t));
            double y=Blend(start.Y,mark.Y,Smooth(.184,.364,t));
            if(i==0)y-=2.7*Smooth(.006,.153,t)*(1-Smooth(.167,.303,t));
            if(i==2)y+=2.7*Smooth(.006,.153,t)*(1-Smooth(.167,.303,t));
            double u=Smooth(.451+i*.029,.726+i*.045,t);
            return new(Blend(x,seat.X,u),Blend(y,seat.Y,u));
        }
        double cap=h-28*BubbleLift(t);
        double top=cap*.301;
        Point mid=new(Blend(start.X,w*(i switch{0=>.5,1=>.196,_=>.804}),Smooth(.004,.262,t)),
            Blend(start.Y,top,Smooth(.182,.375,t)));
        if(i==0)mid.Y-=4*Smooth(.011,.153,t)*(1-Smooth(.18,.316,t));
        if(i==2)
        {
            // The green count passes around the right end of the dot trail.
            return new(Blend(mid.X,seat.X,Smooth(.578,.829,t)),
                Blend(mid.Y,seat.Y,Smooth(.429,.752,t)));
        }
        double a=Smooth(i==0?.431:.459,i==0?.721:.746,t);
        return new(Blend(mid.X,seat.X,a),Blend(mid.Y,seat.Y,a)+(i==0?-10:11)*Math.Sin(a*Math.PI));
    }

    private static void DrawFlightSet(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H;
        if(t<=.00001||t>=.99999)
        {
            DrawStudioPanel(d,s,skin,p,f,hover,time);return;
        }
        if(f.Mode==Catalog.TimerTrack)
        {
            DrawElapsed(d,s,skin,p,f,hover,time);
            return;
        }
        double k=f.Mode switch
        {
            Catalog.Glider=>WingLift(t),
            Catalog.Concertina=>AccordionLift(t),
            _=>BubbleLift(t)
        };
        Geometry face=f.Mode switch
        {
            Catalog.Glider=>WingShape(f,k),
            Catalog.Concertina=>FoldedSheet(f,k),
            _=>SpeechShape(f,k)
        };
        double shape=Smooth(.0001,.016,k);
        if(shape<1){d.Alpha(1-shape);d.Shadow(0,0,w,h,f.Radius);d.Pop();}
        if(shape>0){d.Alpha(shape);CastSilhouette(d,face,4);d.Pop();}
        d.PushClip(face);
        Surface(d,skin,w,h,time,Smooth(.673,.854,t));
        if(f.Mode==Catalog.Glider)WingPaper(d,skin,f,k);
        else if(f.Mode==Catalog.Concertina)ConcertinaPaper(d,skin,p,f,k);
        else DrawTyping(d,s,skin,p,f,time);
        TracePage(d,s,skin,p,f,hover,time);
        d.Pop();
        if(shape>0)
        {
            d.Alpha(shape);d.DrawGeometry(null,Edge(skin is 1 or 4?"#F6FFFFFF":p.Line,1.27),face);d.Pop();
        }
        if(shape<1){d.Alpha(1-shape);Border(d,skin,w,h,f.Radius);d.Pop();}
        SeventeenthPins(d,s,skin,p,f);
    }

    private static void FlightRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double drift=1-q,dir=fromTop?-1:1;
        d.Alpha(Smooth(.018,.852,q));
        if(mode==Catalog.Glider)d.At(hand*18*drift,dir*9*drift*drift);
        else if(mode==Catalog.TimerTrack)d.At(-15*drift,0);
        else if(mode==Catalog.Concertina)d.PushTransform(new ScaleTransform(1-.112*drift,1,150,27));
        else d.At(0,dir*13*drift);
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();
    }
}
