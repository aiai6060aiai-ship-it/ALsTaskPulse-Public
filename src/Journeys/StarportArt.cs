// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal sealed class StarportArt:JourneyArt
{
    internal StarportArt(int index):base(All[index]){}
    private static readonly Theme[] All=[
        new(0,"星轨列车","#FFFAEF","#C9BCA6","#413725","#FFBE29","#CC8B22","#FFCF52","#FFCA3E","#261D0C","#FFF19B","#E9D9AF","#FFC832","#0C0B08"),
        new(1,"星云水母","#F6F3FF","#BDB4D7","#332A4B","#995EFF","#824DCD","#C792FF","#B888FF","#1E1036","#FFA4EC","#E2C8F9","#BA81FF","#0A0812"),
        new(2,"赤狐领航","#FFF6F2","#C4B1AF","#442D2B","#FF5A3D","#D94129","#FF8664","#FF795C","#2B130F","#FFBD74","#F4D0BA","#FF6046","#0F0909"),
        new(3,"观星小站","#EFFFFE","#A4C3C1","#203D40","#16D8BF","#11A99E","#42F4CF","#38E7C7","#082528","#94F9FF","#B4E8E0","#2DECCC","#060D0E")
    ];

    protected override void Vehicle(DrawingContext d,int i,double p,bool twinkle)
    {
        switch(i){
            case 0: Express(d,p,twinkle);break;
            case 1: Jelly(d,p,twinkle);break;
            case 2: Fox(d,p,twinkle);break;
            case 3: Observatory(d,p,twinkle);break;
        }
    }

    static void Stars(DrawingContext d,Theme c)
    {
        (double x,double y)[] stars=[(76,-47),(95,-53),(112,-48),(136,-52),(171,-48),(189,-52),(210,-46),(236,-52),(259,-49),(275,-51),
            (78,-13),(94,-9),(121,-13),(143,-8),(161,-13),(180,-9),(197,-14)];
        for(int j=0;j<stars.Length;j++){
            var (x,y)=stars[j];
            d.PushOpacity(.39+.09*((j+c.ID)%4));
            O(d,x+.5,y+.5,j%5==2?1:.71,j%3==0?c.Cool:c.Border);d.Pop();
        }
        Glint(d,154,-49.51,2.54,c.Cool);
        Glint(d,108,-11.54,1.98,c.Done);
    }
    internal override void Header(DrawingContext d,double x,double y,double w)
    {
        At(d,x,y+61);
        var c=Paint;
        Stars(d,c);
        Box(d,0,1.28,w,1.98,0,c.Route);
        switch(c.ID){
            case 0:
                At(d,w-51,-.42);
                P(d,"M-48 .91 Q-7.08 1.31 10.88 -10.51 M-16.42 .91 Q-.28 .11 12.88 -8.09",null,1.51,c.Route);
                for(int j=0;j<5;j++){
                    double u=j*.2;
                    L(d,-22.61+36*u,-2.06-9.56*u*u,-12.54+31.26*u,.07-8.13*u*u,c.Cool,1.23);
                }
                Burst(d,19.42,-11.44,5.18,c.Done);Glint(d,31.41,-5.66,2.83,c.Cool);d.Pop();break;
            case 1:
                At(d,w-48,-5.76);
                P(d,"M-39 2.49 C-23.11 3.11 -18.77 -10.51 -1.18 -4.31 S19.41 5.23 36 -3.98",null,1.77,c.Cool);
                P(d,"M-25.04 4.56 C-11.49 .17 -6.99 -8.73 6.99 -6.74 S20.72 5.9 36.41 3.39",null,1.54,c.Route);
                Glint(d,-5.14,-5.25,4.76,c.Done);
                O(d,21.11,-6.58,2.12,c.Night,1.25,c.Done);
                O(d,26.12,-10.89,1.25,c.Cool);d.Pop();break;
            case 2:
                L(d,73,-1.73,w-92,-1.73,B("AE3B31"),1.34);
                At(d,w-49,-7.07);
                for(int s=-1;s<=1;s+=2){
                    Flip(d,s);
                    P(d,"M6.97 -1.62 L29.81 -5.03 24.14 -.53 9.63 1.26Z",c.Route);
                    P(d,"M7.59 3.12 L19.11 1.96 14.82 5.17 H6.19Z",c.Cool);
                    d.Pop();
                }
                Burst(d,0,0,6.83,c.Done);d.Pop();break;
            case 3:
                At(d,w-48,-8.41);
                P(d,"M-35.12 4.42 L-23.71 -1.32 -9.76 3.26 3.26 -5.17 17.31 .83 30.12 -4.61",null,1.36,c.Route);
                O(d,-35.12,4.42,1.96,c.Cool);O(d,-23.71,-1.32,2.07,c.Done);
                O(d,-9.76,3.26,2.39,c.Cool);O(d,17.31,.83,2.08,c.Done);
                Glint(d,3.26,-5.17,4.72,B("FFD447"));Glint(d,30.12,-4.61,3.24,c.Cool);d.Pop();break;
        }
        d.Pop();
    }
    protected override void Route(DrawingContext d,Theme c,double y,double h)
    {
        var line=c.Route;
        At(d,0,y);
        switch(c.ID){
            case 0:
                for(int j=-1;j<=1;j+=2)Box(d,j*2.32-.79,0,1.58,h,0,line);
                for(int j=-1;j<=1;j++)L(d,-3.91,27+j*8.2,3.91,27+j*8.2,c.Cool,1.86);
                break;
            case 1:
                O(d,1.89,19.77,1.76,c.Done);
                O(d,-1.51,27.49,2.72,c.Night,1.49,c.Cool);
                O(d,1.76,34.69,1.73,line);break;
            case 2:
                Box(d,-1.41,0,2.82,19.17,0,line);
                Box(d,-1.41,34.83,2.82,h-34.83,0,line);
                for(int j=0;j<2;j++){
                    At(d,0,23.72+6.6*j);
                    P(d,"M-3.61 -1.87 L0 1.74 3.61 -1.87",null,2.35,j==0?c.Cool:c.Done);
                    d.Pop();
                }
                break;
            case 3:
                P(d,"M0 0 V15.04 L-1.89 20.28 1.89 27.41 -1.94 33.76 0 39.61 V54",null,1.55,line);
                O(d,-1.89,20.28,1.98,c.Cool);O(d,1.89,27.41,2.64,c.Done);O(d,-1.94,33.76,1.98,c.Cool);break;
        }
        d.Pop();
    }
    const string Mask="M-10.33 -11.26 Q-10.12 -13.07 -8.85 -11.93 L-4.39 -7.49 Q0 -8.77 4.39 -7.49 L8.85 -11.93 Q10.12 -13.07 10.33 -11.26 L11.51 2.36 Q11.73 3.91 10.18 4.72 L1.33 11.17 Q0 12.23 -1.33 11.17 L-10.18 4.72 Q-11.73 3.91 -11.51 2.36Z";
    const string Hood="M-11.12 2.21 C-11.11 -15.72 11.11 -15.72 11.12 2.21 Q10.81 8.08 5.46 5.04 Q0 8.47 -5.46 5.04 Q-10.81 8.08 -11.12 2.21Z";
    static void HoodMark(DrawingContext d,Brush fill,Brush stroke,double t)
    {
        for(int s=-1;s<=1;s++){
            At(d,s*6.23,4.36);
            P(d,"M-.12 0 C-.82 3.32 1.67 4.89 -.1 6.86",null,2.25,stroke);d.Pop();
        }
        P(d,Hood,fill,t,stroke);
    }
    static void TargetMark(DrawingContext d,Brush fill,Brush stroke,Brush notch,double width)
    {
        O(d,0,0,10.44,fill,width,stroke);
        for(int j=0;j<4;j++){
            At(d,0,0,90*j);L(d,0,-13.39,0,-8.65,notch,2.19);d.Pop();
        }
    }
    protected override void Station(DrawingContext d,int i,int row,double p)
    {
        var c=All[i];var ink=c.Cool;var face=c.Night;
        double q=Pulse(p-row/3.0,.318);
        switch(i){
            case 0:
                O(d,0,0,10.84,face,2.45,ink);
                if(q>.01){
                    At(d,0,0,13.23*Sin(Tau*3*p),q);
                    Burst(d,0,-.07,7.16,c.Done);d.Pop();
                }
                break;
            case 1:
                HoodMark(d,face,ink,2.25);
                if(q>.01){
                    At(d,0,.21,0,q);
                    Oval(d,-4.37,-1.51,1.89,2.45,c.Done);
                    Oval(d,4.37,-1.51,1.89,2.45,c.Done);
                    P(d,"M-1.29 .21 Q0 1.86 1.29 .21",null,1.31,c.Done);
                    d.Pop();
                }
                break;
            case 2:
                P(d,Mask,face,2.18,ink);
                if(q>.01){
                    At(d,0,0,0,q);
                    P(d,"M-8.01 -2.67 L-3.07 -.88 -2.29 2.26 Q-6.81 2.16 -8.01 -2.67 M8.01 -2.67 L3.07 -.88 2.29 2.26 Q6.81 2.16 8.01 -2.67",c.Done);
                    P(d,"M-2.04 4.21 H2.04 L0 6.98Z",B("FFF8E1"));d.Pop();
                }
                break;
            case 3:
                TargetMark(d,face,ink,ink,2.34);
                if(q>.01)Glint(d,0,0,7.55*q,B("FFD447"));break;
        }
    }
    protected override void Finish(DrawingContext d,int i)
    {
        var c=All[i];var ink=c.Night;
        switch(i){
            case 0:
                O(d,0,0,13.39,Brushes.Transparent,1.95,c.Done);
                O(d,0,0,11.1,c.Done);break;
            case 1:
                At(d,0,-.33,0,1.18);HoodMark(d,c.Done,c.Done,1.42);d.Pop();break;
            case 2:
                At(d,0,.37,0,1.15);P(d,Mask,c.Done,1.23,c.Done);d.Pop();break;
            case 3:
                At(d,0,0,0,1.04);TargetMark(d,c.Done,c.Done,c.Done,2.73);d.Pop();break;
        }
        At(d,0,i==1?-2.46:i==2?.67:0,0,i==1?.87:i==2?.83:.91);
        P(d,"M-6.1 -.2 L-1.66 4.6 6.2 -4.9",null,3.65,ink);d.Pop();
    }

    static void Express(DrawingContext d,double p,bool twinkle)
    {
        var night=B("0B1937");var blue=B("264CA6");var window=B("63DAFF");
        var gold=B("FFD447");var edge=B("FFF6B9");var honey=B("FF9D21");var red=B("EF413E");
        Shine(d,23.42,-19.68,3.59+(twinkle?.78*Sin(Tau*3*p):0),gold);
        Shine(d,-24.58,-12.01,2.73+(twinkle?.91*Cos(Tau*2*p):0),edge);
        O(d,13.58,-22.68,1.29+.33*Sin(Tau*3*p),W);
        // Specks recede along the line of travel.
        At(d,0,-.27,6.3+2.1*Sin(Tau*p));
        for(int j=0;j<4;j++){
            double t=Frac(3*p+.25*j);
            double x=-26.19+t*44.81;
            d.PushOpacity(Smooth(t/.24)*Smooth((1-t)/.24));
            L(d,x,22.66,x+7,22.66,gold,1.65);
            L(d,x+4.1,25.17,x+8.1,25.17,honey,.92);d.Pop();
        }
        At(d,0,.44*Sin(Tau*5*p));
        // The plume breaks into stars above the chimney.
        for(int j=0;j<4;j++){
            double t=Frac(2*p+j*.25);
            At(d,-12.38+20.05*t*t,-15.31-10.13*Sin(t*PI*.62),-27+115*t);
            d.PushOpacity(Smooth(t/.13)*Smooth((1-t)/.36));
            if(j%2==0)Burst(d,0,0,3.05+t*.66,gold);
            else Glint(d,0,0,2.43+.58*t,edge);
            d.Pop();d.Pop();
        }
        // Cab and boiler. The short red roof stays separate from the plume.
        Box(d,5.37,-13.76,17.65,23.71,2.17,blue,2.06,gold);
        Box(d,8.01,-10.58,11.65,10.86,2.53,window,1.87,night);
        P(d,"M8.96 -3.21 L15.22 -9.65 H18.31 L10.37 -1.74 H8.96Z",W);
        P(d,"M3.23 -16.78 H22.64 Q25.14 -16.74 25.72 -12.86 H2.26Z",red,2.01,edge);
        P(d,"M-2.61 -5.33 V-9.6 Q-.01 -12.7 3.04 -9.6 V-5.33Z",honey,1.68,gold);
        P(d,"M-15.81 -5.67 L-17.68 -13.87 H-6.9 L-9.03 -5.67Z",night,1.98,gold);
        L(d,-18.32,-14.24,-6.37,-14.24,edge,2.42);
        Box(d,-11.64,-5.62,20.18,16.12,2.9,blue,2.25,gold);
        L(d,-9.41,-2.17,6.47,-2.17,window,1.55);
        L(d,2.88,-5.34,2.88,7.03,gold,1.96);
        Box(d,8.62,4.19,13.58,5.02,1.52,red);
        L(d,13.65,3.55,18.28,3.55,gold,1.53);
        // Brass tyres and the coupled drive rod.
        Box(d,-20.36,8.58,45.3,4.17,1.37,red,1.68,edge);
        double a=Tau*3*p;
        for(int j=0;j<3;j++){
            double x=-8.07+12.58*j;
            At(d,x,15.11,-a*180/PI);
            O(d,0,0,5.58,night,2.08,gold);
            L(d,-3.58,0,3.58,0,blue,1.97);L(d,0,-3.58,0,3.58,blue,1.97);
            O(d,0,0,1.85,honey);d.Pop();
        }
        double ax=2.59*Cos(a),ay=15.11-2.59*Sin(a);
        L(d,-8.07+ax,ay,17.09+ax,ay,edge,1.86);
        for(int j=0;j<3;j++)O(d,-8.07+12.58*j+ax,ay,1.37,W);
        P(d,"M-21.41 10.83 L-15.02 11.44 -16.91 18.61 H-26.04Z",red,2.11,gold);
        L(d,-20.11,14.33,-21.82,18.07,edge,1.6);
        // The headlamp carries the emblem used at each station.
        O(d,-12.13,2.36,10.59,night,2.43,gold);
        O(d,-12.13,2.36,8.02,blue,1.17,honey);
        At(d,-12.13,2.36,0,1+.082*Sin(3*Tau*p));
        Burst(d,0,0,6.38,gold);Glint(d,-.22,-.09,3.42,edge);d.Pop();
        d.Pop();d.Pop();
    }

    static void Fox(DrawingContext d,double p,bool twinkle)
    {
        var fur=B("FF7436");var sun=B("FFAF4A");var red=B("FF452E");
        var dark=B("D62A31");var milk=B("FFF8E1");var ink=B("11243A");
        var lens=B("18BBEA");var aqua=B("98FCFF");
        double a=Tau*p;
        Shine(d,-26.62,-18.43,2.63+(twinkle?.59*Sin(a*3):0),aqua);
        Shine(d,24.13,-21.57,3.11+(twinkle?.72*Cos(a*2):0),sun);
        Glint(d,-23.92,14.56,2.64+(twinkle?.71*Cos(a*3):0),milk);
        At(d,-1.46,.79*Sin(2*a),3.72*Sin(a));
        // The scarf flutters behind the pressure collar.
        At(d,10.51,16.61,8.07*Cos(3*a));
        P(d,"M-2.32 -1.73 C5.23 -1.12 10.41 -8.28 18.87 -7.96 L15.74 -3.42 19.29 -.23 Q15.64 -1.48 10.53 1.81 Q2.79 6.73 -2.32 4.39Z",red,1.85,milk);
        P(d,"M3.62 .77 Q9.78 -3.66 14.39 -4.48",null,1.58,sun);d.Pop();
        Box(d,-11.81,14.27,23.62,10.81,4.42,ink,2.01,milk);
        Box(d,-14.39,13.26,28.78,7.33,3.49,red,1.88,milk);
        L(d,-10.43,16.36,-6.89,16.36,sun,1.98);
        L(d,8.13,16.46,10.39,16.46,sun,1.98);
        O(d,0,21.26,4.58,ink,1.64,milk);
        Burst(d,0,21.11,3.52,sun);
        At(d,0,-.83+.61*Sin(2*a+.71),-6.82*Sin(a+.37));
        // Separate pivots give the two ears different flicks.
        for(int s=-1;s<=1;s+=2){
            Flip(d,s);
            double perk=Pulse(p-(s<0?.76:.24),.12);
            At(d,11.44,-9.12,11.5*perk+2.42*Sin(a*3+.6*s));
            P(d,"M-9.37 -.42 Q-4.22 -9.21 3.32 -15.09 Q5.02 -16.24 5.89 -14.07 Q9.38 -4.33 6.18 4.71Z",fur,2.22,milk);
            P(d,"M-4.04 -2.63 Q-.28 -8.17 3.14 -10.48 Q5.34 -6.13 4.39 .82Z",dark);
            P(d,"M-1.11 -1.45 L2.77 -6.76 3.42 .59Z",B("FFA491"));
            d.Pop();d.Pop();
        }
        // Tracking aerial and earpieces.
        L(d,21.62,2.13,24.81,-10.66,milk,2.14);
        O(d,24.85,-10.72,2.76,red,1.22,milk);
        if(Cos(a*4)>.06)O(d,24.85,-10.72,1.44,aqua);
        Box(d,-23.83,-5.79,47.66,16.06,6.78,ink,2.08,milk);
        for(int s=-1;s<=1;s+=2)L(d,21.16*s,-1.04,21.16*s,5.33,lens,2.37);
        const string head="M-18.19 1.32 Q-17.12 -11.96 -5.34 -12.84 H5.34 Q17.12 -11.96 18.19 1.32 L19.9 5.91 17.12 5.37 19.17 9.65 Q12.31 15.62 0 16.37 Q-12.31 15.62 -19.17 9.65 L-17.12 5.37 -19.9 5.91Z";
        P(d,head,fur);
        d.PushClip(Shape(head));
        P(d,"M-12.35 -7.66 L0 10.03 12.35 -7.66 Q0 -21.33 -12.35 -7.66",sun);
        P(d,"M-22.61 3.92 Q-13.56 2.24 -5.37 9.43 Q0 5.55 5.37 9.43 Q13.56 2.24 22.61 3.92 V19.81 H-22.61Z",milk);
        d.Pop();P(d,head,null,2.22,milk);
        for(int s=-1;s<=1;s+=2){
            Flip(d,s);
            double blink=Pulse(p-.355,.045)+Pulse(p-.89,.042);
            if(blink<.72){
                Oval(d,8.27,2.12,2.12,2.94*(1-blink),ink);
                O(d,8.9,1.12+blink,.86*(1-blink),W);
            }else P(d,"M5.86 2.74 Q8.12 .22 10.66 2.74",null,1.74,ink);
            Oval(d,12.74,7.12,2.56,1.16,B("FF987E"));d.Pop();
        }
        P(d,"M-2.79 7.94 Q0 6.63 2.79 7.94 Q1.61 11.11 0 11.31 Q-1.61 11.11 -2.79 7.94Z",ink);
        P(d,"M-4.21 10.94 Q-2.74 13.54 0 10.77 Q2.74 13.54 4.21 10.94",null,1.32,ink);
        // A single polished pilot visor, clipped so its reflection stays inside.
        const string visor="M-13.86 -9.19 Q-14.49 -13.97 -9.28 -14.24 H9.28 Q14.49 -13.97 13.86 -9.19 L13.32 -6.97 Q12.41 -2.79 8.24 -3.27 L2.03 -4.98 Q0 -5.54 -2.03 -4.98 L-8.24 -3.27 Q-12.41 -2.79 -13.32 -6.97Z";
        P(d,visor,B("18438B"),4.09,milk);
        d.PushClip(Shape(visor));
        P(d,"M-16.94 -5.67 Q-1.38 -14.61 16.53 -9.59 V-17.06 H-16.94Z",lens);
        At(d,3.48*Sin(2*a),0);
        P(d,"M-13.02 -2.73 L-5.13 -14.71 H-.33 L-8.21 -2.73Z M1.4 -2.63 L9.32 -14.82 H11.86 L3.94 -2.63Z",aqua);d.Pop();
        d.Pop();P(d,visor,null,1.92,ink);
        d.Pop();d.Pop();
    }

    static void Jelly(DrawingContext d,double p,bool twinkle)
    {
        var pearl=B("E6CCFF");var lilac=B("B886FF");var mid=B("8050EF");
        var violet=B("46208C");var pink=B("FFA6ED");var ink=B("201635");var aqua=B("6AF9FF");
        double swim=2*Tau*p;
        Shine(d,-23.43,-13.45,3.39+(twinkle?1.12*Cos(swim):0),pink);
        Shine(d,21.02,-18.66,4.11+(twinkle?.89*Sin(3*Tau*p):0),aqua);
        O(d,-16.95,-21.33,1.17+.46*Cos(3*Tau*p),W);
        for(int j=0;j<2;j++){
            double a=Frac(p*2+.47*j);
            d.PushOpacity(Smooth(a/.19)*Smooth((1-a)/.26));
            O(d,(j==0?-1:1)*(24.08+1.66*Sin(Tau*a)),18.13-24.69*a,1.04+a,Brushes.Transparent,1.14,lilac);
            d.Pop();
        }
        At(d,1.29*Sin(Tau*p),-.64+1.83*Sin(swim),4.19*Cos(Tau*p));
        double pump=Cos(swim-.38);
        // The bell contracts first. A delayed wave moves down each tentacle.
        for(int j=-2;j<=2;j++){
            int a=Abs(j);
            var ribbon=new StreamGeometry();
            Point Filament(int k){
                double v=k/30d;
                double w=6.43*v-swim+j*1.2;
                double x=j*7.29+(a==2?j*1.8:j*.6)*v+(.36+v*2.79)*Sin(w);
                double y=1.5+(21.86-3.93*a)*v+1.39*Sin(w*.61-.39*swim)*v;
                return new(x,y);
            }
            using(var path=ribbon.Open()){
                path.BeginFigure(Filament(0),false,false);
                for(int k=1;k<=30;k++)path.LineTo(Filament(k),true,true);
            }
            ribbon.Freeze();
            d.DrawGeometry(null,Pen(a==2?lilac:violet,a==2?1.95:5.77),ribbon);
            if(a!=2)d.DrawGeometry(null,Pen(a==1?pink:aqua,a==1?3.42:3.68),ribbon);
            var end=Filament(30);
            if(a==2)Glint(d,end.X,end.Y,3.21+.42*Sin(swim+j),j<0?aqua:pink);
            else O(d,end.X,end.Y,1.63,a==1?pearl:W);
        }
        // Translucent skirt with five scallops.
        d.PushTransform(new ScaleTransform(1+.05*pump,1-.042*pump));
        const string bell="M-19.72 .18 C-19.75 -14.12 -11.15 -22.64 0 -22.64 C11.15 -22.64 19.75 -14.12 19.72 .18 C19.38 6.15 15.93 7.27 11.81 3.51 Q8.03 10.16 3.97 4.59 Q0 10.74 -3.97 4.59 Q-8.03 10.16 -11.81 3.51 C-15.93 7.27 -19.38 6.15 -19.72 .18Z";
        P(d,bell,mid);
        d.PushClip(Shape(bell));
        P(d,"M-20.42 -6.57 Q-5.53 -18.84 3.17 -14.41 Q13.55 -9.43 22.34 -14.47 V-26.32 H-22.64Z",lilac);
        P(d,"M-20.47 -1.76 C-10.66 2.4 -1.14 -2.17 6.32 .34 Q15.46 2.89 20.78 -4.33 V9.31 H-21.92Z",violet);
        P(d,"M-19.58 1.22 Q-14.33 7.11 -11.42 .81 Q-6.94 5.46 -3.59 1.85 Q0 6.14 3.59 1.85 Q6.94 5.46 11.42 .81 Q16.05 5.68 20.65 .22 V12 H-21.55Z",pink);
        At(d,1.66*Sin(Tau*p),0);
        P(d,"M-4.61 -15.75 L-.09 -18.11 4.77 -14.53 10.23 -14.86",null,1.04,pearl);
        Glint(d,-4.61,-15.75,2.67,aqua);O(d,-.09,-18.11,1.18,W);
        O(d,4.77,-14.53,1.07,W);Glint(d,10.23,-14.86,2.48+(twinkle?.46*Cos(swim):0),pink);d.Pop();
        d.Pop();P(d,bell,null,2.36,pearl);
        P(d,"M-16.14 -5.65 Q-15.04 -12.46 -10.18 -15.71",null,2.33,W);
        double blink=Pulse(p-.29,.041)+Pulse(p-.768,.044);
        for(int s=-1;s<=1;s+=2){
            double x=s*7.1;
            if(blink<.76){
                Oval(d,x,-6.21,2.42,3.62*(1-.91*blink),ink);
                O(d,x+.57,-7.37+1.22*blink,1.02*(1-blink),W);
            }else P(d,s<0?"M-9.28 -5.36 Q-7.1 -7.81 -4.92 -5.36":"M4.92 -5.36 Q7.1 -7.81 9.28 -5.36",null,1.63,ink);
            Oval(d,s*11.92,-3.22,2.77,1.39,pink);
        }
        P(d,"M-2.31 -4.12 Q0 -.95 2.31 -4.12",null,1.65,ink);
        d.Pop();d.Pop();
    }

    static void Observatory(DrawingContext d,double p,bool twinkle)
    {
        var night=B("0B1937");var metal=B("11505A");var jade=B("099D99");
        var mint=B("36F7D0");var rim=B("C1FFF2");var ice=B("EFFFFF");
        var blue=B("2571DA");var glow=B("98FCFF");var gold=B("FFD447");
        // Stars pass over the dome while the instrument tracks the sky.
        Shine(d,-17.02,-18.92,4.09+(twinkle?.97*Sin(Tau*2*p):0),gold);
        O(d,-25.76,-8.25,1.35+.43*Cos(Tau*3*p),rim);
        Glint(d,25.74,9.14,3.52+(twinkle?.87*Sin(Tau*2*p):0),glow);
        for(int j=0;j<2;j++){
            double t=Frac(p*2+j*.5);
            double x=2.17-12.23*t,y=-26.57+5.51*t;
            d.PushOpacity(Smooth(t/.23)*Smooth((1-t)/.23));
            L(d,x,y,x+4.93,y-2.13,j==0?glow:rim,1.47);O(d,x,y,1.48,W);d.Pop();
        }
        At(d,-1.58,1.43+.53*Cos(Tau*2*p));
        // Plinth and rotating turret.
        Box(d,-18.91,7.44,37.82,14.66,2.69,metal,2.08,rim);
        Box(d,-21.87,19.77,43.74,4.01,1.65,jade,1.91,mint);
        for(int j=-2;j<=2;j++){
            double light=Pulse(p-j*.2,.29);
            Box(d,j*7.24-1.99,12.07,3.98,4.78,1.18,glow);
            d.PushOpacity(light);
            Box(d,j*7.24-2.11,12.02,4.22,4.88,1.18,gold);d.Pop();
        }
        const string dome="M-19.31 5.64 C-19.21 -8.36 -10.57 -15.66 0 -15.66 C10.57 -15.66 19.21 -8.36 19.31 5.64Z";
        P(d,dome,mint);
        d.PushClip(Shape(dome));
        P(d,"M-22.61 -12.62 C-22.71 3.83 -6.69 .86 -2.22 -8.45 Q-.12 -13.8 1.43 -19.69 H-23.44Z",rim);
        P(d,"M-20.26 1.22 Q-12.23 3.91 -3.06 -1.18 L19.21 -14.57 24.23 8.17 H-20.03Z",jade);
        P(d,"M-10.13 6.41 A21.48 21.48 0 0 1 1.41 -16.41",null,1.67,metal);
        P(d,"M-1.08 7.16 Q-2.32 -10.34 6.21 -17.67 L20.67 -10.08 20.67 7.16Z",night,2.21,rim);
        d.Pop();P(d,dome,null,2.36,rim);
        P(d,"M-15.03 -2.56 Q-13.68 -7.29 -8.24 -10.29",null,2.39,W);
        // Barrel pivots around its bearing. The lens rim is seen at an angle.
        At(d,2.99,.34,-45.83-11.57*Sin(Tau*p));
        Box(d,-4.88,-5.46,26.61,10.92,2.03,ice,2.22,night);
        Box(d,1.17,.62,17.6,3.65,.94,B("B2CEF9"));
        Box(d,7.11,-5.71,4.64,11.42,1.09,jade,1.7,metal);
        L(d,9.16,-3.84,9.16,-1.09,mint,1.32);
        P(d,"M17.76 -7.22 H23.16 V7.22 H17.76 Q13.34 .22 17.76 -7.22Z",jade,1.91,rim);
        Oval(d,23.71,0,4.57,7.29,night,2.12,rim);
        Oval(d,24.27,.14,2.62,5.38,blue);
        Oval(d,25.07,-1.64,1.25,2.19,glow);
        Glint(d,25.64,-4.51,2.7+(twinkle?1.32*Sin(3*Tau*p):0),W);
        d.Pop();
        O(d,2.76,.21,5.24,metal,1.84,rim);
        O(d,2.76,.21,2.28,gold);
        Box(d,-22.18,4.04,44.36,5.72,2.12,night,2.17,rim);
        L(d,-17.64,6.94,16.83,6.94,jade,1.62);
        L(d,-3.81+8.43*Sin(Tau*p),6.94,3.81+8.43*Sin(Tau*p),6.94,mint,1.71);
        d.Pop();
    }
}
