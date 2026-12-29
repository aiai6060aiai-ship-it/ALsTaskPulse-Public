// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal sealed class BreezeArt:JourneyArt
{
    internal BreezeArt(int index):base(All[index]){}
    private static readonly Theme[] All=[
        new(0,"山野房车","#0C2B31","#4C686D","#BED6CC","#009667","#64D695","#00744E","#007651","#103833","#FFDC52","#CCEADC","#0EB981"),
        new(1,"樱花单车","#2C1D39","#70586D","#E7CBD8","#F04581","#FF9FC4","#BE1854","#D31A5A","#42213E","#FFDA69","#FFCCE2","#FF5289"),
        new(2,"晴空飞艇","#092247","#455E81","#B9D4E6","#117CEF","#79D1FF","#0A56BF","#085FCC","#0F315D","#74F6FF","#C3E5FF","#159CFF"),
        new(3,"月兔探车","#231C45","#5F5981","#D3CDE8","#8A49E5","#BF93FF","#6E30C3","#713AD0","#2C2051","#FFE456","#E3D7FF","#9B69FF")
    ];

    protected override void Vehicle(DrawingContext d,int i,double p,bool twinkle)
    {
        switch(i){
            case 0: Camper(d,p);break;
            case 1: Bicycle(d,p);break;
            case 2: Airship(d,p);break;
            case 3: Rover(d,p);break;
        }
    }

    internal override void Header(DrawingContext d,double x,double y,double w)
    {
        At(d,x,y+61);
        var line=Paint.Route;
        switch(Paint.ID){
            case 0:
                Box(d,0,-1.86,w,3.18,0,line);
                Box(d,0,3.14,w,1.36,0,line);
                for(int i=-1;i<=1;i++){
                    At(d,w-44+13*i,i==0?-8.24:-6.74,0,i==0?1.22:.87);
                    Pine(d,i==0?line:B("31BC87"));d.Pop();
                }
                break;
            case 1:
                Box(d,0,1.14,w,2.52,0,line);
                for(int j=74;j<w;j+=12){
                    if(Abs(j-(w-42))>26)O(d,j,-2.62,1.43,B("FF8EAF"));
                }
                At(d,w-42,-3.47);
                P(d,"M-5 3 Q-16 5 -20 -6 Q-10 -7 -5 3Z M5 4 Q9 -5 19 -3 Q15 5 5 4Z",B("FFD5E4"),1.64,line);
                At(d,0,-1.82,-11,.76);Blossom(d,W,line,2.42);O(d,0,0,4.09,Sun,1.57,line);d.Pop();d.Pop();
                break;
            case 2:
                Box(d,0,1.24,w,2.92,0,line);
                P(d,"M0 -3.04 H226",null,1.98,B("5DC1FF"));
                At(d,w-47,0);
                P(d,"M-33 -3 H-5 C4 -3 4 -15.41 -3.5 -15.41 Q-8.82 -15.41 -9.62 -10.88 M4 -2.71 H16.4 C23.96 -2.71 24.33 -11.43 18.9 -11.43 Q15.33 -11.43 14.53 -8.64",null,2.24,line);
                L(d,28,-2.99,47,-2.99,B("5DC1FF"),1.98);d.Pop();break;
            case 3:
                Box(d,0,-1.33,w,4.32,0,line);
                for(int j=11;j<w;j+=18)O(d,j,.8,1.01,W);
                At(d,w-42,-7.76);
                O(d,0,.6,10.82,W);
                P(d,"M-1 -9.36 Q-8.94 -8.41 -9.29 -.56 C-9.74 9.64 5.41 13.53 9.32 2.25 Q-2.82 4.47 -1 -9.36Z",Sun,2.06,line);
                Glint(d,5.47,-4.32,3.25,line);
                Glint(d,-19.42,.44,3.63,line);Glint(d,19.98,-1.32,4.13,line);
                d.Pop();break;
        }
        d.Pop();
    }
    protected override void Route(DrawingContext d,Theme c,double y,double h)
    {
        var line=c.Route;
        switch(c.ID){
            case 0:
                Box(d,-2.86,y,5.72,h,0,line);
                for(int k=0;k<3;k++)L(d,0,16.44+k*9,0,20.14+k*9,W,1.61);
                break;
            case 1:
                O(d,0,y+18,1.87,line);
                O(d,0,y+36,1.87,line);
                At(d,0,y+27,36);
                P(d,"M0 -4.69 Q5.86 1.75 0 4.43 Q-5.72 1.75 0 -4.69Z",line);d.Pop();break;
            case 2:
                Box(d,-2.42,y,4.84,h,0,line);break;
            case 3:
                for(double dy=18;dy<=36;dy+=9)O(d,0,y+dy,2.16,line);
                break;
        }
    }
    const string Bunny="M-8.06 -2.79 C-14.41 -14.17 -7.43 -17.34 -3.13 -5.37 Q0 -6.03 3.13 -5.37 C7.43 -17.34 14.41 -14.17 8.06 -2.79 C14.72 3.55 10.66 11.74 0 11.74 C-10.66 11.74 -14.72 3.55 -8.06 -2.79Z";
    const string Camp="M-2.36 -10.72 Q0 -12.3 2.36 -10.72 L10.27 -5.02 V7.84 Q10.27 10.2 7.41 10.2 H-7.41 Q-10.27 10.2 -10.27 7.84 V-5.02Z";
    protected override void Station(DrawingContext d,int i,int row,double p)
    {
        var c=All[i];var ink=c.Border;
        double q=Pulse(p-row/3.0,.318);
        switch(i){
            case 0:
                P(d,Camp,W,2.71,ink);
                if(q>.008){At(d,0,.19,0,q*.765);Pine(d,c.Route);d.Pop();}
                break;
            case 1:
                Blossom(d,W,ink,2.53);
                if(q>.01){O(d,0,0,5.91*q,c.Route);O(d,0,0,2.57*q,Sun);}
                break;
            case 2:
                O(d,0,0,10.82,W,2.72,ink);
                for(int j=0;j<4;j++){
                    At(d,0,0,j*90);
                    L(d,0,-9.48,0,-7.96,ink,1.51);d.Pop();
                }
                if(q>.012){
                    At(d,0,0,34+26*Sin(Tau*p*3),q);
                    P(d,"M0 -7.5 L3.51 0 H-3.51Z",Red);
                    P(d,"M0 7.5 L3.51 0 H-3.51Z",c.Route);
                    O(d,0,0,1.85,Sun,1.08,ink);d.Pop();
                }
                break;
            case 3:
                P(d,Bunny,W,2.59,ink);
                if(q>.01)Burst(d,0,2.79,6.17*q,c.Route);
                break;
        }
    }
    protected override void Finish(DrawingContext d,int i)
    {
        var c=All[i];var ink=c.Bottom;
        switch(i){
            case 0:At(d,0,0,0,1.28);P(d,Camp,c.Done);d.Pop();break;
            case 1:At(d,0,0,0,1.18);Blossom(d,c.Done,c.Done,1.08);d.Pop();break;
            case 2:
                O(d,0,0,14.3,c.Done);
                for(int j=0;j<8;j++){
                    At(d,0,0,j*45);
                    L(d,0,-14.8,0,j%2==0?-10.22:-12.1,ink,j%2==0?1.95:1.54);d.Pop();
                }
                break;
            case 3:At(d,0,0,0,1.22);P(d,Bunny,c.Done);d.Pop();break;
        }
        At(d,0,i==3?3.12:i==0?1:0,0,i==3?.86:1);
        P(d,"M-6.1 -.2 L-1.66 4.6 6.2 -4.9",null,3.66,ink);d.Pop();
    }

    static void Airship(DrawingContext d,double p)
    {
        var blue=B("228FFA");var royal=B("1550D5");var gold=B("FFB024");
        At(d,.55+.85*Sin(Tau*p),-2.88+1.54*Sin(2*Tau*p+.17),-4.5+3.48*Sin(Tau*p));
        // Rudders behind the envelope. The propeller is viewed nearly edge-on.
        P(d,"M-22.62 -5.83 L-25.18 -19.23 H-19.09 L-8.59 -8.04 -10.54 3.01 -19.15 12.13 H-25.18 L-22 1.09Z",gold,2.36);
        P(d,"M-22 -14.64 H-16.69 M-22 7.77 H-16.86",null,2.32,W);
        Box(d,-27.32,-5.36,9.57,5.79,2,K);
        At(d,-26.75,-2.53);
        double f=Cos(6*Tau*p);
        foreach(int sign in new[]{-1,1})
            d.DrawEllipse(B("FF6854"),Pen(K,1.75),new(sign*.92*Sin(6*Tau*p),sign*f*4.16),1.95,.86+3.62*Abs(f));
        O(d,0,0,2.45,Sun,1.73);d.Pop();
        // The cabin swings a little below the airship's centre of buoyancy.
        At(d,3.6,14.18,3.1*Sin(2*Tau*p-.54));
        foreach(int s in new[]{-1,1})L(d,7.35*s,-3.07,6.41*s,5.57,K,2.04);
        P(d,"M-10.32 3.49 H10.8 L8.94 10.59 Q8.41 12.21 5.38 12.21 H-6.22 Q-9.03 12.21 -9.33 9.95Z",gold,2.28);
        for(int i=-1;i<=1;i++)Box(d,i*5.64-1.7,5.48,3.4,4.02,.82,K);
        d.Pop();
        const string hull="M-22.49 -2.75 C-20.34 -11.44 -11.02 -19.42 3.97 -19.42 C19.44 -19.42 27.76 -11.86 27.76 -2.75 C27.76 5.15 18.28 13.35 3.94 13.35 C-10.41 13.35 -20.28 5.14 -22.49 -2.75Z";
        P(d,hull,blue);
        d.PushClip(Shape(hull));
        P(d,"M-23 -3 Q-2.28 13.42 29 -2 V15 H-23Z",royal);
        P(d,"M-24 -3 C-8.16 -10 17.96 -9.37 29 -3 V-.9 C10.06 3.36 -7.05 3.15 -24 -2.12Z",W);
        P(d,"M-17 -12 Q-10.34 -4.88 -16 7 H-13 Q-7.1 -4.46 -14 -15Z",B("FFBB1C"));
        P(d,"M-6.76 -14.2 Q.03 -17.15 9.86 -15.02",null,2.24,B("AAEAFF"));
        d.Pop();P(d,hull,null,2.51);
        At(d,6.84,-3.01,5.3*Sin(Tau*p));Burst(d,0,0,7.49,Sun,1.86);d.Pop();
        d.Pop();
    }

    static void Bicycle(DrawingContext d,double p)
    {
        var rose=B("FF438B");var pink=B("FFB8D1");var edge=B("231E3D");var amber=B("FFB13B");
        // Equal-size wheels run at twice the crank rate. The valve marker makes the
        // rotation legible even at the dock's 38 DIP size.
        foreach(int s in new[]{-1,1}){
            At(d,16.27*s,13.15,p*1440);
            O(d,0,0,11.88,B("FFFCF1"),2.62,edge);
            for(int j=0;j<3;j++){
                At(d,0,0,60*j);
                L(d,0,-9.58,0,9.58,B("8D9DB8"),1.13);d.Pop();
            }
            O(d,0,0,9.62,Brushes.Transparent,1.5,rose);
            O(d,0,-9.45,1.72,amber,.99,edge);d.Pop();
        }
        // Upright swept bars, step-through frame and the rear stay.
        const string frame="M-16.27 13.15 L-7.31 -1.43 -2.76 13.15 H-16.27 M-7.31 -1.43 L-8.63 -5.91 M-4.96 5.96 Q3.63 6.1 11.66 -3.85 M-2.76 13.15 Q5.51 10.9 12.82 .69 M16.27 13.15 L9.33 -12.29";
        P(d,frame,null,4.53,edge);P(d,frame,null,1.96,rose);
        foreach(int s in new[]{-1,1})O(d,s*16.27,13.15,2.52,amber,1.69,edge);
        P(d,"M-14.14 -8.11 H-4.04 Q-1.02 -7.93 -2.5 -5.04 L-11.15 -4 Q-15.11 -3.74 -15.58 -6.3 Q-15.72 -8.11 -14.14 -8.11Z",B("FF8A5F"),2.07,edge);
        P(d,"M9.33 -11.29 L8.49 -14.66 Q7.89 -16.78 5.35 -16.78 H1.11",null,2.89,edge);
        L(d,.45,-16.78,4.09,-16.78,edge,4.03);
        At(d,-2.76,13.15,p*720+31);
        O(d,0,0,4.38,rose,2.03,edge);
        L(d,0,0,0,6.16,edge,1.97);O(d,0,0,1.58,W);
        At(d,0,6.16,-p*720-31);L(d,-2.1,0,2.1,0,edge,2.06);d.Pop();d.Pop();
        // Basket moves very little. Stems and blossoms sway at different rates.
        At(d,19.2,-9.14+.42*Sin(6*Tau*p),-3.26+1.63*Sin(2*Tau*p));
        P(d,"M-3 -1 L-7 -10 M2 -2 L6 -9",null,1.71,edge);
        P(d,"M-4 -3 Q-10 -2 -10 -11 Q-4 -9 -4 -3Z M3 -4 Q5 -11 9.31 -11 Q9 -4 3 -4Z",B("22C185"),1.57,edge);
        At(d,-3.83,-10.64,16+9*Sin(Tau*p),.4);Blossom(d,rose,edge,3.93);O(d,0,0,3.73,Sun);d.Pop();
        At(d,3.02,-8.59,14*Cos(2*Tau*p),.476);Blossom(d,pink,edge,3.48);O(d,0,0,3.76,Sun,1.94,edge);d.Pop();
        P(d,"M-7.92 -4.4 H8.39 L6.19 4.72 H-4.74Z",amber,2.2,edge);
        L(d,-5.68,-.49,6.7,-.49,B("FFEB96"),1.91);L(d,-8.62,-4.47,9.12,-4.47,edge,2.53);d.Pop();
        // A few petals trail horizontally behind the basket.
        for(int j=0;j<2;j++){
            double f=Frac(p+j*.5+.27),r=Smooth(f*5)*Smooth((1-f)*5);
            if(r<.04)continue;
            At(d,1.85-26.48*f,-22.94+6.94*f+1.34*Sin(2*Tau*f),25+382*f,r);
            P(d,"M0 -3 C4 -.69 1.76 2.83 -1.62 3.03 Q-3 -.06 0 -3Z",rose);d.Pop();
        }
    }
    static readonly Geometry Petals=FlowerShape();
    static Geometry FlowerShape()
    {
        var path=new StreamGeometry();
        using(var g=path.Open()){
            for(int j=0;j<5;j++){
                var (s,c)=SinCos(Tau*j/5);
                System.Windows.Point R(double x,double y)=>new(c*x-s*y,s*x+c*y);
                if(j==0)g.BeginFigure(R(-4.83,-6.65),true,true);
                g.BezierTo(R(-4.46,-10.32),R(-2.6,-12.45),R(-1.39,-12.18),true,false);
                g.QuadraticBezierTo(R(0,-10.32),R(1.39,-12.18),true,false);
                g.BezierTo(R(2.6,-12.45),R(4.46,-10.32),R(4.83,-6.65),true,false);
            }
        }
        path.Freeze();return path;
    }
    static void Blossom(DrawingContext d,Brush fill,Brush border,double t)=>
        d.DrawGeometry(fill,Pen(border,t),Petals);

    static void Camper(DrawingContext d,double p)
    {
        var trim=B("FFF9DF");var green=B("0AB67D");var shade=B("008962");var orange=B("FF8828");
        // Tyres remain on the road. Van and luggage share a small suspension stroke.
        foreach(int s in new[]{-1,1}){
            Flip(d,s);Box(d,10,13.1,8.63,13.48,2.9,B("24394C"),2.12);
            L(d,12.85,23.86,15.94,23.86,B("5E788D"),1.54);d.Pop();
        }
        double bump=.68*Cos(Tau*5*p)+.44*Cos(Tau*2*p);
        At(d,0,bump,1.19*Sin(Tau*p*2));
        // Rolled tent and a hard case strapped to the roof rack.
        Box(d,-16.3,-25.28,18.98,7.96,3.87,orange,2.07);
        L(d,-11.88,-23.97,-11.88,-17.95,K,1.94);
        L(d,-2,-23.97,-2,-17.95,K,1.94);
        L(d,-9.18,-23.2,-5.18,-23.2,B("FFDA64"),1.43);
        Box(d,6.3,-26.7,6.28,4,1.34,K);
        Box(d,2.1,-24.1,14.23,6.81,1.9,B("FFCE36"),2.16);
        L(d,6.18,-23.1,6.18,-18.02,B("B76D2C"),1.48);L(d,12.36,-23.1,12.36,-18.02,B("B76D2C"),1.48);
        L(d,-18.83,-17.63,18.83,-17.63,K,2.79);
        foreach(int s in new[]{-1,1}){
            Flip(d,s);P(d,"M18 1 L23 -2",null,2.57);
            Box(d,21.86,-6.07,4.26,8.85,2,B("97BFCE"),2.27);d.Pop();
        }
        const string body="M-20.67 12.6 L-19.25 -6.94 Q-18.88 -15.48 -10.66 -15.48 H10.66 Q18.88 -15.48 19.25 -6.94 L20.67 12.6 Q21 20 14.3 20 H-14.3 Q-21 20 -20.67 12.6Z";
        P(d,body,green);
        d.PushClip(Shape(body));
        P(d,"M-23 -17 H23 V2.25 Q12.29 4.36 0 14.91 Q-12.29 4.36 -23 2.25Z",trim);
        Box(d,-22,15,44,4,0,shade);
        d.Pop();P(d,body,null,2.71);
        const string glass="M-15.46 -7.83 Q-15.23 -11.67 -11.84 -11.67 H11.84 Q15.23 -11.67 15.46 -7.83 L15.78 -1.41 Q15.78 .93 13.14 .93 H-13.14 Q-15.78 .93 -15.78 -1.41Z";
        P(d,glass,Glass);
        GlassShine(d,glass,-24.15,-5.33,27,13.48,2*p);
        GlassShine(d,glass,-8.61,-5.33,27,13.48,2*p);
        L(d,0,-11.77,0,.91,K,2.32);P(d,glass,null,2.06);
        // A little spruce on the cream nose.
        At(d,0,7.86,0,.5);Pine(d,shade);d.Pop();
        foreach(int s in new[]{-1,1})Lamp(d,13.14*s,10.39,3.5,3*p);
        Box(d,-19.16,16.67,38.32,5.1,2.49,B("D5E9E8"),2.23);
        Box(d,-6.1,16.16,12.2,5.9,1.74,orange,1.89);
        L(d,-2.58,19.1,2.58,19.1,K,1.37);
        d.Pop();
    }
    static void Pine(DrawingContext d,Brush b)
    {
        P(d,"M0 -9 L5.74 -.48 H3.2 L7.53 5.02 H1.63 V8 H-1.63 V5.02 H-7.53 L-3.2 -.48 H-5.74Z",b);
    }

    static void Rover(DrawingContext d,double p)
    {
        Brush edge=B("181A41"),purple=B("9457EB"),violet=B("613BD3"),gold=B("FFBD29"),blush=B("FF8DAD");
        // Three tyres negotiate the same rise, each lagging the one ahead.
        for(int j=-1;j<=1;j++){
            double lift=1.01*Cos(3*Tau*p+.95*j);
            At(d,16.72*j,17.63+lift,720*p);
            O(d,0,0,7.88,edge);
            O(d,0,0,5.15,purple);
            foreach(int a in new[]{0,120,240}){
                At(d,0,0,a);L(d,0,-2.66,0,-5.28,edge,1.64);d.Pop();
            }
            O(d,0,0,2.76,gold,1.54,edge);d.Pop();
        }
        At(d,0,-.26+.72*Cos(3*Tau*p),-1.79*Sin(3*Tau*p));
        // Directional antenna scans behind the rider.
        P(d,"M-17.87 4.55 L-18.26 -6.08",null,2.93,edge);
        At(d,-18.42,-6.82,-35+12.03*Sin(Tau*p));
        L(d,0,0,0,-10.64,edge,1.7);O(d,0,-10.78,2.31,gold,1.59,edge);
        P(d,"M-8.58 -6 C-7.73 4.35 7.77 4.35 8.58 -6Z",purple,2.1,edge);d.Pop();
        // Bunny ears emerge behind the clear visor, with independent follow-through.
        At(d,4.27,-5.42+.33*Sin(3*Tau*p),3.45*Sin(2*Tau*p));
        foreach(int s in new[]{-1,1}){
            At(d,4.63*s,-7.46,13.37*s+6.3*Sin(Tau*p*3-.44*s));
            Box(d,-3.92,-13.78,7.84,16.72,3.92,W,2.27,edge);
            L(d,0,-10.77,0,-4.38,blush,2.88);d.Pop();
        }
        O(d,0,1.14,14.52,B("82DBFF"),2.44,edge);
        P(d,"M-10.73 2.11 C-10.73 -10.99 10.73 -10.99 10.73 2.11 V7.6 H-10.73Z",W,1.92,edge);
        double open=1-Pulse(p-.582,.052);
        foreach(int s in new[]{-1,1}){
            d.DrawEllipse(edge,null,new(.38+s*4.43,-.24),1.46,.49+1.57*open);
            d.DrawEllipse(blush,null,new(7.11*s,2.37),1.73,1.05);
        }
        P(d,"M-1.27 1.56 H1.27 L0 2.63Z",edge,.89,edge);
        P(d,"M-2.32 3.05 Q-1.35 4.31 0 2.41 Q1.47 4.31 2.32 3.05",null,1.05,edge);
        P(d,"M-10.5 -3.91 Q-9.83 -7.01 -5.78 -8.93",null,1.98,W);d.Pop();
        // Rover tub and headlights. The outer rim covers the lower edge of the visor.
        P(d,"M-23.54 3.3 H22.41 L20.33 13.7 H-19.72Z",violet,2.61,edge);
        Box(d,-25.45,2.04,50.88,6.97,2.81,purple,2.43,edge);
        L(d,-18.4,5.45,-8.61,5.45,B("D6C3FF"),1.92);
        Lamp(d,19.55,5.51,3.51,p*3);
        Box(d,-2.47,3.65,7.97,3.76,1.42,gold,1.27,edge);
        d.Pop();
    }
}
