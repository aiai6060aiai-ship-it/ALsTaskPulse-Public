// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal sealed class FriendsArt:JourneyArt
{
    internal FriendsArt(int index):base(All[index]){}
    private static readonly Theme[] All=[
        new(0,"橘猫电车","#192335","#655764","#EBD4C6","#FF741F","#FFAA59","#B64202","#D94C00","#20283D","#FFCE35","#FFDFB2","#FF831F"),
        new(1,"企鹅雪橇","#081D40","#46648A","#B6D6EF","#1888F4","#64BCFF","#005ABC","#0261C8","#0B2C56","#70F5FF","#B4DFFF","#148DFA"),
        new(2,"熊猫竹筏","#092D2A","#496962","#B4DBCF","#00A477","#44D0A7","#00704E","#007954","#0D3835","#DBF45D","#C4F4DF","#0CB386"),
        new(3,"小熊飞伞","#321B37","#76526B","#ECD0DB","#F03573","#FF8CB8","#BE1454","#CF1353","#462039","#FFE065","#FFD0DE","#FF4789")
    ];

    protected override void Vehicle(DrawingContext d,int i,double p,bool twinkle)
    {
        switch(i){
            case 0: NekoTram(d,p);break;
            case 1: Penguin(d,p);break;
            case 2: Panda(d,p);break;
            case 3: Parachute(d,p);break;
        }
    }

    static void Paw(DrawingContext d,Brush fill)
    {
        P(d,"M-5.1 3.01 C-4.64 1.21 -2.59 -.91 0 -.91 C2.59 -.91 4.64 1.21 5.1 3.01 Q5.62 6.61 1.47 5.32 Q0 4.76 -1.47 5.32 Q-5.62 6.61 -5.1 3.01Z",fill);
        foreach(int s in new[]{-1,1}){
            At(d,s*2.33,-3.99,s*9.8);Oval(d,0,0,1.68,2.21,fill);d.Pop();
            At(d,s*5.99,-1.61,s*23.1);Oval(d,0,0,1.42,1.9,fill);d.Pop();
        }
    }
    static void Snow(DrawingContext d,Brush fill,bool forks=true)
    {
        for(int j=0;j<6;j++){
            At(d,0,0,j*60);
            L(d,0,0,0,-7.58,fill,2.12);
            if(forks)P(d,"M-2.28 -6.34 L0 -4.39 L2.28 -6.34",null,1.58,fill);d.Pop();
        }
    }
    internal override void Header(DrawingContext d,double x,double y,double w)
    {
        At(d,x,y+61);
        var line=Paint.Route;
        switch(Paint.ID){
            case 0:
                Box(d,0,-.42,w,3.38,0,line);
                Box(d,0,4.29,w,1.09,0,B("FFAE45"));
                for(int i=-1;i<=1;i++){
                    At(d,w-44+i*14.72,i==0?-10.57:-6.89,i==0?50:21,i==0?.97:.72);
                    Paw(d,i<0?B("FFB02E"):line);d.Pop();
                }
                break;
            case 1:
                Box(d,0,1.41,w,2.63,0,line);
                Box(d,71,-2.91,w-71,1.27,0,B("67CCFF"));
                At(d,w-43,-5.04);O(d,0,0,11.04,W);
                At(d,0,0,12,1.18);Snow(d,line);d.Pop();
                Glint(d,-16.79,-4.46,3.91,line);Glint(d,16.66,-2.19,3.33,line);
                d.Pop();break;
            case 2:
                Box(d,0,.31,w,3.92,0,line);
                for(int j=76;j<w-69;j+=31){
                    Box(d,j,.26,1.79,4.09,0,W);
                    Box(d,j+1.39,-.87,2.41,6.28,.72,line);
                }
                At(d,w-62,1.61);
                P(d,"M0 0 Q16.77 -9.34 33.22 -11.26",null,2.07,line);
                At(d,12.46,-5.26,-106,.92);Sprig(d,line);d.Pop();
                At(d,19.36,-7.79,7.41,1.01);Sprig(d,line);d.Pop();
                At(d,31.71,-11.06,11,.87);Sprig(d,B("74BA31"));d.Pop();d.Pop();break;
            case 3:
                Box(d,0,1.48,w,2.69,0,line);
                for(int j=73;j<w;j+=10){
                    if(Abs(w-43-j)>24)L(d,j,-2.31,j+3.15,-2.31,B("FF90B7"),1.89);
                }
                At(d,w-43,-6.38,-10,.95);
                P(d,HeartMark,line,2.89,W);
                P(d,"M-6.54 -3.16 Q-5.95 -5.57 -3.87 -5.48",null,1.62,W);d.Pop();
                for(int s=-1;s<=1;s+=2){
                    At(d,w-43+16*s,-6.69,19*s,.446);
                    P(d,HeartMark,B("FF8EB4"));d.Pop();
                }
                break;
        }
        d.Pop();
    }
    protected override void Route(DrawingContext d,Theme c,double y,double h)
    {
        var line=c.Route;
        switch(c.ID){
            case 0:
                for(int side=-1;side<=1;side+=2)Box(d,side*2.11-.83,y,1.66,h,0,line);
                for(int j=0;j<4;j++)L(d,-3.86,y+15.53+7.72*j,3.86,y+15.53+7.72*j,line,1.78);
                break;
            case 1:
                O(d,0,y+17.98,1.87,line);
                O(d,0,y+36.02,1.87,line);
                Glint(d,0,y+27,4.53,line);break;
            case 2:
                Box(d,-2.42,y,4.84,h,0,line);
                foreach(double j in new[]{17.05,33.65}){
                    Box(d,-2.61,y+j,5.22,1.87,0,W);
                    Box(d,-3.74,y+j+1.15,7.48,2.53,.77,line);
                }
                break;
            case 3:
                for(int j=0;j<4;j++)O(d,0,y+16.72+6.97*j,1.94,line);
                break;
        }
    }
    const string Cat="M-11.29 -1.41 L-10.37 -10.36 Q-10.17 -12.42 -8.39 -11.14 L-4.08 -7.58 Q0 -8.66 4.08 -7.58 L8.39 -11.14 Q10.17 -12.42 10.37 -10.36 L11.29 -1.41 C13.41 14.03 -13.41 14.03 -11.29 -1.41Z";
    const string Crystal="M-1.36 -11.5 Q0 -12.29 1.36 -11.5 L9.12 -7.04 Q10.29 -6.31 10.29 -4.83 V4.83 Q10.29 6.31 9.12 7.04 L1.36 11.5 Q0 12.29 -1.36 11.5 L-9.12 7.04 Q-10.29 6.31 -10.29 4.83 V-4.83 Q-10.29 -6.31 -9.12 -7.04Z";
    static void PandaMark(DrawingContext d,Brush fill,Brush edge,double t)
    {
        foreach(int s in new[]{-1,1})O(d,8.79*s,-7.17,4.17,edge);
        Oval(d,0,.98,10.74,9.78,fill,t,edge);
    }
    protected override void Station(DrawingContext d,int i,int row,double p)
    {
        var c=All[i];var ink=c.Border;
        double q=Pulse(p-row/3.0,.318);
        switch(i){
            case 0:
                P(d,Cat,W,2.57,ink);
                if(q>.008){At(d,0,1.44,3.68*Sin(Tau*3*p),.978*q);Paw(d,c.Route);d.Pop();}
                break;
            case 1:
                P(d,Crystal,W,2.51,ink);
                if(q>.008){At(d,0,0,120*p,.895*q);Snow(d,c.Route);d.Pop();}
                break;
            case 2:
                PandaMark(d,W,ink,2.52);
                if(q>.008){
                    At(d,-2.27*q,4.29*q,-34+6.35*Sin(Tau*p*3),.786*q);
                    Sprig(d,c.Route);d.Pop();
                }
                break;
            case 3:
                At(d,0,-.41,0,1.23);
                P(d,HeartMark,W,2.09,ink);
                if(q>.008){
                    At(d,0,.01,0,.715*q);P(d,HeartMark,c.Route);d.Pop();
                }
                d.Pop();break;
        }
    }
    protected override void Finish(DrawingContext d,int i)
    {
        var c=All[i];var ink=c.Bottom;
        switch(i){
            case 0:At(d,0,.27,0,1.23);P(d,Cat,c.Done,.77,c.Done);d.Pop();break;
            case 1:
                At(d,0,0,0,1.24);P(d,Crystal,c.Done,.94,c.Done);d.Pop();
                for(int j=0;j<6;j++){
                    At(d,0,0,60*j);L(d,0,-15.21,0,-12.29,ink,1.29);d.Pop();
                }
                break;
            case 2:
                At(d,0,0,0,1.17);PandaMark(d,c.Done,c.Done,1.18);d.Pop();break;
            case 3:
                At(d,0,-1.14,0,1.46);P(d,HeartMark,c.Done,.87,c.Done);d.Pop();break;
        }
        At(d,0,i==0?1.61:i==2?1.14:i==3?.28:0,0,i==3?.85:1);
        P(d,"M-6.1 -.2 L-1.66 4.6 6.2 -4.9",null,3.57,ink);d.Pop();
    }

    static void NekoTram(DrawingContext d,double p)
    {
        Brush orange=B("FF8D21"),apricot=B("FFB02E"),ivory=B("FFF6D6"),edge=B("141E35"),cheek=B("FF755D");
        double sway=Sin(2*Tau*p),lift=.52*Cos(4*Tau*p)+.19*Cos(2*Tau*p);
        // Rails and wheel carriage sit below a sprung cab.
        for(int j=0;j<2;j++){
            double depth=Frac(p*5+j*.5);
            d.PushOpacity(Smooth(depth/.12)*Smooth((1-depth)/.235));
            L(d,-13-depth*3.9,20.21+depth*6.04,13+depth*3.9,20.21+depth*6.04,edge,1.12+depth);
            d.Pop();
        }
        foreach(int s in new[]{-1,1}){
            L(d,8.77*s,17.12,19.53*s,26.97,edge,2.86);
            Box(d,12.46*s-4.18,14.21,8.36,8.09,2.47,edge);
        }
        // The collector keeps contact with a horizontal wire as the body rocks.
        P(d,"M0 -27.19 L7.12 -22.11 0 -16.17 -7.12 -22.11Z",null,2.18,edge);
        L(d,-8.71,-27.48,8.71,-27.48,edge,2.73);
        At(d,.44*sway,lift,1.23*sway);
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            At(d,14.87,-12.62,3.68*Sin(4*Tau*p-.63*s));
            P(d,"M-7.44 -3.43 L3.46 -12.38 Q5.66 -13.97 6.17 -10.86 L6.67 6.61Z",orange,2.62,edge);
            P(d,"M-1.88 -2.98 L3.42 -8.09 L3.51 .18Z",B("FF6B79"));d.Pop();d.Pop();
        }
        const string cab="M-21.67 9.48 L-20.06 -5.83 Q-19.31 -17.41 -8.04 -17.41 H8.04 Q19.31 -17.41 20.06 -5.83 L21.67 9.48 Q22.12 18.19 14.39 18.19 H-14.39 Q-22.12 18.19 -21.67 9.48Z";
        P(d,cab,orange);d.PushClip(Shape(cab));
        P(d,"M-23 -19 H23 V-5 H-23Z",apricot);
        P(d,"M-14 15 Q-10.31 4.92 0 3.26 Q10.31 4.92 14 15Z",ivory);
        Box(d,-23,14.81,46,4.72,0,B("E8471B"));
        d.Pop();P(d,cab,null,2.61,edge);
        Box(d,-6.04,-18.62,12.08,4.61,1.97,ivory,1.89,edge);
        const string glass="M-15.98 -.97 L-15.51 -5.93 Q-15.22 -10.92 -9.98 -10.92 H9.98 Q15.22 -10.92 15.51 -5.93 L15.98 -.97 Q16.36 3.17 12.01 3.17 H-12.01 Q-16.36 3.17 -15.98 -.97Z";
        P(d,glass,Glass);
        d.PushClip(Shape(glass));
        At(d,1.13*Sin(2*Tau*p),0);
        P(d,"M-20 2 L-9.48 -11.5 H-5.83 L-18.64 5Z M7.95 4 L17.39 -6.98 V-.72 L12.78 4Z",B("4081AF"));
        d.Pop();d.Pop();P(d,glass,null,2.34,edge);
        L(d,0,-10.49,0,2.44,edge,2.01);
        double eyes=1-Pulse(p-.42,.049)-Pulse(p-.543,.037);
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            Oval(d,7.41,-3.36,1.95,.52+2.56*eyes,W);
            Oval(d,8.06,6.16,2.05,1.25,cheek);
            L(d,19.88,5.98,26.08,3.69,edge,1.95);
            L(d,20.24,9.44,26.67,10.03,edge,1.95);
            Lamp(d,15.02,10.61,3.25,p*3);d.Pop();
        }
        P(d,"M-1.93 5.93 H1.93 L0 8.08Z",edge,1.01,edge);
        P(d,"M-4.61 9.21 Q-2.72 12.4 0 8.37 Q2.72 12.4 4.61 9.21",null,1.88,edge);
        Box(d,-8.13,14.64,16.26,4.94,1.79,ivory,2.01,edge);
        d.Pop();
    }

    static void Sprig(DrawingContext d,Brush leaf)
    {
        P(d,"M0 0 Q-1.19 -8.66 8.51 -10.67 Q8.52 -2.42 0 0Z M1 1 Q6.49 -4.34 12.39 1.9 Q6.8 5.7 1 1Z",leaf);
    }
    static void Panda(DrawingContext d,double p)
    {
        var ink=B("0A2430");var jade=B("00BB85");var bamboo=B("A4DC43");var cane=B("FFD058");
        double tide=Cos(Tau*2*p),swing=Sin(Tau*2*p);
        At(d,-.26,-.41+.59*tide,-2.12*swing);
        // Three bamboo lengths are lashed together at the nose of the raft.
        P(d,"M-25.35 9.04 H18.14 L24.87 14.03 L22.32 19.78 H-20.87Z",bamboo,2.25,ink);
        for(int k=0;k<2;k++){
            double y=8.36+k*5.83;
            Box(d,-26.68+k*1.77,y,48.02,7.2,3.31,k==0?bamboo:jade,2.19,ink);
            foreach(int x in new[]{-16,1}){
                L(d,x+k*1.29,y+1.06,x+k*1.29,y+6.11,ink,1.98);
            }
            O(d,20.93+k*1.52,y+3.6,3.86,cane,1.99,ink);
            L(d,-11.13,y+2.56,-5.22,y+2.56,B("E7FF8B"),1.4);
        }
        At(d,-5.04,.19,3.21*Sin(2*Tau*p+.55));
        Oval(d,0,.15,12.52,10.32,ink);
        Oval(d,.15,3.35,7.83,6.24,W);
        foreach(int s in new[]{-1,1}){
            At(d,8.74*s,6.53,25*s);
            Oval(d,0,0,4.76,5.5,ink);Oval(d,.23,1.03,2.35,1.83,B("465F68"));d.Pop();
        }
        Box(d,-11.37,-1.84,23.68,5.19,2.19,jade,1.84,ink);
        // Little black ears and patches rotate with the face, independently of the raft.
        At(d,-.57,-11.16+.48*Sin(Tau*2*p),-4.69*Sin(2*Tau*p+.33));
        foreach(int s in new[]{-1,1}){
            O(d,11.43*s,-9.86,5.94,ink);
            O(d,11.43*s,-9.86,2.98,B("425566"));
        }
        P(d,"M-15.54 -1.28 C-14.56 -16.63 14.56 -16.63 15.54 -1.28 Q17.7 11.32 .13 11.42 Q-17.7 11.32 -15.54 -1.28Z",W,2.48,ink);
        double blink=1-Pulse(p-.39,.051);
        foreach(int s in new[]{-1,1}){
            At(d,.76+s*6.48,-.41,-31*s);
            Oval(d,0,.18,3.99,5.16,ink);
            Oval(d,-.81*s,-.57,1.23,.28+1.18*blink,W);d.Pop();
            Oval(d,.51+s*10.08,4.29,2.38,1.3,B("FF9699"));
        }
        P(d,"M-.86 2.13 Q.98 1.46 2.71 2.13 Q1.11 5.45 -.86 2.13Z",ink,.81,ink);
        P(d,"M-1.05 5.13 Q.94 7.52 2.96 5.13",null,1.36,ink);
        d.Pop();d.Pop();
        // The front paw and the bamboo pole share the same grip point.
        double gx=17.65+1.54*swing,gy=1.43+.98*tide;
        L(d,4.44,3.84,gx,gy,ink,6.41);
        At(d,gx,gy,5.24+9.22*Sin(Tau*2*p+.71));
        L(d,0,-22.33,0,18.19,ink,5.43);
        L(d,0,-22.33,0,18.19,cane,2.29);
        L(d,-1.99,-7.87,1.99,-7.87,ink,1.73);
        L(d,-1.99,11.69,1.99,11.69,ink,1.73);
        At(d,.53,-16.38,-7.47+.98*swing,.69);
        P(d,"M0 0 Q.33 -6.96 7.02 -7.14 Q7.62 -1.47 0 0Z",bamboo,1.96,ink);
        P(d,"M-.91 -.05 Q-11.42 -1.58 -10.39 -9.21 Q-3.43 -10.36 -.91 -.05Z",jade,2.01,ink);d.Pop();
        Box(d,-5.93,-3.22,9.57,6.79,3.21,ink);d.Pop();d.Pop();
        for(int i=0;i<3;i++){
            double y=i==1?26.43:24.48;
            double x=(i-1)*18+2.86*Sin(2*Tau*p+i);
            L(d,x-5.91,y,x+5.91,y,B("00B9AD"),2.27);
        }
    }

    const string HeartMark="M0 -4.87 C-7.22 -14.02 -19.9 -2.76 0 10.09 C19.9 -2.76 7.22 -14.02 0 -4.87Z";
    static void Parachute(DrawingContext d,double p)
    {
        var edge=B("281A33");var fur=B("D8853C");var gold=B("FFBA66");var muzzle=B("FFF1C3");
        var pink=B("FF4789");var crimson=B("DA205C");var cream=B("FFF6E4");
        double lean=Sin(Tau*2*p-.5),dx=2.74*Sin(Tau*2*p+.74),dy=8.79+.61*Cos(Tau*4*p);
        double angle=-9.43*Sin(Tau*2*p+.38),a=angle*PI/180;
        At(d,-.32*lean,-.91-.66*Cos(Tau*2*p),2.72*lean,.977);
        // All four cords follow the actual grip points on the swinging passenger.
        foreach(int s in new[]{-1,1}){
            double x=dx+s*12.24*Cos(a)-3.26*Sin(a),y=dy+3.26*Cos(a)+s*12.24*Sin(a);
            L(d,26.03*s,-6.86,x,y,edge,1.88);
            L(d,9.44*s,-6.9,x,y,edge,1.54);
        }
        const string cap="M-26.36 -5.49 C-23.27 -33.61 23.27 -33.61 26.36 -5.49 Q18.17 -11.23 9.36 -5.38 Q0 -11.06 -9.36 -5.38 Q-18.17 -11.23 -26.36 -5.49Z";
        P(d,cap,pink);
        d.PushClip(Shape(cap));
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            P(d,"M1.27 -26.57 Q10.57 -23.32 9.36 -5.38 H17.74 Q16.96 -21.64 1.27 -26.57Z",cream);
            P(d,"M9.36 -5.38 Q10.57 -23.32 1.27 -26.57",null,1.57,crimson);
            d.Pop();
        }
        P(d,"M-25.66 -10.67 Q-.14 -18.67 26.1 -10.67 V-3.91 H-26.27Z",B("24B1004F"));
        d.Pop();P(d,cap,null,2.54,edge);
        At(d,0,-16.87,0,.55+.04*Sin(Tau*p*3));P(d,HeartMark,W);d.Pop();
        At(d,dx,dy,angle);
        Box(d,-7.96,5.58,15.92,10.5,4.19,pink,2.14,edge);
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            L(d,5.59,9.79,12.24,3.26,edge,6.11);
            L(d,5.59,9.79,12.24,3.26,fur,2.46);
            O(d,12.24,3.26,3.25,gold,1.88,edge);
            At(d,6.91,13.98,17.81+8.41*Sin(Tau*3*p+1.7*s));
            Oval(d,0,0,3.93,4.34,fur,1.91,edge);
            Oval(d,0,.61,1.89,2.1,muzzle);d.Pop();
            O(d,8.83,-6.11,4.1,fur,2.06,edge);
            O(d,8.83,-6.11,1.97,muzzle);d.Pop();
        }
        O(d,0,11.31,1.73,Sun,1.03,edge);
        Oval(d,0,-.06,10.89,8.95,gold,2.22,edge);
        Oval(d,0,3.24,5.04,3.76,muzzle);
        double lid=1-Pulse(p-.726,.048);
        foreach(int s in new[]{-1,1}){
            Oval(d,s*4.93,-1.18,1.26,.36+1.42*lid,edge);
            Oval(d,s*7.17,1.49,1.53,.91,B("FF755E"));
        }
        Oval(d,0,1.86,1.86,1.29,edge);
        P(d,"M-2.04 3.43 Q0 5.83 2.04 3.43",null,1.21,edge);
        d.Pop();d.Pop();
    }

    static void Penguin(DrawingContext d,double p)
    {
        var red=B("FF3046");var blue=B("2289FF");var boot=B("FFAA24");
        var ink=B("09203D");var pale=B("A9EDFF");var jacket=B("193D68");
        for(int j=0;j<3;j++){
            double u=Frac(3*p+j*.35);
            double x=21.1-41.7*u;
            d.PushOpacity(Smooth(u/.13)*Smooth((1-u)/.19));
            L(d,x-4.49,24.48+j*1.1,x+2.16,24.48+j*1.1,j==1?blue:B("5ACDFF"),1.59);
            d.Pop();
            O(d,-21.14-6.6*u,17.56-7.82*Sin(u*3.14),2.16*Sin(PI*u),B("69D7FF"));
        }
        double hop=.41*Cos(4*Tau*p)-1.58*Pulse(2*p-.37,.193);
        At(d,0,-.21+hop,-3.67+1.97*Sin(4*Tau*p));
        // Bright wooden seat, two tipped runners and a blue edge.
        foreach(int s in new[]{-1,1})L(d,12.73*s,12.71,12.73*s-2.31,20.08,ink,3.26);
        const string rail="M-24.12 20.08 H16.17 Q26.6 20.08 27.81 9.92";
        P(d,rail,null,5.46,ink);P(d,rail,null,1.64,blue);
        Box(d,-22.52,9.09,44.36,6.58,2.91,red,2.36,ink);
        L(d,-18.93,11.84,14.82,11.84,B("FF9871"),1.42);
        // The feet face forward while the body yields to bumps in the snow.
        At(d,.78,1.3+.39*Sin(Tau*p*4),1.6*Sin(Tau*p*4-.28));
        At(d,10.69,5.23,-28);
        Oval(d,0,0,6.64,3.47,boot,2.2,ink);d.Pop();
        P(d,"M-13.82 -4.43 Q-20.03 .86 -15.36 8.48 Q-12.73 11.4 2.11 9.06 Q11.19 6.2 9.51 -4.9Z",jacket,2.24,ink);
        Oval(d,2.42,3.55,7.12,6.21,W);
        At(d,3.65,7.26,-15);
        Oval(d,0,0,6.24,3.29,boot,2.19,ink);d.Pop();
        At(d,-8.27,-3.14,-12+10*Sin(3*Tau*p));
        P(d,"M-11.11 -1.11 Q-.52 -10.14 2.07 -.37 Q1.66 6.72 -11.11 2.44Z",jacket,2.01,ink);d.Pop();
        At(d,-10.07,-6.07,4.2+10*Sin(3*Tau*p+.32));
        P(d,"M-.08 -3 C-8.19 -8.56 -12.49 -2.74 -17.14 -6.61 L-15.83 -2.47 L-18.62 1.78 C-11.13 4.02 -8.23 -1.59 -1.32 3.92Z",red,2.06,ink);
        L(d,-11.8,-4.11,-11.8,.16,W,1.87);d.Pop();
        // Rounded hood and white heart-shaped face.
        At(d,0,-10.47+.36*Sin(4*Tau*p),3.62*Sin(2*Tau*p));
        Oval(d,0,0,14.37,12.93,jacket,2.6,ink);
        P(d,"M-8.21 6.9 C-13 -1.4 -4.52 -11.25 2.14 -5.21 C10.33 -11.21 15.47 .76 10.54 7.14 Q1.5 12.31 -8.21 6.9Z",W);
        double lid=1-Pulse(p-.625,.061);
        foreach(int s in new[]{-1,1}){
            Oval(d,2.06+5.34*s,1.03,1.45,.42+1.7*lid,ink);
            Oval(d,1.6+7.32*s,4.21,1.73,.97,B("FF93A1"));
        }
        P(d,"M-.38 3.09 Q1.65 1.38 5.24 2.98 L2.49 5.38Z",boot,1.05,ink);
        // Padded earmuffs leave the silhouette clear above the scarf.
        const string band="M-14.3 -2.23 C-14.21 -20.29 12.96 -18.7 13.87 -2.82";
        P(d,band,null,4.75,ink);P(d,band,null,1.74,blue);
        Oval(d,13.6,-1.4,2.06,4.41,blue,1.65,ink);
        O(d,-12.91,-1.78,5.28,blue,2.05,ink);O(d,-12.91,-1.78,2.23,pale);d.Pop();
        const string wrap="M-10.91 -2.05 Q-.16 1.78 10.75 -2.05";
        P(d,wrap,null,6.97,ink);P(d,wrap,null,3.62,red);d.Pop();d.Pop();
    }
}
