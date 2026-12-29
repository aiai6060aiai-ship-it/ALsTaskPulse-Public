// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal sealed class CosmosArt:JourneyArt
{
    internal CosmosArt(int index):base(All[index]){}
    private static readonly Theme[] All=[
        new(0,"太空漫步","#091F42","#475F86","#C0D3F5","#146CFE","#6EA9FF","#074BC6","#0958D7","#0B2550","#FFDD37","#BCDCFF","#2286FF"),
        new(1,"火星着陆","#301B2A","#795361","#EACAC4","#FF4933","#FF9177","#C43113","#CF311B","#451F2C","#FFCF43","#FFD2BF","#FF5638"),
        new(2,"极光卫星","#0A2A34","#42656E","#B6DBD7","#00AC98","#42D8BD","#006D63","#007969","#08343F","#6DFFE0","#BBEBEB","#00BDA3"),
        new(3,"糖果土星","#251B45","#655385","#D9CDF2","#8751F0","#BF92FF","#682CC2","#7032C7","#302055","#FFE45B","#DDCFFB","#9459FD")
    ];

    protected override void Vehicle(DrawingContext d,int i,double p,bool twinkle)
    {
        switch(i){
            case 0: Walker(d,p,twinkle);break;
            case 1: Lander(d,p,twinkle);break;
            case 2: Satellite(d,p,twinkle);break;
            case 3: Saturn(d,p,twinkle);break;
        }
    }

    static void Radio(DrawingContext d,Brush b)
    {
        P(d,"M-6.67 -2.19 Q0 -8.61 6.67 -2.19 M-3.78 .92 Q0 -2.95 3.78 .92",null,1.94,b);
        O(d,0,4.19,1.67,b);
    }
    internal override void Header(DrawingContext d,double x,double y,double w)
    {
        At(d,x,y+61);
        var line=Paint.Route;
        switch(Paint.ID){
            case 0:
                Box(d,0,1.05,w,3.27,0,line);Box(d,71,-2.84,w-157,1.33,0,B("81C5FF"));
                At(d,w-46,-2.13);
                P(d,"M-40 0 L-22 -7.75 -10 -2.73 4 -7.47 21 -.08 H46",null,1.4,B("68AAFF"));
                O(d,-22,-7.75,2.32,line);O(d,-10,-2.73,2.12,line);
                O(d,21,-.08,1.91,line);Glint(d,23.15,-10.15,3.41,line);
                Burst(d,4,-7.47,7.64,W);Burst(d,4,-7.47,6.13,Sun,1.67);d.Pop();break;
            case 1:
                Box(d,0,.38,w,3.48,0,line);
                At(d,w-48,.71);
                P(d,"M-23 .22 Q-8.57 -9.73 7.13 -3.42 Q14.03 -6.54 24.22 .22",B("FFB985"),1.97,line);
                L(d,-5.63,-3.26,-5.63,-17.76,line,2.04);
                P(d,"M-5.41 -17.77 Q-2.23 -19.9 2.06 -17.86 Q5.27 -16.02 9.46 -17.76 V-10.2 Q5.52 -8.45 1.71 -10.49 Q-1.68 -12.19 -5.41 -10.27Z",line);
                Glint(d,17.21,-11.65,3.4,B("FF932A"));
                O(d,-16.34,-9.73,1.48,line);d.Pop();break;
            case 2:
                Box(d,0,1.17,w,3.19,0,line);Box(d,71,-2.94,w-140,1.39,0,B("58DBCD"));
                At(d,w-45,-2.11);
                for(int s=-1;s<=1;s+=2){
                    Flip(d,s);L(d,11.71,0,22.93,0,B("4BCFBE"),1.54);O(d,11.68,0,1.91,line);d.Pop();
                }
                At(d,0,-6.5,0,1.62);Radio(d,line);d.Pop();
                L(d,23.06,0,45,0,B("58DBCD"),1.39);d.Pop();break;
            case 3:
                Box(d,0,1.07,w,3.38,0,line);
                for(int j=77;j<w;j+=11)if(Abs(w-42-j)>25)O(d,j,-2.44,1.24,B("C19CFF"));
                At(d,w-42,-5.79,-19);
                O(d,0,0,9.79,W);O(d,0,0,8.19,B("FFABE1"),1.92,line);
                P(d,"M-8.73 -3.46 C-20.91 -3.77 -12.68 4.09 .3 4.04 C14.78 3.99 18.37 -2.89 9.01 -3.5",null,4.16,W);
                P(d,"M-8.73 -3.46 C-20.91 -3.77 -12.68 4.09 .3 4.04 C14.78 3.99 18.37 -2.89 9.01 -3.5",null,2.14,line);d.Pop();
                Glint(d,w-60,-13.33,3.67,line);Glint(d,w-22,-6.72,3.27,line);break;
        }
        d.Pop();
    }
    protected override void Route(DrawingContext d,Theme c,double y,double h)
    {
        var line=c.Route;
        switch(c.ID){
            case 0:
                L(d,0,y+10.32,0,y+20.72,line,3.03);
                L(d,0,y+33.28,0,y+43.68,line,3.03);Glint(d,0,y+27,4.71,line);break;
            case 1:
                for(int j=0;j<3;j++){
                    At(d,0,y+18.41+8.4*j);
                    P(d,"M-3.11 -1.21 L0 1.09 3.11 -1.21",null,2.39,line);d.Pop();
                }
                break;
            case 2:
                Box(d,-1.68,y,3.36,h,0,line);
                O(d,0,y+27,3.44,W,2.25,line);break;
            case 3:
                for(int j=0;j<3;j++)O(d,0,y+18.38+j*8.67,2.13,j==1?B("FF73B7"):line);break;
        }
    }
    const string Helmet="M-10.91 1.41 C-11.97 -15.16 11.97 -15.16 10.91 1.41 Q11.19 10.2 3.49 10.2 H-3.49 Q-11.19 10.2 -10.91 1.41Z";
    const string Visor="M-7.82 .36 C-7.82 -7.22 7.82 -7.22 7.82 .36 Q7.82 6.77 .07 6.77 Q-7.82 6.77 -7.82 .36Z";
    const string Star="M0 -12.72 L4.12 -5.1 12.76 -3.28 6.81 3.04 7.77 11.46 0 7.82 -7.77 11.46 -6.81 3.04 -12.76 -3.28 -4.12 -5.1Z";
    static void HelmetMark(DrawingContext d,Brush fill,Brush edge,double t)
    {
        foreach(int s in new[]{-1,1})Box(d,11.52*s-2.04,-2.38,4.08,8.44,1.74,edge);
        P(d,Helmet,fill,t,edge);
    }
    static void ProbeMark(DrawingContext d,Brush fill,Brush edge,double t)
    {
        foreach(int s in new[]{-1,1}){
            Flip(d,s);Box(d,8.76,-6.91,6.93,13.82,1.25,edge);
            L(d,12.52,-4.47,12.52,4.47,fill,1.19);
            L(d,10.43,.07,14.41,.07,fill,1.31);d.Pop();
        }
        Box(d,-9.21,-10.56,18.42,21.12,3.75,fill,t,edge);
    }
    static void Target(DrawingContext d,Brush fill,Brush edge,double t)
    {
        O(d,0,0,10.26,fill,t,edge);
        for(int j=0;j<4;j++){
            At(d,0,0,j*90);
            L(d,0,-12.77,0,-8.49,edge,2.04);d.Pop();
        }
    }
    protected override void Station(DrawingContext d,int i,int row,double p)
    {
        var c=All[i];var ink=c.Border;
        double q=Pulse(p-row/3.0,.318);
        switch(i){
            case 0:
                HelmetMark(d,W,ink,2.51);
                if(q>.008){
                    At(d,0,.44,0,.978*q);
                    P(d,Visor,c.Route);
                    foreach(int s in new[]{-1,1})L(d,3.13*s,.26,3.13*s,2.36,W,1.84);
                    d.Pop();
                }
                break;
            case 1:
                Target(d,W,ink,2.52);
                if(q>.01){
                    At(d,0,0,7*Sin(Tau*3*p),q);
                    O(d,0,0,6.79,c.Route);
                    O(d,-2.46,-1.43,1.97,B("FFB578"));O(d,2.11,2.35,1.25,B("FFB578"));d.Pop();
                }
                break;
            case 2:
                ProbeMark(d,W,ink,2.46);
                if(q>.01){
                    At(d,0,.19,0,.908*q);
                    Radio(d,c.Route);d.Pop();
                }
                break;
            case 3:
                P(d,Star,W,2.57,ink);
                if(q>.01){
                    At(d,0,.42,0,.6*q);P(d,Star,c.Route);d.Pop();
                }
                break;
        }
    }
    protected override void Finish(DrawingContext d,int i)
    {
        var c=All[i];var ink=c.Bottom;
        switch(i){
            case 0:
                At(d,0,.27,0,1.16);HelmetMark(d,c.Done,c.Done,1.61);d.Pop();break;
            case 1:
                O(d,0,0,14.16,c.Done);
                for(int j=0;j<4;j++){
                    At(d,0,0,j*90);L(d,0,-14.68,0,-10.43,ink,1.78);d.Pop();
                }
                break;
            case 2:
                for(int s=-1;s<=1;s+=2){
                    Flip(d,s);Box(d,11.81,-8.91,4.11,17.82,1.04,c.Done);
                    L(d,11.86,0,15.8,0,ink,1.36);d.Pop();
                }
                Box(d,-10.33,-12.31,20.66,24.62,4.26,c.Done);break;
            case 3:
                At(d,0,.54,0,1.11);P(d,Star,c.Done,1.77,c.Done);d.Pop();break;
        }
        At(d,0,i==0?.85:i==3?.87:0,0,i==3?.783:i==2?.898:1);
        P(d,"M-6.1 -.2 L-1.66 4.6 6.2 -4.9",null,3.57,ink);d.Pop();
    }

    static void Lander(DrawingContext d,double p,bool twinkle)
    {
        var red=B("FF4933");var dark=B("C72132");var amber=B("FFAD22");
        var ink=B("211D35");var soil=B("FF8352");var rock=B("BC3823");
        double h=Cos(2*Tau*p-.47),burn=.54+.3*Sin(5*Tau*p+.74)+.16*Sin(9*Tau*p);
        // A crescent of Martian terrain acts as a fixed horizon.
        const string mars="M-27.73 23.1 Q-1.43 10.14 27.82 22.51 Q21.86 26.31 .28 26.31 Q-19.1 26.31 -27.73 23.1Z";
        P(d,mars,soil);
        d.PushClip(Shape(mars));
        P(d,"M-30.12 25.81 Q-1.12 19.07 29.5 23.1 V29 H-29Z",red);
        Oval(d,-11.6,21.83,4.05,1.65,rock);Oval(d,6.72,20.16,3.12,1.27,rock);
        Oval(d,13.54,24.17,2.46,1.09,rock);d.Pop();
        P(d,mars,null,2.18,ink);
        // Dust fans out from the exhaust and settles before the next puff.
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            for(int j=0;j<2;j++){
                double q=Frac(3*p+.5*j+(s+1)*.08+.11);
                double r=1.66*Sin(PI*q);
                O(d,4+11.12*q,15.88-4.49*Sin(PI*q)+.78*q,r,soil);
            }
            d.Pop();
        }
        At(d,.86*Sin(Tau*p),-1.2-1.61*h,1.81*Sin(2*Tau*p));
        At(d,0,5.97);
        d.PushTransform(new ScaleTransform(.93+.13*Sin(6*Tau*p),.521+.337*burn+.12*h));
        P(d,"M-4.23 -.84 Q-5.38 4.92 0 10.11 Q5.38 4.92 4.23 -.84Z",B("FF7032"),1.83,ink);
        P(d,"M-2.46 .09 Q-2.4 3.67 0 6.87 Q2.4 3.67 2.46 .09Z",Sun);
        d.Pop();d.Pop();
        // Gold landing struts flex together as the engine throttles.
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            double spread=1.08*h;
            L(d,8.54,1.21,20.3+spread,10.98,ink,2.07);
            L(d,14.04,-4.85,21.32+spread,12.91,ink,5.46);
            L(d,14.04,-4.85,21.32+spread,12.91,amber,1.76);
            O(d,17.42+.46*spread,3.65,2.38,W,1.76,ink);
            Box(d,16.33+spread,11.9,10.41,3.65,1.73,ink);
            d.Pop();
        }
        P(d,"M-4.54 1.63 H4.54 L6.17 6.37 H-6.17Z",B("718EAA"),2.29,ink);
        // The roof antenna and the little beacon sit behind the cabin.
        L(d,-5.27,-15.22,-10.96,-22.49,ink,2.17);
        O(d,-11.26,-22.92,2.66,Sun,1.99,ink);
        Box(d,4.27,-21.31,6.11,7.2,2.91,amber,2.08,ink);
        O(d,7.33,-18.72,1.67*Pulse(3*p,.43),W);
        const string module="M-15.21 -2.66 L-11.96 -12.97 Q-10.79 -17.02 -5.63 -17.02 H5.63 Q10.79 -17.02 11.96 -12.97 L15.21 -2.66 V.49 H-15.21Z";
        P(d,module,red);d.PushClip(Shape(module));
        Box(d,-16.7,-8.68,33.4,4.18,0,W);
        P(d,"M12.32 -15.11 L7.67 1.11 H17Z",dark);
        d.Pop();P(d,module,null,2.69,ink);
        Box(d,-17.44,-2.41,34.88,5.25,1.72,amber,2.35,ink);
        L(d,-10.77,.11,-7.59,.11,ink,1.36);
        L(d,7.59,.11,10.77,.11,ink,1.36);
        O(d,0,-9.24,6.46,W,2.11,ink);
        O(d,0,-9.24,4.18,B("114680"));
        At(d,0,-9.24,4.6*Sin(2*Tau*p));
        P(d,"M-3.6 .62 L.64 -3.69 M.49 2.93 L2.87 .38",null,1.63,Aqua);d.Pop();
        d.Pop();
        Glint(d,20.33,-15.87,3.83+(twinkle?1.15*Sin(Tau*p*2):0),amber);
        Glint(d,-22.81,-8.19,2.93+(twinkle?1.01*Cos(Tau*p*3):0),red);
    }

    static void Satellite(DrawingContext d,double p,bool twinkle)
    {
        var ink=B("092638");var mint=B("58F8CF");var teal=B("00BAA0");var blue=B("07658B");
        var gold=B("FFBA28");var slate=B("5891AF");
        double pitch=Sin(Tau*2*p+.51);
        At(d,.28,.44+1.04*pitch,-26.38+5.73*Sin(Tau*p));
        // The solar wings pivot about their common axle, with fixed-width hinge gaps.
        L(d,-17.84,.93,17.84,.93,ink,6.64);L(d,-17.84,.93,17.84,.93,slate,2.27);
        foreach(int s in new[]{-1,1}){
            At(d,s*20.89,.97);
            d.PushTransform(new ScaleTransform(1,.89+.11*Sin(Tau*2*p+.68)));
            Box(d,-7.63,-10.42,15.26,20.84,1.81,blue);
            d.PushClip(Shape("M-7.47 -10.25 H7.47 V10.25 H-7.47Z"));
            Box(d,-7.52,-10.29,15.04,7.21,0,B("0097AD"));
            Box(d,-7.52,3.56,15.04,6.7,0,B("0B528D"));
            double sweep=Frac(2*p+(s==1?.08:.52));
            At(d,-18.92+37.84*sweep,0);
            P(d,"M-10.45 11 L1.83 -11 H8.73 L-3.62 11Z",B("5280FFEB"));d.Pop();
            L(d,0,-10.14,0,10.14,mint,1.25);
            foreach(double v in new[]{-3.48,3.48})L(d,-7.4,v,7.4,v,mint,1.32);
            d.Pop();Box(d,-7.63,-10.42,15.26,20.84,1.81,Brushes.Transparent,2.48,ink);
            d.Pop();d.Pop();
        }
        // Small ion plumes trail the antennas instead of the wings.
        P(d,"M-4.24 9.21 H4.24 L6.37 14.62 H-6.37Z",slate,2.11,ink);
        L(d,0,18.24,0,24.07+1.59*Sin(Tau*p*4),teal,2.66);
        foreach(int side in new[]{-1,1})
            L(d,4.67*side,18.24,4.67*side,20.79+1.07*Cos(Tau*p*4+.75*side),B("31D8D1"),2.12);
        Box(d,-8.77,-8.01,17.54,18.8,3.39,gold,2.41,ink);
        Box(d,-7.32,-6.59,14.64,4.57,1.83,B("FFE254"));
        L(d,-5.64,7.21,5.64,7.21,ink,1.71);
        O(d,0,.37,4.68,ink);
        O(d,0,.37,2.92,teal);
        O(d,.56,-.11,.9+1.11*Pulse(3*p,.47),mint);
        // The parabolic antenna scans on a gimbal and sends paired radio pulses.
        L(d,0,-8.13,0,-11.88,ink,4.78);
        At(d,0,-10.53,6+12.8*Sin(Tau*p));
        L(d,0,-1.27,0,-10.27,ink,1.89);
        P(d,"M-10.72 -5.63 Q-10.54 .85 0 1.22 Q10.54 .85 10.72 -5.63Z",W,2.42,ink);
        P(d,"M-6.84 -4.17 Q-5.26 -1.1 1.05 -.38 L-1.43 -4.17Z",mint);
        O(d,0,-9.29,2.25,gold,1.58,ink);
        for(int j=0;j<2;j++){
            double q=Frac(p*3+.5*j+.1);
            d.PushOpacity(Smooth(q/.19)*Smooth((1-q)/.32));
            At(d,0,-12.09-q*4.39,0,.56+.48*q);
            P(d,"M-5.1 0 Q0 -3.41 5.1 0",null,2.17,teal);d.Pop();d.Pop();
        }
        d.Pop();d.Pop();
        Glint(d,23.39,12.16,3.92+(twinkle?1.21*Cos(Tau*p*2):0),B("FFB319"));
        Glint(d,-5.41,22.87,2.79+(twinkle?.86*Sin(Tau*p*3):0),teal);
    }

    static void Saturn(DrawingContext d,double p,bool twinkle)
    {
        var edge=B("211643");var purple=B("945BF9");var dusk=B("5E35C6");var pink=B("FF80C0");
        double phase=Tau*(p-.047),z=Sin(phase),x=26.88*Cos(phase),y=15.83*z;
        void Moon(){
            At(d,0,0,-35);
            At(d,x,y,0,1+.098*z);
            O(d,0,0,3.74,B("58F3DF"),1.87,edge);
            O(d,.07,-1.44,1.02,W);d.Pop();d.Pop();
        }
        Glint(d,-20.26,-17.39,4.58+(twinkle?1.16*Sin(Tau*2*p+.6):0),B("FFAF1D"));
        Glint(d,22.05,15.82,4.03+(twinkle?1.02*Sin(Tau*3*p):0),purple);
        Glint(d,12.58,22.49,2.41+(twinkle?.75*Cos(Tau*3*p):0),pink);
        At(d,0,-.39+1.08*Sin(2*Tau*p),-18.81+3.06*Sin(Tau*p));
        // Paint the night side of the ring first. A moon changes draw order
        // only at the two points where it clears the planet's silhouette.
        const string back="M-26.57 0 C-26.57 -12.12 26.57 -12.12 26.57 0";
        const string front="M-26.57 0 C-26.57 12.12 26.57 12.12 26.57 0";
        if(z<0)Moon();
        P(d,back,null,8.16,edge);P(d,back,null,3.77,B("FFAB28"));
        O(d,0,0,19.07,purple);
        d.PushClip(Shape("M-19.07 0 A19.07 19.07 0 1 1 19.07 0 A19.07 19.07 0 1 1 -19.07 0Z"));
        P(d,"M-21.2 -17.27 Q0 -5.84 21.2 -17.27 V-20.15 H-21.2Z",B("E8ACFF"));
        P(d,"M-21.2 -14.37 Q-.21 -2.52 21.2 -14.37",null,3.44,pink);
        P(d,"M-20.82 3.34 Q1.14 11.4 21.03 3.34 V21.33 H-20.82Z",dusk);
        P(d,"M-20.71 9.26 Q0 17.81 20.71 9.26",null,2.98,pink);
        At(d,.94*Sin(Tau*p*2),-.63,1.6*Sin(2*Tau*p));
        double lid=1-Pulse(p-.46,.055);
        foreach(int s in new[]{-1,1}){
            Oval(d,7.99*s,-.62,2.03,.46+2.56*lid,edge);
            if(lid>.34)O(d,7.99*s-.46,-1.64,.72*lid,W);
            Oval(d,11.86*s,2.81,2.67,1.34,B("FF97BF"));
        }
        P(d,"M-2.7 1.42 Q0 5.59 2.7 1.42",null,1.93,edge);d.Pop();
        P(d,"M-15.22 -5.05 Q-13.96 -10.09 -8.74 -13.41",null,2.22,W);
        d.Pop();O(d,0,0,19.07,Brushes.Transparent,2.64,edge);
        P(d,front,null,8.16,edge);P(d,front,null,3.86,Sun);
        P(d,"M-25.95 .97 Q-24.82 3.23 -18.76 5.3",null,1.39,B("FFFAB6"));
        if(z>=0)Moon();d.Pop();
    }

    static void Walker(DrawingContext d,double p,bool twinkle)
    {
        var cobalt=B("146CFE");var deep=B("0C2462");var sky=B("98D8FF");
        var glow=B("67FAFF");var saffron=B("FFA922");var ink=B("091D3D");
        double drift=Sin(Tau*p),kick=Sin(Tau*2*p-.25);
        Glint(d,-22.31,-14.68,3.81+(twinkle?1.04*Cos(Tau*2*p+.3):0),B("FFB309"));
        Glint(d,20.14,-21.42,3.44+(twinkle?.84*Sin(Tau*3*p):0),cobalt);
        Glint(d,22.13,15.73,2.97+(twinkle?1.08*Cos(Tau*2*p+.37):0),B("28B6FF"));
        At(d,-.78+.91*drift,-.33+1.63*Sin(Tau*2*p+.22),9.71+4.73*drift);
        // The backpack sits behind both shoulders. The suit drifts about its centre of mass.
        Box(d,-13.89,-3.13,18.45,18.43,3.08,cobalt,2.36,ink);
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            At(d,4.31,13.82,-22.22-12.8*s*kick);
            Box(d,-3.6,-2.86,7.48,13.16,3.45,W,2.32,ink);
            Box(d,-2.59,3.06,5.41,2.48,.15,sky);
            Box(d,-3.87,6.61,9.04,5.08,2.39,cobalt,2.15,ink);
            d.Pop();d.Pop();
        }
        At(d,-8.96,5.54,53.75+10.94*kick);
        Box(d,-3.19,-1.77,6.38,10.06,3,W,2.23,ink);
        L(d,-2.17,5.15,2.25,5.15,saffron,1.99);
        Oval(d,0,9.48,3.86,3.69,W,2.16,ink);d.Pop();
        // A bent arm with the wave pivot at the elbow.
        L(d,8.16,5.46,16.18,4.23,ink,9.14);L(d,8.16,5.46,16.18,4.23,W,4.37);
        At(d,16.18,4.23,21.2+14.3*Sin(Tau*3*p+.42));
        L(d,0,.14,0,-7.09,ink,8.47);L(d,0,.14,0,-7.09,W,4.22);
        L(d,-2.24,-3.08,2.24,-3.08,cobalt,2.46);
        P(d,"M-2.67 -6.04 Q-6.82 -8.71 -4.32 -10.13 L-2.81 -9.62 L-2.8 -11.42 C-2.88 -15.88 4.37 -15.74 4.37 -10.91 Q4.82 -3.45 -2.67 -6.04Z",W,2.14,ink);
        d.Pop();
        Box(d,-9.62,-1,19.24,17.74,4.82,W,2.54,ink);
        Box(d,-6.12,6.03,12.24,7.55,1.84,sky,1.88,ink);
        L(d,-3.03,9.79,-1.57,9.79,deep,1.85);
        O(d,2.89,9.79,1.54,Pulse(3*p,.42)>.48?B("FF5C27"):Sun);
        // Helmet, side couplings and cobalt visor. Only the eyes blink.
        At(d,-.65,-10.25,-4.51+3.38*Sin(Tau*2*p-.32));
        foreach(int s in new[]{-1,1}){
            Box(d,15.52*s-2.93,-2.81,5.87,9.73,2.58,sky,2.35,ink);
        }
        const string shell="M-16.04 1.56 C-16.85 -20.15 16.85 -20.15 16.04 1.56 Q16.04 14.26 3.29 14.26 H-3.29 Q-16.04 14.26 -16.04 1.56Z";
        P(d,shell,W,2.69,ink);
        const string visor="M-12.15 1.17 Q-12.15 -7.68 -.01 -7.68 Q12.37 -7.68 12.15 1.17 Q12.15 10.49 0 10.42 Q-12.15 10.49 -12.15 1.17Z";
        P(d,visor,deep);d.PushClip(Shape(visor));
        P(d,"M-14.2 -.97 Q-5.28 -8.07 15.42 -1.04 V-9 H-14.2Z",cobalt);
        P(d,"M-14.37 6.22 Q2.88 10.63 14.37 6.22 V12 H-14.37Z",B("2248BD"));
        At(d,.64*Sin(Tau*p*2),0);
        P(d,"M-9.72 -.64 Q-8.97 -3.11 -5.57 -4.16",null,1.67,W);d.Pop();
        d.Pop();P(d,visor,null,2.07,ink);
        double eye=1-Pulse(p-.463,.055);
        foreach(int s in new[]{-1,1})Oval(d,.82+s*5.16,1.99,1.46,.34+1.78*eye,glow);
        P(d,"M-.81 4.23 Q.9 5.96 2.69 4.11",null,1.15,glow);
        d.Pop();d.Pop();
    }
}
