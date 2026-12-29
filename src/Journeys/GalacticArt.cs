// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal sealed class GalacticArt:JourneyArt
{
    internal GalacticArt(int index):base(All[index]){}
    private static readonly Theme[] All=[
        new(0,"赤焰恒星","#FFF6F5","#CFB3B6","#422A2E","#FF534B","#C33A39","#FF8475","#FF776F","#2A1015","#FFD271","#F1C6B8","#FF5755","#0F080A"),
        new(1,"银河蓝鲸","#F1FAFF","#A4BACF","#24384A","#3AABFF","#3479D8","#62D2FF","#52BEFF","#091B36","#78F5FF","#B6DAF6","#46CAFF","#070911"),
        new(2,"青柠星客","#F4FFF2","#AEC2B1","#2D3E34","#89E640","#66A93B","#AEF969","#A0F958","#142310","#C7FF84","#C5EAC5","#97FB45","#080D09"),
        new(3,"蔷薇彗星","#FFF3FC","#CEB1C9","#42283C","#FF5EAB","#CB408A","#FF90CB","#FF83BF","#2B0F24","#FFB6EB","#ECBEE4","#FF75BE","#0E080F")
    ];

    protected override void Vehicle(DrawingContext d,int i,double p,bool twinkle)
    {
        switch(i){
            case 0: Solar(d,p,twinkle);break;
            case 1: Whale(d,p,twinkle);break;
            case 2: Visitor(d,p,twinkle);break;
            case 3: Comet(d,p,twinkle);break;
        }
    }

    static void Stars(DrawingContext d,Theme c)
    {
        (double x,double y)[] stars=[(78,-51),(98,-46),(117,-53),(138,-48),(167,-53),(192,-46),(201,-51),(224,-53),(261,-47),(270,-51),
            (74,-10),(90,-14),(116,-8),(130,-13),(155,-8),(171,-11),(189,-14)];
        for(int j=0;j<stars.Length;j++){
            var (x,y)=stars[j];
            d.PushOpacity(.41+.09*((j+c.ID)%4));
            O(d,x+.5,y+.5,j%5==2?1:.71,j%3==0?c.Cool:c.Border);d.Pop();
        }
        Glint(d,152,-50.21,2.65,c.Cool);
        Glint(d,101,-11.46,1.92,c.Done);
    }
    const string Fin="M0 7.22 Q-.68 .44 -5.14 -.73 Q-9.78 -1.86 -10.74 -7.67 Q-3.78 -8.08 0 -3.54 Q3.63 -8.08 10.74 -7.67 Q9.78 -1.86 5.14 -.73 Q.68 .44 0 7.22Z";
    internal override void Header(DrawingContext d,double x,double y,double w)
    {
        At(d,x,y+61);
        var line=Paint.Route;
        Stars(d,Paint);
        Box(d,0,1.33,w,1.9,0,line);
        switch(Paint.ID){
            case 0:
                L(d,72,-1.63,w-84,-1.63,B("C3323C"),1.21);
                L(d,w-16,-1.63,w,-1.63,B("C3323C"),1.21);
                At(d,w-50,1.23);
                P(d,"M-30 0 Q-17.2 -1 -9.66 -6.71 C-4.91 -10.96 5.96 -10.94 10.41 -6.07 Q18.64 -.81 30 0Z",B("FF413D"));
                P(d,"M-8.97 0 Q0 -13.01 8.97 0Z",Paint.Done);
                for(int j=-2;j<=2;j++){
                    At(d,0,0,j*29);
                    L(d,0,-12.48,0,j%2==0?-16.54:-14.51,Paint.Done,1.92);d.Pop();
                }
                d.Pop();break;
            case 1:
                At(d,w-49,.93);
                P(d,"M-40 -.54 Q-35.4 -6.97 -28.43 -4.01 Q-19.17 -.18 -13.21 -4.36 Q-7.11 -8.29 -.39 -3.08 Q5.76 1.06 12.41 -3.98 Q19.31 -9.31 24.29 -4.25 Q29.24 .17 36.47 -.05",null,1.73,Paint.Done);
                At(d,6.99,-7.31,12,.89);
                P(d,Fin,Paint.Route,1.31,Paint.Done);d.Pop();
                Glint(d,-15.47,-11.66,2.86,Paint.Cool);
                O(d,22.38,-9.39,1.46,Paint.Cool);d.Pop();break;
            case 2:
                for(int j=74;j<w-86;j+=10)Box(d,j,-2.88,6,1.66,.65,B("58993A"));
                At(d,w-48,-5.88);
                L(d,-31,1.03,-22,1.03,line,1.61);
                L(d,22,1.03,31,1.03,line,1.61);
                for(int j=-4;j<=4;j++){
                    double h=(j==0?7.7:Abs(j)==1?4:Abs(j)==2?5.67:Abs(j)==3?2.81:1.36);
                    L(d,j*4.29,-h*.99,j*4.29,h*.68,j==0?B("E1FFB9"):line,2.13);
                }
                O(d,-34,1,1.82,Paint.Done);O(d,34,1,1.82,Paint.Done);
                d.Pop();break;
            case 3:
                At(d,w-49,-6.53);
                P(d,"M-29.76 1.47 Q-7.71 1.94 22.42 -6.08 M-9.18 5.13 Q4.03 5.37 19.41 .91",null,1.81,line);
                At(d,-19.67,-1.14,-11,.42);
                P(d,Rose,Paint.Done,3.58,B("F666B0"));d.Pop();
                Glint(d,27.37,-6.34,3.53,B("FFF5D2"));Glint(d,14.33,4.76,2.37,Paint.Done);
                d.Pop();break;
        }
        d.Pop();
    }
    protected override void Route(DrawingContext d,Theme c,double y,double h)
    {
        var line=c.Route;
        At(d,0,y);
        switch(c.ID){
            case 0:
                Box(d,-1.45,0,2.9,h,0,line);
                P(d,"M0 21.76 L3.43 27 0 32.24 -3.43 27Z",c.Done,1.58,c.Night);break;
            case 1:
                O(d,.03,18.4,1.58,c.Done);
                O(d,-1.71,26.23,2.62,c.Night,1.76,line);O(d,1.5,33.19,1.72,line);
                break;
            case 2:
                Box(d,-1.27,0,2.54,h,0,line);
                L(d,-3.63,24.08,3.63,24.08,c.Cool,1.76);
                L(d,-2.74,28.91,2.74,28.91,c.Cool,1.76);break;
            case 3:
                for(int j=0;j<2;j++){
                    double s=j==0?-1:1;
                    L(d,s*1.93,0,s*1.93,19.11,line,1.45);
                    L(d,s*1.93,34.89,s*1.93,h,line,1.45);
                }
                Glint(d,0,27,4.96,c.Done);break;
        }
        d.Pop();
    }
    const string Drop="M-1.96 -11.39 Q0 -13.71 1.96 -11.39 C5.26 -7.54 10.43 -2.02 10.43 2.23 A10.43 9.27 0 0 1 -10.43 2.23 C-10.43 -2.02 -5.26 -7.54 -1.96 -11.39Z";
    static void Antenna(DrawingContext d,Brush fill,Brush stroke,double width)
    {
        for(int j=-1;j<=1;j+=2){
            L(d,j*5.31,-6.44,j*8.38,-11.61,stroke,2.03);
            O(d,j*8.38,-11.61,2.12,stroke);
        }
        Box(d,-11.42,-7.82,22.84,18.48,7.45,fill,width,stroke);
    }
    protected override void Station(DrawingContext d,int i,int row,double p)
    {
        var c=All[i];var ink=c.Cool;var face=c.Night;
        double q=Pulse(p-row/3.0,.318);
        switch(i){
            case 0:
                O(d,0,0,12.53,face);
                for(int j=0;j<8;j++){
                    At(d,0,0,22.5+45*j);
                    L(d,0,-11.63,0,-13.36,ink,2.06);d.Pop();
                }
                O(d,0,0,8.68,face,2.13,ink);
                if(q>.01)O(d,0,0,5.15*q,c.Done);break;
            case 1:
                P(d,Drop,face,2.28,ink);
                if(q>.01){
                    At(d,0,2.33,0,.61*q);
                    P(d,Fin,c.Done,1.24,c.Done);d.Pop();
                }
                break;
            case 2:
                Antenna(d,face,ink,2.28);
                if(q>.01){
                    At(d,0,1.38,0,q);
                    for(int s=-1;s<=1;s+=2){
                        At(d,s*4.67,-.18,29*s);
                        Oval(d,0,0,2.43,3.62,c.Done);d.Pop();
                    }
                    d.Pop();
                }
                break;
            case 3:
                At(d,0,.29,0,.8);
                P(d,Rose,face,2.85,ink);
                if(q>.01)Glint(d,0,.34,7.86*q,B("FFF5D2"));
                d.Pop();break;
        }
    }
    protected override void Finish(DrawingContext d,int i)
    {
        var c=All[i];var ink=c.Night;
        switch(i){
            case 0:
                for(int j=0;j<10;j++){
                    At(d,0,0,36*j+9);
                    P(d,"M-4.36 -10.21 L0 -15.21 4.36 -10.21Z",c.Done);d.Pop();
                }
                O(d,0,0,11.88,c.Done);break;
            case 1:At(d,0,0,0,1.23);P(d,Drop,c.Done);d.Pop();break;
            case 2:At(d,0,.51,0,1.11);Antenna(d,c.Done,c.Done,1.89);d.Pop();break;
            case 3:At(d,0,.22,0,.927);P(d,Rose,c.Done,1.61,c.Done);d.Pop();break;
        }
        At(d,0,i is 1 or 2?1.98:.36,0,i==3?.83:.95);
        P(d,"M-6.1 -.2 L-1.66 4.6 6.2 -4.9",null,3.65,ink);d.Pop();
    }

    // A softly rounded five-point star shared by the comet and its stops.
    const string Rose="M-2.14 -14.68 Q0 -18.63 2.14 -14.68 L5.56 -7.45 13.92 -6.21 Q18.79 -5.51 15.08 -1.97 L9.14 3.6 10.49 11.64 Q11.14 16.46 6.77 14.03 L0 10.49 -6.77 14.03 Q-11.14 16.46 -10.49 11.64 L-9.14 3.6 -15.08 -1.97 Q-18.79 -5.51 -13.92 -6.21 L-5.56 -7.45Z";
    static void Comet(DrawingContext d,double p,bool twinkle)
    {
        var coral=B("FF438C");var magenta=B("B42E9F");var pink=B("FF82BD");
        var cream=B("FFF5D2");var milk=B("FFF7FF");var blush=B("FFB5E4");
        Shine(d,-18.84,-16.73,3.02+(twinkle?.98*Cos(Tau*3*p):0),blush);
        Shine(d,16.56,17.69,3.99+(twinkle?.91*Sin(Tau*2*p):0),cream);
        double a=Sin(Tau*p),u=Cos(Tau*2*p);
        At(d,1.19*a,-.39+1.09*u);
        // Three trails unfurl one after another.
        At(d,-9.23,8.87,1.92*Sin(2*Tau*p));
        At(d,0,0,-1.85*u);
        P(d,"M-5.92 -.07 C-3.06 -19.06 9.59 -28.26 33.22 -33.94 Q23.67 -26.31 22.41 -15.62 L.63 8.61Z",magenta);
        P(d,"M-4.03 -1.13 C-2.96 -16.74 12.41 -28.61 33.22 -33.94 Q11.67 -23.48 12.51 -7.1Z",pink);
        P(d,"M1.3 -1.14 C18.41 -10.77 28.07 -17.81 36.03 -26.52 C33.2 -3.81 15.66 6.93 1.1 9.37Z",magenta);
        P(d,"M5.81 4.22 C17.53 -5.23 26.41 -6.84 36.03 -26.52 Q31.93 -5.13 13.43 1.93Z",pink);
        P(d,"M-1.41 -3.86 C5.98 -20.81 23.67 -21.42 35.36 -33.86 Q30.11 -12.79 3.43 5.79Z",coral);
        P(d,"M4.96 -2.53 C13.83 -16.38 25.27 -16.86 32.42 -28.43 Q27.69 -14.96 4.96 -2.53Z",blush);
        P(d,"M8.69 -.61 Q21.21 -7.98 26.18 -14.21",null,2.18,cream);
        P(d,"M2.97 -10.13 Q8.76 -21 16.45 -23.81",null,1.91,milk);d.Pop();
        for(int j=0;j<3;j++){
            double t=Frac(2*p+j/3.0);
            d.PushOpacity(Smooth(t/.27)*Smooth((1-t)/.31));
            Glint(d,6.37+t*26.72,-3.86-t*24.66,2.79+Sin(PI*t),milk);
            d.Pop();
        }
        At(d,0,0,-17.14+7.87*Sin(Tau*p+.72),.99+.03*Cos(Tau*3*p));
        P(d,Rose,pink,5.37,magenta);
        d.PushClip(Shape(Rose));
        P(d,"M-17 -6.81 L-.04 1.14 -13.15 16.28 -21.11 -.44Z M-.04 1.14 L12.23 16.41 19.54 -6.16Z",coral);
        P(d,"M-15.02 -7.31 L-.04 1.14 .01 -18.06Z M-.04 1.14 L-10.42 15.97 10.22 16.31Z",blush);
        P(d,"M.01 -18.06 L-.04 1.14 16.61 -6.11Z",B("FFD0ED"));d.Pop();
        P(d,Rose,null,2.34,milk);
        Glint(d,-.32,.58,6.75+(twinkle?.73*Sin(2*Tau*p):0),cream);
        d.Pop();d.Pop();d.Pop();
        for(int j=0;j<2;j++){
            double t=Frac(2*p+.49*j);
            double x=j==0?-8+19*t:12+15*t;
            double y=j==0?-11.1-15.68*t:12.31-10.81*t;
            d.PushOpacity(Smooth(t/.25)*Smooth((1-t)/.26));
            L(d,x,y,x+2.33,y-2.19,j==0?pink:blush,1.76);
            d.Pop();
        }
        O(d,-26.31,-8.86,1.39+.5*Sin(3*Tau*p),milk);
        O(d,25.11,10.69,1.39+.41*Cos(3*Tau*p),pink);
    }

    static void Solar(DrawingContext d,double p,bool twinkle)
    {
        var red=B("FF3840");var orange=B("FF7720");var gold=B("FFC032");
        var lemon=B("FFE764");var hot=B("FFF3AB");var deep=B("E51D46");
        // Plasma follows a closed arc visible off the solar limb.
        void Flare(double angle,double strength)
        {
            At(d,0,0,angle);
            At(d,0,-13.89,0,strength);
            const string arc="M-8.61 .81 C-13.48 -21.03 17.31 -17.09 8.45 .71";
            P(d,arc,null,4.34,red);
            P(d,arc,null,1.47,gold);
            P(d,"M-.3 -13.58 Q5.06 -13.8 8.08 -9.36",null,1.58,hot);
            d.Pop();d.Pop();
        }
        O(d,0,0,26.98+1.27*Sin(3*Tau*p),B("10FF4848"));
        O(d,0,0,23.76,B("23FF3840"));
        for(int j=0;j<12;j++){
            double a=j*30+p*90;
            double s=j%3==0?1.01:j%3==1?.75:.87;
            At(d,0,0,a);
            At(d,0,-15.3,0,s*(1+.117*Sin(Tau*3*p+j*Tau/3)));
            P(d,"M-8.04 .32 Q-4.01 -1.88 -3.19 -6.16 Q-2.47 -9.66 3.86 -11.78 Q1.3 -8.31 5.83 -4.44 L8.38 .26 -1.93 2.85Z",j%3==1?deep:red);
            P(d,"M-4.72 .18 Q-3.96 -3.33 1.26 -7.46 Q-.02 -4.44 4.07 -.55 L-.49 2.56Z",orange);
            d.Pop();d.Pop();
        }
        Flare(44+5.51*Sin(Tau*p),.89+.096*Cos(Tau*2*p));
        Flare(231+3.55*Cos(Tau*p),.73+.115*Sin(Tau*2*p));
        const string disk="M-17.24 0 A17.24 17.24 0 1 1 17.24 0 A17.24 17.24 0 1 1 -17.24 0Z";
        O(d,0,0,18.33,deep,1.62,red);
        P(d,disk,gold);d.PushClip(Shape(disk));
        At(d,0,0,-16+3*Sin(Tau*p));
        P(d,"M-24 3.86 Q-15.76 7.5 -8.37 4.94 C3.13 .92 8.79 8.44 20.54 -5.97 L21.94 22.39 H-22.04Z",orange);
        P(d,"M-18.5 8.93 C-8.49 16.83 -2.36 8.01 3.73 10.93 Q14.68 14.31 19.5 3.91 V24 H-20Z",red);
        P(d,"M-21.34 -1.06 C-11.36 -7.88 -.35 1.62 4.43 -6.71 Q8.82 -12.17 20.31 -10.51 L14.96 -20.72 H-19.03Z",lemon);
        At(d,2.2*Sin(Tau*p),.64*Cos(2*Tau*p));
        P(d,"M-6.04 -6.81 Q.92 -4.45 4.61 -9.41",null,1.85,hot);
        P(d,"M-5.39 7.11 Q-.29 5.67 4.69 7.85",null,1.78,gold);
        O(d,10.45,-1.64,1.72,orange);O(d,6.33,.45,.82,orange);
        O(d,-8.55,.86,1.37,lemon);
        d.Pop();d.Pop();d.Pop();
        P(d,disk,null,2.18,hot);
        P(d,"M-13.06 -4.33 Q-11.41 -10.51 -5.39 -12.34",null,2.71,W);
        Shine(d,19.58,18.94,3.99+(twinkle?.99*Sin(2*Tau*p):0),lemon);
        Shine(d,-19.74,-18.67,3.37+(twinkle?1.07*Cos(3*Tau*p):0),hot);
        for(int j=0;j<5;j++){
            double q=Frac(2*p+j/5.0);
            At(d,0,0,j*73.0-9-11*q);
            d.PushOpacity(Smooth(q/.14)*Smooth((1-q)/.29));
            O(d,0,-21.83-6.94*q,1.22-.49*q,j%2==0?orange:lemon);
            d.Pop();d.Pop();
        }
    }

    static void Visitor(DrawingContext d,double p,bool twinkle)
    {
        var ink=B("151D2C");var lime=B("86EB34");var pear=B("C6FF76");
        var ice=B("C3F8FF");var cyan=B("73EEFE");var white=B("F3FFFF");
        var shadow=B("3B829A");var green=B("57B442");
        double wave=Sin(2*Tau*p);
        Shine(d,20.46,-15.92,3.59+(twinkle?1.3*Cos(Tau*2*p):0),pear);
        Shine(d,-25.02,18.65,3.34+(twinkle?.88*Sin(3*Tau*p):0),cyan);
        O(d,25.72,-8.4,1.23+.46*Sin(2*Tau*p),W);
        At(d,-2.68,-.96+1.61*wave,3.12*Sin(Tau*p));
        // Headset and curved glass faceplate.
        Box(d,-24.46,-6.44,48.92,14.42,5.46,shadow,2.17,ice);
        Box(d,-15.39,14.13,30.78,10.89,4.32,shadow,2.36,ice);
        O(d,0,-.68,21.25,B("15334A"),2.68,ice);
        O(d,0,-.68,18.38,B("092131"),1.11,shadow);
        const string dome="M-19.17 -.68 A19.17 19.17 0 1 1 19.17 -.68 A19.17 19.17 0 1 1 -19.17 -.68Z";
        d.PushClip(Shape(dome));
        P(d,"M-21.8 16.31 Q0 21.89 22.03 -12.76 L24.84 22.26 H-22.87Z",B("184D5C"));
        At(d,-.76+.74*Sin(Tau*p-.28),1+.43*Cos(Tau*2*p),-5*Sin(Tau*p));
        for(int s=-1;s<=1;s+=2){
            Flip(d,s);
            At(d,5.1,-6.5,8.3*Cos(Tau*3*p+s*.3));
            L(d,0,0,2.26,-5.98,pear,1.84);
            O(d,2.49,-6.41,2.51,lime,1.06,pear);
            O(d,3.19,-7.17,.79,W);d.Pop();d.Pop();
        }
        const string head="M-14.66 1.92 C-14.95 -12.11 14.95 -12.11 14.66 1.92 Q14.12 11.87 2.49 14.67 Q0 15.27 -2.49 14.67 Q-14.12 11.87 -14.66 1.92Z";
        P(d,head,lime);
        d.PushClip(Shape(head));
        P(d,"M-18.02 -1.63 Q-10.84 .19 -4.71 -3.02 Q6.31 -8.89 15.48 -2.72 L10.67 -12.28 H-13.31Z",pear);
        P(d,"M-15.14 3.74 Q1.41 21.23 15.26 2.12 L14.88 17.25 H-14.99Z",green);
        d.Pop();P(d,head,null,1.43,pear);
        double blink=Pulse(p-.225,.049)+Pulse(p-.666,.049);
        for(int s=-1;s<=1;s+=2){
            Flip(d,s);
            At(d,6.34,2.46,29);
            d.PushTransform(new ScaleTransform(1,1-.95*blink));
            Oval(d,0,0,3.72,5.04,ink);
            O(d,.41,-1.95,1.24,W);O(d,-1.16,.63,.63,cyan);d.Pop();d.Pop();
            Oval(d,10.06,6.65,1.96,.96,B("FF9D9E"));d.Pop();
        }
        P(d,"M-2.33 8.02 Q0 10.94 2.33 8.02",null,1.57,ink);d.Pop();
        // Keep the central glass clear. A small reflection glides near the rim.
        At(d,0,0,-7.61+5.46*Sin(Tau*p));
        P(d,"M-17.26 -5.49 Q-15.5 -11.36 -12.41 -13.41",null,2.14,white);
        P(d,"M14.34 8.34 L16.44 4.68",null,1.97,cyan);d.Pop();d.Pop();
        Box(d,-12.76,16.67,25.52,7.12,3.24,ink,1.88,ice);
        L(d,-8.51,20.12,-4.38,20.12,cyan,1.65);
        O(d,6.82,20.13,1.95,pear);
        O(d,1.57,20.13,1.63,Pulse(p-.25,.24)>.45?lime:shadow);
        // Two fingers make a V. The glove pivots around its cuff.
        At(d,22.11,18.59,8.15*Sin(3*Tau*p)-2.5);
        const string glove="M-5.74 1.26 Q-9.77 -4.34 -6.18 -6.52 L-7.82 -12.36 C-8.88 -17.07 -3.92 -17.77 -2.5 -14.03 L-.51 -9.09 2.38 -14.1 C4.6 -17.82 8.83 -15.66 7.18 -11.34 L5.02 -6.35 Q9.33 -3.43 4.71 2.17 Q-.58 5.11 -5.74 1.26Z";
        P(d,glove,ice,3.51,ink);P(d,glove,white,1.42,ice);
        P(d,"M-6.86 -5.4 C-4.26 -7.32 .22 -4.59 -.61 -2.85 L-2.05 -1.26 M4.71 -6.53 L3.21 -4.22",null,1.59,shadow);
        Box(d,-5.72,1.97,11.58,4.49,1.76,lime,1.62,ink);
        d.Pop();d.Pop();
    }

    static void Whale(DrawingContext d,double p,bool twinkle)
    {
        var ink=B("081631");var dark=B("142D8B");var blue=B("2656DE");
        var surf=B("5BE9FF");var rim=B("A5FAFF");var belly=B("E8FBFF");var gold=B("FFE764");
        Shine(d,18.1,18.1,3.53+(twinkle?.77*Cos(Tau*2*p):0),surf);
        Shine(d,-22.2,20.32,2.71+(twinkle?.55*Sin(Tau*3*p):0),belly);
        O(d,7,-20.38,.98+.49*Cos(Tau*2*p),belly);
        At(d,-2.22+.51*Cos(Tau*p),.15+1.62*Sin(Tau*2*p),3.31*Sin(Tau*p-.7));
        // A spout with a five-point star, two smaller stars and a few moving droplets.
        At(d,-10.56,-11.85,4.59*Sin(Tau*2*p));
        P(d,"M-.39 1.02 Q-.28 -8.53 -7.02 -8.27 M.22 -.04 Q1.48 -6.96 7.32 -6.6",null,1.89,surf);
        for(int i=0;i<2;i++){
            double q=Frac(2*p+.5*i);
            d.PushOpacity(Smooth(q/.16)*Smooth((1-q)/.28));
            foreach(int s in new[]{-1,1}){
                O(d,(10.11+4.13*q)*s,(s==1?-4.43:-4.62)+6.18*q*q,1.31-.44*q,belly);
            }
            d.Pop();
        }
        At(d,.11,-10.61+.86*Sin(Tau*3*p),-12+11*Cos(Tau*2*p));
        Burst(d,0,0,4.16,gold);d.Pop();
        Glint(d,10.81,-8.1,2.32+(twinkle?.78*Cos(Tau*2*p):0),rim);
        Glint(d,-11.47,-8.89,2.33+(twinkle?.7*Sin(Tau*3*p):0),belly);
        d.Pop();
        // The tail bends at the narrow base. The back covers the joint.
        At(d,16.61,1.68,10.62*Sin(2*Tau*p+.7));
        const string fluke="M-3.81 3.02 Q.89 -.76 -.68 -6.32 Q-8.15 -8.26 -7.46 -17.41 Q-1.46 -17.92 2.25 -11.78 Q6.87 -16.44 12.74 -14.97 Q11.77 -6.24 4.62 -5.4 Q4.14 1.3 -1.61 4.17Z";
        P(d,fluke,blue,2.28,rim);
        P(d,"M-5.98 -15.97 Q-.57 -15.37 1.49 -9.29 Q-3.02 -9.42 -5.98 -15.97 M3.22 -8.47 Q6.36 -13.44 10.84 -13.79 Q8.61 -9.74 3.22 -8.47",surf);
        d.Pop();
        const string body="M-25.87 2.13 C-25.17 -10.06 -12.98 -16.74 -1.03 -10.82 C7.14 -6.76 11.21 .34 17.71 -1.38 L19.92 .19 C16.46 13.22 .68 20.89 -13.29 16.28 Q-26.21 12.92 -25.87 2.13Z";
        P(d,body,blue);
        d.PushClip(Shape(body));
        P(d,"M-27.65 -6.21 Q-11.59 -20.32 2.98 -5.49 Q-9.1 -11.91 -17.77 -6.71 Q-21.21 -4.93 -28.24 3.51Z",B("3B9BFF"));
        P(d,"M-29 6.74 C-13.28 2.83 -1.08 15.62 17.55 -.8 H23.33 V22 H-26.22Z",dark);
        P(d,"M-25.92 4.69 Q-18.42 10.43 -11.62 9.06 Q7.46 15.44 19.82 .78 L12.49 20.66 H-23.57Z",belly);
        P(d,"M-24.58 11.19 Q-20.53 13.88 -10.44 11.82 M-15.46 15.77 Q-11.26 14.22 -6.91 14.12",null,1.03,B("83CEFF"));
        d.Pop();
        P(d,"M19.71 .55 C15.82 13.54 .68 20.89 -13.29 16.28 Q-26.21 12.92 -25.87 2.13 C-25.17 -10.06 -12.98 -16.74 -1.03 -10.82 C7.14 -6.76 11.21 .34 16.62 -1.24",null,2.32,rim);
        P(d,"M-21.91 -2.12 Q-20.15 -6.21 -15.73 -7.9",null,2.24,belly);
        // The constellation stays attached to the whale as it swims.
        At(d,-.14,-2.68);
        P(d,"M-6.44 -.93 L-.91 -2.92 2.64 1.31 8.26 1.12",null,.93,surf);
        Glint(d,-6.44,-.93,2.31+(twinkle?.73*Cos(Tau*p*2):0),gold);
        O(d,-.91,-2.92,1.16,belly);O(d,2.64,1.31,1.1,belly);
        Glint(d,8.26,1.12,2.34+(twinkle?.67*Sin(Tau*p*3):0),rim);d.Pop();
        double blink=Pulse(p-.34,.045)+Pulse(p-.82,.044);
        if(blink>.81)P(d,"M-17.72 2.25 Q-15.33 4.01 -12.58 2.25",null,1.66,ink);
        else{
            double v=1-.89*blink;
            Oval(d,-15.28,1.39,2.81,3.23*v,ink);
            O(d,-14.4,1.41-1.15*v,1.02*v,W);
        }
        Oval(d,-10.76,4.36,2.81,1.44,B("FF9BC5"));
        P(d,"M-25.36 4.54 Q-23.39 7.14 -19.25 5.52",null,1.67,ink);
        At(d,-3.69,8.66,-14.19*Sin(2*Tau*p+.96));
        P(d,"M-2.14 .12 Q.87 10.28 10.63 10.53 Q12.16 2.7 2.52 -1.38",blue,2.05,rim);
        P(d,"M2.26 3.42 Q4.42 5.89 7.49 7.05",null,1.65,surf);d.Pop();d.Pop();
    }
}
