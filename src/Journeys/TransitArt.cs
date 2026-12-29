// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal sealed class TransitArt:JourneyArt
{
    internal TransitArt(int index):base(All[index]){}
    private static readonly Theme[] All=[
        new(0,"蜜橙巴士","#111F38","#52617B","#C4CDDC","#FF7915","#FFB94B","#BD4300","#D34A00","#152C49","#FFDA32","#CCDEF5","#FF8A15"),
        new(1,"蓝湾渡轮","#092345","#44617D","#B7D2E6","#0877EB","#54CBFF","#045DC8","#0665D6","#092E55","#58F1FF","#B8E0FF","#0EA7FF"),
        new(2,"松林列车","#0B2930","#48646A","#B7D6D2","#00946B","#53D6A7","#007653","#00805A","#073938","#FFDD58","#B9EADF","#02AD76"),
        new(3,"莓果航班","#261D42","#645877","#D9C9DF","#F33778","#FE8FB9","#C51859","#DB1C61","#322052","#FFDF52","#ECD5FF","#FF4E87")
    ];

    protected override void Vehicle(DrawingContext d,int i,double p,bool twinkle)
    {
        switch(i){
            case 0: Bus(d,p);break;
            case 1: Ferry(d,p);break;
            case 2: Engine(d,p);break;
            case 3: Plane(d,p);break;
        }
    }

    internal override void Header(DrawingContext d,double x,double y,double w)
    {
        At(d,x,y+61);
        Brush line=Paint.Route;
        switch(Paint.ID)
        {
            case 0:
                Box(d,0,-4,w,8,0,line);
                for(double i=5;i<w;i+=20)Box(d,i,-.85,11,1.7,.8,W);
                break;
            case 1:
                // Keep the crest aligned with the waterline of the symbol, centred at x=39.
                d.DrawGeometry(null,Pen(line,3.1),Sea(-9,w,-2));
                d.DrawGeometry(null,Pen(B("3ACAFD"),1.9),Sea(-9,w,2.8));
                break;
            case 2:
                Box(d,0,-3.85,w,2.6,0,line);
                for(double a=6;a<w;a+=13)Box(d,a,-1.5,3.9,4.45,0,line);
                Box(d,0,1.75,w,1.95,0,line);
                break;
            case 3:
                Box(d,0,1.1,w,2.35,0,line);
                for(double a=4;a<w;a+=15)if(Abs(a+3.5-(w-42))>22)L(d,a,-2.96,a+7,-2.96,B("FF83AD"),2.3);
                At(d,w-42,0);Cloud(d,line);d.Pop();
                break;
        }
        d.Pop();
    }
    static void Cloud(DrawingContext d,Brush color)
    {
        P(d,"M-15 2 C-19 2 -19 -6 -12 -6 C-9 -17 4 -16 6 -8 C11 -10 15 -7 15 -4 C21 -4 21 2 15 2Z",W,2.2,color);
    }
    protected override void Route(DrawingContext d,Theme c,double y,double h)
    {
        var brush=c.Route;
        // The native link is made of two halves, mirrored around the row gap.
        switch(c.ID)
        {
            case 0:
                Box(d,-3.45,y,6.9,h,0,brush);
                for(double a=y+17;a<y+h-11;a+=10)Box(d,-.83,a-2.75,1.66,5.5,.8,W);
                break;
            case 1:
                Box(d,-2.4,y,4.8,h,0,brush);
                break;
            case 2:
                foreach(var s in new[]{-1,1})Box(d,s*2.6-1.14,y,2.28,h,0,brush);
                for(double a=y+4.5;a<y+h;a+=9)Box(d,-4.6,a-1.15,9.2,2.3,.5,brush);
                break;
            case 3:
                for(double a=y+4.5;a<y+h;a+=9)L(d,0,a-1.3,0,a+1.3,brush,3.5);
                break;
        }
    }
    protected override void Station(DrawingContext d,int i,int row,double p)
    {
        var c=All[i];var ink=c.Border;
        double q=Pulse(p-row/3.0,.31);
        switch(i){
            case 0:
                Box(d,-9.9,-9.8,19.8,19.6,5.35,W,3,ink);
                if(q>.001)Box(d,-5*q,-5*q,10*q,10*q,2.1*q,c.Route);
                break;
            case 1:
                O(d,0,0,10.55,W,2.1,ink);
                for(int s=0;s<4;s++)
                {
                    At(d,0,0,45+90*s);
                    P(d,"M-3 -9.12 Q0 -10.14 3 -9.12 L1.85 -5.45 Q0 -6 -1.85 -5.45Z",Red);
                    d.Pop();
                }
                O(d,0,0,6.2,W,1.65,ink);
                if(q>.01)O(d,0,0,3.7*q,c.Route);
                break;
            case 2:
                O(d,0,0,10.15,W,2.7,ink);
                O(d,0,0,7.25,W,1.5,c.Route);
                if(q>.01)Burst(d,0,.1,5.35*q,B("FFAD00"));
                break;
            case 3:
                // A waypoint seen in plan, with a small pair of air mail wings.
                foreach(int s in new[]{-1,1}){
                    Flip(d,s);P(d,"M6 -4 H15 Q14 2 7 3 Z",B("FF95BE"),1.8,ink);d.Pop();
                }
                O(d,0,0,8.55,W,2.7,ink);
                if(q>.01){
                    At(d,0,0,0,q);P(d,"M0 5 C-1 3.7 -6 1 -5 -2.25 Q-4 -6 0 -3.14 Q4 -6 5 -2.25 C6 1 1 3.7 0 5Z",c.Route);
                    d.Pop();
                }
                break;
        }
    }
    protected override void Finish(DrawingContext d,int i)
    {
        var c=All[i];var ink=c.Bottom;
        if(i==0){
            Box(d,-13,-13,26,26,7,c.Done);
        }else if(i==1){
            O(d,0,0,14.3,c.Done);
            for(int j=0;j<4;j++){
                At(d,0,0,45+j*90);P(d,"M-4 -13.7 Q0 -14.9 4 -13.7 L2.7 -10 Q0 -10.9 -2.7 -10 Z",W);d.Pop();
            }
            O(d,0,0,10.4,c.Done,1.35,ink);
        }else if(i==2){
            O(d,0,0,14.1,c.Done);O(d,0,0,11.1,c.Done,1.65,ink);
        }else{
            foreach(int s in new[]{-1,1}){
                Flip(d,s);P(d,"M7 -6 H17 Q16 0 9 0 H15 Q14 4 8 5Z",B("FFA3C8"));d.Pop();
            }
            O(d,0,0,10.9,c.Done,1.7,ink);
        }
        At(d,0,.25,0,i==3?.79:i==1?.86:1);
        P(d,"M-6.1 0 L-1.6 4.7 6.2 -4.8",null,3.65,ink);d.Pop();
    }

    static void Bus(DrawingContext d,double p)
    {
        var orange=B("FF8513");var shell=B("FFAC16");
        // Keep the wheels planted on the road. Only the suspension travels.
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            Box(d,10.15,14.8,8.3,11.9,2.8,B("122840"),2.1);
            L(d,13,23.2,15.45,23.2,B("44617C"),1.6);d.Pop();
        }
        double bounce=.66*Cos(6*Tau*p)+.38*Cos(3*Tau*p);
        At(d,0,bounce,.75*Sin(Tau*p));
        foreach(int s in new[]{-1,1}){
            Flip(d,s);P(d,"M18 -13.2 H22 Q25 -13.2 25 -9 V-5",null,2.65);
            Box(d,22.3,-9,5,9.2,2.3,orange,2.1);d.Pop();
        }
        const string body="M-20 13.5 V-12 Q-20 -22 -12 -23.2 Q0 -25 12 -23.2 Q20 -22 20 -12 V13.5 Q20 20 14 20 H-14 Q-20 20 -20 13.5Z";
        P(d,body,shell);
        d.PushClip(Shape(body));
        P(d,"M-20 -13 Q-20 -22 0 -22 Q19 -22 20 -13 V-26 H-20Z",B("FFED93"));
        Box(d,-21,4,42,16,0,orange);
        Box(d,-21,6,42,3.55,0,W);
        P(d,"M-20 11 Q-17 17 -13 17 H13 Q17 17 20 11 V22 H-20Z",B("ED510B"));
        d.Pop();
        P(d,body,null,2.8);
        Box(d,-11.5,-21,23,6.4,2.5,K);
        L(d,-6.9,-17.8,3.1,-17.8,B("FFDA31"),2.2);
        O(d,6.76,-17.8,1.19,B("FFDA31"));
        const string glass="M-15.38 -8.6 Q-15.38 -12.3 -11 -12.3 H11 Q15.38 -12.3 15.38 -8.6 L15.79 .55 Q15.79 4.3 12 4.3 H-12 Q-15.79 4.3 -15.79 .55Z";
        P(d,glass,Glass);
        GlassShine(d,glass,-15,-3.9,30,16.8,p*2);
        P(d,glass,null,2.55);
        foreach(int s in new[]{-1,1}){
            Lamp(d,12.8*s,12.4,3.35,p*3);
        }
        Box(d,-6.8,10.5,13.6,2.25,1,K);
        Box(d,-5.25,14.2,10.5,1.8,.9,K);
        Box(d,-16.9,18.24,33.8,3.3,1.6,K);
        Box(d,-5.15,17,10.3,4.7,1.25,B("FFF7D3"),1.7);
        d.Pop();
    }

    static void Engine(DrawingContext d,double p)
    {
        Brush body=B("00AE79"),dark=B("047855"),brass=B("FFB92F");
        // Residual steam is swept away from the stack.
        for(int j=0;j<3;j++)
        {
            double f=Frac(p*3+j/3.0);
            double radius=(2.2+1.6*f)*Smooth(f/.18)*Smooth((1-f)/.24);
            if(radius<.1)continue;
            O(d,-.85-16*f,-18.85-6.25*Sin(f*1.78),radius,B("D5F1F6"),Min(1.55,radius*.62),B("386170"));
        }
        L(d,-17,19,-22.5,26.5,K,2.92);
        L(d,17,19,22.5,26.5,K,2.92);
        At(d,0,.38*Cos(Tau*6*p));
        // Cabin roof, windows and the brass-edged chimney.
        Box(d,-18.1,-12.4,36.2,29.6,4,body,2.35);
        P(d,"M-20.2 -10.6 Q-20 -15.1 -15.3 -15.1 H15.3 Q20 -15.1 20.2 -10.6 Z",dark,2.32);
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            Box(d,5,-7.5,10,10,1.9,Glass,1.95);
            P(d,"M6.15 -.4 L11 -6.41 H13.4 L7.3 1.25 H6.15Z",Aqua);
            Box(d,12.4,12.8,7.7,10.9,2.4,K);d.Pop();
        }
        P(d,"M-6 -19.2 H6 L4 -13.1 V-7 H-4 V-13.1Z",dark,2.15);
        Box(d,-7.5,-21.5,15,4.6,1.2,brass,2);
        Box(d,-21.7,11.8,43.4,6.8,2.5,Red,2.5);
        P(d,"M-11.5 16.6 H11.5 L17.9 25.1 H-17.9Z",B("F84A32"),2.35);
        foreach(int x in new[]{-2,-1,0,1,2})L(d,x*4,18.7,x*5.25,24.9,K,1.95);
        foreach(int s in new[]{-1,1})Lamp(d,s*17.15,8.78,3.47,p*3);
        // A circular smokebox door, inset brass ring, destination star.
        O(d,0,6.7,12.64,body,2.45);
        O(d,0,6.7,9.15,dark,1.6,K);
        O(d,0,6.7,7.58,Glass,1.88,brass);
        Burst(d,0,6.75,5.91,Sun);
        Lamp(d,0,-7.14,4.25,p*3);
        d.Pop();
    }

    static Geometry Sea(double from,double until,double b,bool mask=false)
    {
        var wave=new StreamGeometry();
        using(var g=wave.Open()){
            g.BeginFigure(new(from,b),mask,mask);
            for(double s=from;s<until;s+=24)
            {
                g.BezierTo(new(s+4,b-2),new(s+8,b-2),new(s+12,b),true,true);
                g.BezierTo(new(s+16,b+2),new(s+20,b+2),new(s+24,b),true,true);
            }
            if(mask){
                g.LineTo(new(until,-36),false,false);
                g.LineTo(new(from,-36),false,false);
            }
        }
        wave.Freeze();return wave;
    }
    static readonly Geometry Waterline=Sea(-24,24,26),AboveWater=Sea(-48,48,26,true);
    static void Ferry(DrawingContext d,double p)
    {
        var hull=B("177AF6");var edge=B("0C4FCA");
        double swing=Sin(Tau*p*2);
        d.PushClip(AboveWater);
        At(d,.75*swing,1.15-.75*Cos(Tau*p*2),3.35*swing);
        L(d,0,-26.9,0,-10.7,K,2.25);
        // Handled signal flag, fixed hoist. The free corner trails the roll.
        At(d,0,-26.16,-4.2*Sin(Tau*6*p));
        P(d,"M0 0 Q4 -2.7 7 -.5 Q10 1.45 14 -1 V6.8 Q10 9.2 7 7 Q4 4.9 0 7.45Z",Red,1.9);d.Pop();
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            Box(d,9,-19.6,8.45,13.5,1.9,Red,2.1);
            Box(d,10,-16.25,6.5,2,0,W);
            L(d,8.9,-19.2,17.7,-19.2,K,2.55);d.Pop();
        }
        Box(d,-20.1,-5.4,40.2,17,3.1,W,2.2);
        Box(d,-16.15,-12.8,32.3,14,3.25,W,2.25);
        L(d,-17.6,-12.68,17.6,-12.68,K,2.67);
        foreach(int k in new[]{-1,0,1}){
            double x=k*8.9;
            Box(d,x-3.32,-9.73,6.64,6.39,1.15,Glass,1.1);
            At(d,x,-6.48);P(d,"M-2.91 2.6 L1 -2.6 H2.82 V-1.35 L-.29 2.6Z",Aqua);d.Pop();
        }
        const string bow="M0 -1.5 L24.5 6.6 16 32 H-16 L-24.5 6.6 Z";
        P(d,bow,hull);
        d.PushClip(Shape(bow));
        P(d,"M0 -2 V28 H25 V4 Z",edge);
        P(d,"M-24 15 L0 19.5 24 15 V34 H-24Z",Red);
        P(d,"M-25 12 L0 17 25 12 V15.2 L0 20 -25 15.2Z",W);
        d.Pop();
        P(d,bow,null,2.7);
        foreach(int s in new[]{-1,1})O(d,14.1*s,9.3,2.13,W,1.35);
        O(d,0,4.3,1.85,edge,1.55,W);
        P(d,"M0 6 V13.5 M-3 7.6 H3 M-4.8 10 Q-3.4 13.68 0 13.68 Q3.38 13.68 4.8 10",null,1.9,W);
        d.Pop();
        d.Pop();
        d.DrawGeometry(null,Pen(W,5.5),Waterline);
        d.DrawGeometry(null,Pen(All[1].Route,3.1),Waterline);
    }

    static void Plane(DrawingContext d,double p)
    {
        var pink=B("FF4A84");var rose=B("E51D5B");var dark=B("241C42");
        var light=B("FF9CBC");
        double bank=-7.1*Cos(Tau*p)+2.9*Sin(2*Tau*p);
        At(d,0,-.75+1.35*Sin(2*Tau*p),bank);
        // Fin, retracted undercarriage and swept wings.
        P(d,"M-3.7 -10 L-3.5 -19 Q-3.1 -23.7 0 -23.7 Q3.1 -23.7 3.5 -19 L3.7 -10Z",pink,2.2,dark);
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            Box(d,9.76,10.5,5.35,8.14,2.4,Glass,1.95,dark);
            L(d,9,8,11.92,12,dark,2.31);
            P(d,"M8 0 L23 -3.8 Q25 -4.7 26 -7.7 Q27 -10.5 28.1 -8 L28.1 .2 Q28.1 4.3 23.8 5.4 L8.4 10.6Z",pink,2.27,dark);
            P(d,"M13.2 1 L18 -.24 V5.8 L13.18 7.4Z",W);
            L(d,21.3,-1.55,24.4,-2.52,light,1.42);
            d.Pop();
        }
        const string plane="M-13 2 Q-12.5 -16.8 0 -16.8 Q12.5 -16.8 13 2 L11.5 8 C9 18.5 -9 18.5 -11.5 8Z";
        P(d,plane,W,2.5,dark);
        const string visor="M-9.4 -3.6 Q-8.77 -12.65 0 -12.65 Q8.8 -12.65 9.4 -3.6 Q0 -5.88 -9.4 -3.6 Z";
        P(d,visor,Glass);GlassShine(d,visor,-9.2,-7.9,18.4,10,p);P(d,visor,null,1.85,dark);
        L(d,0,-12.4,0,-4.8,dark,1.68);
        P(d,"M-12.5 1 Q0 -7 12.5 1 L11.7 8 Q9.15 16.2 0 16.2 Q-9.1 16.2 -11.7 8Z",pink,2.35,dark);
        P(d,"M-10.6 6 Q0 13.6 10.6 6 Q10 14.6 0 15 Q-10 14.6 -10.6 6Z",rose);
        O(d,0,6.24,6.94,W,2.05,dark);
        // Four turns in one loop. Every blade rotates about the same hub.
        At(d,0,6.24,35+1440*p);
        foreach(int s in new[]{-1,1}){
            At(d,0,0,s==1?0:180);
            P(d,"M-1.26 0 Q-4.8 -14.4 -.32 -15.6 C3.74 -16.8 3.45 -7.27 1.19 0Z",B("364065"),1.96,dark);
            L(d,-1.76,-12.36,1.7,-12.36,Sun,2.57);d.Pop();
        }
        O(d,0,0,4.03,Sun,2.06,dark);O(d,-.8,-1,1.26,B("FFF5B7"));d.Pop();
        d.Pop();
    }
}
