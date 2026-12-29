// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal sealed class VoyageArt:JourneyArt
{
    internal VoyageArt(int index):base(All[index]){}
    private static readonly Theme[] All=[
        new(0,"雪山缆车","#0A213E","#506580","#C0D0E5","#F0243B","#FF8391","#CB1232","#DA112D","#102B51","#97EEFF","#CDDEFD","#FF3447"),
        new(1,"深海潜艇","#06263A","#486578","#BCD8E2","#009FC5","#50DDEA","#006F90","#007D9C","#06354B","#FFDA2C","#AEEAF9","#FFBE09"),
        new(2,"青柠赛车","#11272B","#506365","#C8D6CC","#68B900","#ABE537","#387511","#417C09","#122B2D","#C0F736","#CDEACD","#99DF1D"),
        new(3,"彩云气球","#241C46","#61597E","#CFC9E9","#8854E9","#C19BFF","#6A36CC","#743BD3","#302156","#FFE060","#E3D6FF","#A175FF")
    ];

    protected override void Vehicle(DrawingContext d,int i,double p,bool twinkle)
    {
        switch(i){
            case 0: Gondola(d,p);break;
            case 1: Submarine(d,p);break;
            case 2: Racer(d,p);break;
            case 3: Balloon(d,p,twinkle);break;
        }
    }

    internal override void Header(DrawingContext d,double x,double y,double w)
    {
        At(d,x,y+61);
        var line=Paint.Route;
        switch(Paint.ID)
        {
            case 0:
                Box(d,0,-2.8,w,3.65,0,line);
                Box(d,0,3.05,w,1.42,0,line);
                // A pair of summits joins the top cable, leaving the corner tools clear.
                At(d,w-41,-.5);
                P(d,"M-25 0 L-14 -11 -8 -5.5 2 -16.1 12 -5.1 16 -8.8 25 0Z",W,2.33,line);
                P(d,"M-7 -4.78 L-3 -8.75 .3 -6.95 3.6 -9.4 8.67 -5.56 14 .1 H-13Z",line);
                P(d,"M-21 0 L-15 -6.5 -11.2 -4 -8.1 -.1Z M12 0 L16 -4.34 20 -.01Z",line);
                d.Pop();break;
            case 1:
                for(int j=-12;j<w;j+=32){
                    At(d,j,0);
                    P(d,"M0 -.1 C5.3 -3.52 10.67 -3.52 16 -.1 C21.33 3.31 26.66 3.31 32 -.1",null,3.62,line);
                    d.Pop();
                }
                At(d,w-49,-4);
                O(d,-9,-2.54,3.11,B("B1F1FF"),1.52,line);
                O(d,1.22,-6.02,4.91,B("A6EFFF"),1.7,line);
                O(d,.03,-7.12,1.56,W);
                O(d,12.6,-3.28,2.02,line);
                d.Pop();break;
            case 2:
                // Two rows of squares form the chequered finish banner.
                for(int j=0;j<w;j+=10){
                    Box(d,j,-4.9,5,5,0,line);
                    Box(d,j+5,.1,5,5,0,line);
                }
                break;
            case 3:
                Box(d,0,.25,w,3.16,0,line);
                Box(d,0,-3.21,w,1.32,0,B("C69FFF"));
                At(d,w-49,.52);
                P(d,"M-25 1 Q-26 -5.74 -18 -5 Q-14 -13.18 -6 -8.35 C-3 -18 10 -18 12 -8 C17 -9 21 -7 21 -4 Q29 -4 29 1Z",W,2.25,line);
                Glint(d,-31,-8.38,3.94,B("AC73F4"));
                Glint(d,31,-6.7,2.83,line);
                d.Pop();break;
        }
        d.Pop();
    }
    protected override void Route(DrawingContext d,Theme c,double y,double h)
    {
        var line=c.Route;
        switch(c.ID)
        {
            case 0:
                foreach(int s in new[]{-1,1})Box(d,s*2.19-1.21,y,2.42,h,0,line);
                break;
            case 1:
                for(int k=0;k<3;k++){
                    double offset=1.28*Cos(PI*k);
                    O(d,offset,y+18+9*k,k==1?2.61:1.84,k==1?W:line,k==1?1.82:0,line);
                }
                break;
            case 2:
                Box(d,-3.12,y,6.24,h,0,line);
                for(int k=0;k<3;k++){
                    At(d,0,y+19+8*k);P(d,"M-3.15 -2.28 L0 -.18 3.15 -2.28 V.45 L0 2.54 -3.15 .45Z",W);d.Pop();
                }
                break;
            case 3:
                for(int k=0;k<5;k++)O(d,0,y+13+7*k,1.88,line);
                break;
        }
    }
    const string Diamond="M-2.4 -10.8 Q0 -13.18 2.4 -10.8 L10.8 -2.4 Q13.18 0 10.8 2.4 L2.4 10.8 Q0 13.18 -2.4 10.8 L-10.8 2.4 Q-13.18 0 -10.8 -2.4Z";
    const string Nut="M-5.7 -9.8 H5.7 L11.4 0 5.7 9.8 H-5.7 L-11.4 0Z";
    const string CloudShape="M-8.45 7 C-16.8 7 -16.34 -4.13 -8.9 -4.91 C-6.76 -12.5 5.45 -13.1 7.3 -4.15 C15.6 -5.49 17.17 7 9.12 7Z";
    protected override void Station(DrawingContext d,int i,int row,double p)
    {
        var c=All[i];var ink=c.Border;
        double q=Pulse(p-row/3.0,.32);
        switch(i){
            case 0:
                P(d,Diamond,W,2.96,ink);
                if(q>.012)Flake(d,0,0,5.36*q,c.Route);
                break;
            case 1:
                O(d,0,0,10.92,B("FFCF22"),2.35,ink);
                O(d,0,0,7.08,W,1.72,ink);
                for(int k=0;k<4;k++){
                    At(d,0,0,45+90*k);
                    O(d,0,-8.76,.85,ink);d.Pop();
                }
                if(q>.01){O(d,0,0,4.77*q,c.Route);O(d,-1.58*q,-1.55*q,1.18*q,W);}
                break;
            case 2:
                P(d,Nut,W,2.88,ink);
                if(q>.012){At(d,0,0,0,q*1.09);Bolt(d,B("5DAA00"));d.Pop();}
                break;
            case 3:
                At(d,0,1.5,0,.95);P(d,CloudShape,W,2.81,ink);d.Pop();
                if(q>.012)Burst(d,-.38,.22,5.38*q,c.Route);
                break;
        }
    }
    protected override void Finish(DrawingContext d,int i)
    {
        var c=All[i];Brush ink=c.Bottom;
        switch(i){
            case 0:
                At(d,0,0,0,1.26);P(d,Diamond,c.Done);d.Pop();
                break;
            case 1:
                O(d,0,0,14.4,c.Done);
                O(d,0,0,10.18,c.Done,1.59,ink);
                for(int j=0;j<4;j++){At(d,0,0,45+90*j);O(d,0,-12.41,1.02,ink);d.Pop();}
                break;
            case 2:
                At(d,0,0,0,1.37);P(d,Nut,c.Done);d.Pop();
                break;
            case 3:
                At(d,0,2.4,0,1.17);P(d,CloudShape,c.Done);d.Pop();
                break;
        }
        At(d,i==3?-.62:0,.04,0,i==0?.84:i==3?.82:i==1?.91:1);
        P(d,"M-6.1 -.2 L-1.66 4.6 6.2 -4.9",null,3.66,ink);d.Pop();
    }

    static void Balloon(DrawingContext d,double p,bool twinkle)
    {
        var edge=B("261B49");var violet=B("8155EB");var pink=B("FF538F");
        var gold=B("FFB325");var pale=B("FFDD62");
        double drift=Sin(Tau*p);
        At(d,drift*1.42,-.34+1.85*Sin(Tau*p+.38),-3.46*Cos(Tau*p),.944);
        // Suspended basket pivots independently of the balloon.
        At(d,0,10.5,6.8*Sin(Tau*p-.76));
        foreach(int s in new[]{-1,1})L(d,s*5.6,.62,s*4.5,9.6,edge,1.76);
        P(d,"M-6.4 8.2 H6.4 L5.4 14.6 Q5.28 16.18 3 16.18 H-3 Q-5.28 16.18 -5.4 14.6Z",gold,2.19,edge);
        Box(d,-7.3,7.04,14.6,4.1,1.3,pale,1.75,edge);
        d.Pop();
        const string balloon="M0 -26.82 C-14.3 -26.82 -21.58 -19.88 -21.58 -9.45 C-21.58 .6 -14.04 5.5 -7.26 11.86 H7.26 C14.04 5.5 21.58 .6 21.58 -9.45 C21.58 -19.88 14.3 -26.82 0 -26.82Z";
        P(d,balloon,violet);
        d.PushClip(Shape(balloon));
        P(d,"M.2 -27.2 C-15 -26.22 -18.62 -6.53 -6.17 12.74 H6.17 C18.62 -6.53 15 -26.22 .2 -27.2Z",B("FFBDD7"),1.67,edge);
        P(d,"M-.16 -27 C-8.12 -26.72 -9.9 -5.9 -3 13 H3 C9.9 -5.9 8.12 -26.72 -.16 -27Z",pink,1.81,edge);
        // Scalloped festoon with three yellow enamel studs.
        P(d,"M-23 -10 Q-17.62 -2.74 -13.26 -6.5 Q-7.34 1.1 0 -4.57 Q7.34 1.1 13.26 -6.5 Q17.62 -2.74 23 -10",null,3.33,edge);
        P(d,"M-23 -10 Q-17.62 -2.74 -13.26 -6.5 Q-7.34 1.1 0 -4.57 Q7.34 1.1 13.26 -6.5 Q17.62 -2.74 23 -10",null,1.71,pale);
        foreach(int s in new[]{-1,1})O(d,13.06*s,-6.24,2.27,pale,1.4,edge);
        Burst(d,0,-4.9,4.86,Sun,1.32);
        P(d,"M-17.56 -14.25 Q-16.74 -17.73 -13.43 -19.62",null,2.13,B("E5D9FF"));
        d.Pop();
        P(d,balloon,null,2.63,edge);
        Box(d,-7.39,9.52,14.78,3.28,1.33,edge);
        d.Pop();
        Glint(d,-22.9,7.14,2.9+(twinkle?1.7*Cos(2*Tau*p):0),B("9665EE"));
        Glint(d,20.15,13.2,3.2+(twinkle?1.75*Sin(2*Tau*p):0),gold);
    }

    // The grip follows the slope of the rope. The hanger pivots on its lower bolt.
    static void Gondola(DrawingContext d,double p)
    {
        Brush body=B("F52542"),shade=B("BA1034"),steel=B("9FDEF9");
        double x=2.2*Sin(Tau*p), y=-21.63-x*.154;
        L(d,-25.3,-17.73,25.3,-25.53,K,2.55);
        At(d,x,y,-8.75);
        Box(d,-8.4,-3,16.8,5.8,2.75,steel,2.04);
        for(int s=-1;s<=1;s+=2){
            O(d,s*5.1,-2,3.25,W,1.95);
            At(d,s*5.1,-2,p*720);L(d,-1.14,0,1.14,0,K,1.28);d.Pop();
        }
        d.Pop();
        At(d,x,y+1,3.85*Sin(2*Tau*p-.75));
        P(d,"M0 0 L-5.45 8.26 V10.9",null,3.18);
        O(d,0,0,2.8,Sun,1.85);
        At(d,0,2.55);
        Box(d,-9.7,6.79,19.4,4.14,1.95,K);
        // Body, rubber base and enamel fairing.
        Box(d,-15,36,30,5.34,2.66,K);
        const string cabin="M-21.65 28.3 L-20.1 16.5 Q-18.9 8.7 -11 8.7 H11 Q18.9 8.7 20.1 16.5 L21.65 28.3 Q22.7 39.1 12.7 39.1 H-12.7 Q-22.7 39.1 -21.65 28.3Z";
        P(d,cabin,body);
        d.PushClip(Shape(cabin));
        P(d,"M-22 28.5 Q-20 36.56 -12 36.56 H12 Q19 36.56 22 28.5 V40 H-22Z",shade);
        P(d,"M-21 14.6 Q-16 10.7 -10 10.7 H12 Q17 10.7 20 14.6 V8 H-21Z",B("FF94A1"));
        Box(d,-23,25.5,46,3,0,W);
        d.Pop();P(d,cabin,null,2.72);
        const string windows="M-16.84 22.3 L-15.9 16.7 Q-15.45 13.55 -11.62 13.55 H11.62 Q15.45 13.55 15.9 16.7 L16.84 22.3 Q17.22 25.85 14.25 25.85 H-14.25 Q-17.22 25.85 -16.84 22.3Z";
        P(d,windows,Glass);
        GlassShine(d,windows,-28,19.9,34,12.4,p);
        GlassShine(d,windows,-10.75,19.9,34,12.4,p);
        L(d,0,14,0,25,K,2.53);P(d,windows,null,2.34);
        for(int s=-1;s<=1;s+=2)L(d,s*9.42,32.6,s*14,32.6,W,1.98);
        Flake(d,0,32.82,3.63,W);
        d.Pop();d.Pop();
    }
    static void Flake(DrawingContext d,double x,double y,double scale,Brush ink)
    {
        At(d,x,y,0,scale/4);
        for(int j=0;j<3;j++){
            At(d,0,0,60*j);L(d,0,-3.65,0,3.65,ink,1.65);d.Pop();
        }
        d.Pop();
    }

    static void Racer(DrawingContext d,double p)
    {
        var lime=B("ACED23");var dark=B("138447");var rubber=B("1F3148");var shine=B("576C83");
        double curve=Sin(Tau*p)*1.85;
        At(d,0,1.3);
        // Rear wing behind the driver's helmet.
        At(d,curve*.59,.48*Cos(8*Tau*p),.75*curve);
        Box(d,-20.5,-12.8,41,6.25,2.2,lime,2.52);
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            Box(d,18.2,-14.23,4.6,9.2,1.2,dark,2.32);
            P(d,"M10 -9 L13 3 H17 L14.1 -9Z",K);
            d.Pop();
        }
        Box(d,-15.9,-2.84,31.8,15,4,W,2.34);
        // Helmet and visor. The head leans slightly before entering the turn.
        At(d,curve*.76,0,2.08*Sin(Tau*(p+.12)));
        const string helmet="M-11.5 -7.85 Q-11.5 -22.72 0 -22.72 Q11.5 -22.72 11.5 -7.85 Q11.5 .64 0 .64 Q-11.5 .64 -11.5 -7.85 Z";
        P(d,helmet,W);
        d.PushClip(Shape(helmet));Box(d,-2.82,-23.2,5.64,9,0,lime);d.Pop();
        P(d,helmet,null,2.62);
        const string visor="M-11.46 -12 Q0 -16.68 11.46 -12 V-8 Q11 -3.32 0 -4.88 Q-11 -3.32 -11.46 -8Z";
        P(d,visor,Glass);GlassShine(d,visor,-11.5,-9.74,23,10,p*2);P(d,visor,null,2.05);
        d.Pop();d.Pop();
        for(int s=-1;s<=1;s+=2){
            Flip(d,s);
            P(d,"M6 .5 L21 4 M8 11 L21 6",null,2.72);
            At(d,22,7,curve*s*2);
            Box(d,-5.46,-10.52,10.92,22.12,3.03,rubber,2.43);
            d.PushClip(new RectangleGeometry(new(-4.28,-9.26,8.56,19),2,2));
            for(int j=-3;j<3;j++){
                double y=(j+Frac(p*12))*7;
                L(d,-3.86,y,.14,y+1.75,shine,1.55);
                L(d,3.96,y,.14,y+1.75,shine,1.55);
            }
            d.Pop();d.Pop();
            d.Pop();
        }
        // Front wing and the long tapered single-seat nose.
        Box(d,-20.8,12.2,41.6,7.94,1.6,dark,2.55);
        Box(d,-19.52,13.36,39.04,3.26,.5,lime);
        foreach(int s in new[]{-1,1}){
            Flip(d,s);Box(d,17.8,10.65,5.14,10.95,1.56,lime,2.32);d.Pop();
        }
        const string nose="M-12 1.12 Q-12 -2.56 -7 -2.56 H7 Q12 -2.56 12 1.12 L7.3 18.41 Q6.72 21.5 3.55 21.5 H-3.55 Q-6.72 21.5 -7.3 18.41Z";
        P(d,nose,lime);
        d.PushClip(Shape(nose));
        P(d,"M-10 -3 L-4.63 23 H-8 L-12 -3Z M10 -3 L4.63 23 H8 L12 -3Z",W);
        d.Pop();P(d,nose,null,2.42);
        At(d,0,8.8,0,1.18);Bolt(d,K);d.Pop();
        d.Pop();
    }
    static void Bolt(DrawingContext d,Brush color)=>
        P(d,"M.1 -5.65 H4.28 L.5 -.92 H4.28 L-3.54 6.19 -1.12 1.03 H-4.41 Z",color);

    static void Submarine(DrawingContext d,double p)
    {
        var shell=B("FFD822");var orange=B("FF9622");var coral=B("FF5241");
        // Bubbles stay in the water frame as the sub rolls beneath them.
        for(int j=0;j<3;j++){
            double f=Frac(2*p+j/3.0);
            double scale=(2+1.55*f)*Smooth(f/.13)*Smooth((1-f)/.20);
            if(scale<.36)continue;
            double bx=-17.8-6.9*f+1.26*Sin(Tau*f),by=-4-21.8*f;
            O(d,bx,by,scale,B("B6F4FF"),Min(1.62,scale*.61),B("0083B1"));
            O(d,bx-.3*scale,by-.3*scale,scale*.34,W);
        }
        At(d,.85*Sin(Tau*p),2.5+1.68*Sin(2*Tau*p+.55),3.7*Sin(2*Tau*p-.75));
        // Rotating two-blade stern screw viewed from the side.
        Box(d,-25,1.3,10,5.7,2,B("446783"),2.24);
        At(d,-25.2,4.3);
        for(int s=-1;s<=1;s+=2){
            double stretch=Cos(Tau*p*6);
            double dy=s*stretch*4.7;
            At(d,s*.7*Sin(6*Tau*p),dy,0,1);
            d.DrawEllipse(coral,Pen(K,1.8),new(0,0),2.28,1.04+3.62*Abs(stretch));
            d.Pop();
        }
        O(d,0,0,2.4,shell,1.68);d.Pop();
        // Periscope telescopes while its base stays flush with the turret.
        double lens=-23.05+2.32*(1-Cos(2*Tau*p));
        P(d,"M-8 -7 V-13.6 Q-8 -16.3 -5.2 -16.3 H4.4 Q7 -16.3 7 -13.6 V-6Z",orange,2.25);
        At(d,-1.1,lens);
        P(d,"M-2.7 0 V-1.3 Q-2.7 -3.16 -.46 -3.16 H7.2 V2.1 H2.5 V9.88 H-2.7Z",B("25C9DA"),2.21);
        Box(d,6.2,-4.56,4.5,7.69,1.4,coral,1.88);d.Pop();
        Box(d,-8,-15.27,15.8,6.59,2.5,shell,2.18);
        const string hull="M-19 4.2 Q-19 -10.23 -5 -10.23 H11 C32 -10.23 32.6 19.17 11 19.17 H-5 Q-19 19.17 -19 4.2Z";
        P(d,hull,shell);
        d.PushClip(Shape(hull));
        P(d,"M-22 4 C-15 16 17 20 28 5 V22 H-22Z",orange);
        Box(d,-21,8.8,49,3.6,0,coral);
        L(d,-8,-6.87,5.7,-6.87,B("FFF7B1"),2.41);
        d.Pop();
        P(d,hull,null,2.7);
        for(int k=0;k<3;k++)L(d,-11.85+3.69*k,.2,-11.85+3.69*k,4.08,K,1.91);
        O(d,11.6,4.45,9.67,W,2.36);
        O(d,11.6,4.45,6.85,Glass,1.87);
        d.PushClip(new EllipseGeometry(new(11.6,4.45),6.15,6.15));
        At(d,11.1+.96*Sin(Tau*p),4.45);P(d,"M-10 7 L1 -7 H5 L-6 7Z M-3 7 L8 -7 H10 L-1 7Z",Aqua);d.Pop();
        d.Pop();
        d.Pop();
    }
}
