// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal sealed class HorizonArt:JourneyArt
{
    internal HorizonArt(int index):base(All[index]){}
    private static readonly Theme[] All=[
        new(0,"薄荷摩托","#0B2835","#486571","#B6D7D5","#00AA8D","#60E9CE","#007461","#007E6B","#0B3742","#70FFCF","#B8ECE5","#09CCAA"),
        new(1,"橙光救援","#122039","#546278","#CAD3DD","#FF711C","#FFAD49","#BC4000","#C94905","#142948","#FFDB40","#C8DDF4","#FF7929"),
        new(2,"珊瑚帆船","#14213D","#516084","#C7D4E5","#FF3D62","#FF9098","#C91D42","#D91B45","#11315A","#FFEA67","#C0E3FC","#FF4663"),
        new(3,"星环飞碟","#171A48","#535989","#C1CBEB","#5054F3","#8D99FF","#3C38CF","#4841DC","#201B53","#69F6FC","#D2D8FF","#6C69FD")
    ];

    protected override void Vehicle(DrawingContext d,int i,double p,bool twinkle)
    {
        switch(i){
            case 0: Scooter(d,p);break;
            case 1: Chopper(d,p);break;
            case 2: Sailboat(d,p);break;
            case 3: Saucer(d,p,twinkle);break;
        }
    }

    internal override void Header(DrawingContext d,double x,double y,double w)
    {
        At(d,x,y+61);
        var line=Paint.Route;
        switch(Paint.ID)
        {
            case 0:
                // Coastal road with a sprig of mint at the verge.
                Box(d,0,-2.7,w,6.8,0,line);
                for(int k=2;k<w;k+=17)Box(d,k,-.31,9.5,1.76,.84,W);
                At(d,w-44,-2);
                P(d,"M0 1 Q-10.3 .92 -13.86 -10.82 Q-1.88 -11.28 0 1Z M.21 .68 Q-.91 -13.43 15.32 -14.53 Q14.56 -1.38 .21 .68Z",B("7AF9CB"),1.86,line);
                P(d,"M-6 -4.81 L0 .45 7.81 -7.23",null,1.52,line);
                d.Pop();break;
            case 1:
                Box(d,0,1.32,w,2.82,0,line);
                for(double a=-6;a<w;a+=24){
                    if(a+19>w-64&&a<w-30)continue;
                    At(d,a,-3.94);
                    P(d,"M0 3 L3.32 0 H19 L15.68 3Z",line);d.Pop();
                }
                At(d,w-58,0);
                L(d,0,2,0,-14.33,line,2.06);
                P(d,"M0 -12.62 L21 -9.6 19.76 -4.38 0 -3.51Z",W,1.79,line);
                P(d,"M1 -12 H5.36 V-4.35 H1Z M9.1 -11 L13.63 -10.42 13.21 -4.85 8.91 -4.55Z M17.1 -9.91 L21 -9.6 19.76 -4.38 16.42 -4.38Z",line);
                d.Pop();break;
            case 2:
                Box(d,0,1.12,w,3.16,0,line);
                for(double a=76;a<w;a+=39){
                    if(Abs(a+8-w+42)<24)continue;
                    L(d,a,-2.32,a+16,-2.32,B("42B5F8"),2.17);
                    L(d,a+23,-2.32,a+26,-2.32,B("42B5F8"),2.17);
                }
                At(d,w-45,1.83);
                P(d,"M-10 0 A10 10 0 0 1 10 0Z",Sun,2.1,line);
                foreach(double a in new[]{-67.5,-34,0,34,67.5}){
                    At(d,0,0,a);L(d,0,-13.82,0,-17.07,line,1.85);d.Pop();
                }
                L(d,-23,-3.4,-14.62,-3.4,B("42B5F8"),2.1);
                L(d,14.62,-3.4,21.08,-3.4,B("42B5F8"),2.1);
                d.Pop();break;
            case 3:
                Box(d,0,.72,w,2.9,0,line);
                Box(d,0,-3.2,w,1.4,0,B("8C8AFF"));
                At(d,w-44,-3.44);
                foreach(int s in new[]{-1,1}){
                    Glint(d,17*s,-4.74,s==-1?3.1:4.1,line);
                    Glint(d,27*s,-.44,2.45,B("5593FF"));
                }
                O(d,0,0,7.91,W,2.15,line);
                P(d,"M-8 -1 Q-14.98 6.49 -1.8 2.43 Q15.86 -4.38 5.71 -5.11",null,2.17,line);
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
                for(double a=18;a<=36;a+=9)L(d,0,a-1.09,0,a+1.09,line,3.83);
                break;
            case 1:
                Box(d,-2.64,y,5.28,h,0,line);
                foreach(double v in new[]{17,27,37}){
                    At(d,0,v);P(d,"M-3 0 L3 -2.77 V-.31 L-3 2.46Z",W);d.Pop();
                }
                break;
            case 2:
                Box(d,-2.47,y,4.94,h,0,line);
                break;
            case 3:
                O(d,0,y+18.27,1.97,line);
                Glint(d,0,y+27,5.31,line);
                O(d,0,y+35.73,1.97,line);
                break;
        }
    }
    const string Stop="M0 13 C-3.63 8.83 -10.18 3.41 -10.18 -2.36 C-10.18 -15.68 10.18 -15.68 10.18 -2.36 C10.18 3.41 3.63 8.83 0 13Z";
    static void Wheel(DrawingContext d,Brush ink,Brush fill,double radius)
    {
        At(d,0,0,0,radius/10);
        for(int j=0;j<8;j++){
            At(d,0,0,45*j);
            L(d,0,-9,0,-12.8,ink,2.6);d.Pop();
        }
        O(d,0,0,9.52,fill,2.55,ink);
        d.Pop();
    }
    static void Orbit(DrawingContext d,Brush ink,Brush fill)
    {
        At(d,0,0,-22);
        d.DrawEllipse(null,Pen(ink,2.24),new(0,0),14.78,4.35);
        O(d,0,0,9.43,fill,2.49,ink);
        d.Pop();
    }
    protected override void Station(DrawingContext d,int i,int row,double p)
    {
        var c=All[i];var ink=c.Border;
        double q=Pulse(p-row/3.0,.32);
        switch(i){
            case 0:
                P(d,Stop,W,2.66,ink);
                if(q>.01)O(d,0,-1.65,5.38*q,c.Route);
                break;
            case 1:
                O(d,0,0,10.22,W,2.9,ink);
                if(q>.01){
                    At(d,0,0,180*p,q);
                    for(int j=0;j<4;j++){
                        At(d,0,0,j*90);
                        P(d,"M-1.04 -.32 L-1.64 -5.5 Q-1.7 -6.96 .18 -6.93 Q2.67 -6.34 1 -1 Z",c.Route);d.Pop();
                    }
                    O(d,0,0,1.84,Sun,1.02,ink);d.Pop();
                }
                break;
            case 2:
                Wheel(d,ink,W,10);
                if(q>.01){
                    At(d,0,0,12,q);P(d,"M0 -6.11 L4.18 4.55 0 2.53 -4.18 4.55Z",c.Route);
                    d.Pop();
                }
                break;
            case 3:
                Orbit(d,ink,W);
                if(q>.012)Burst(d,0,0,6.34*q,c.Route);
                break;
        }
    }
    protected override void Finish(DrawingContext d,int i)
    {
        var c=All[i];var ink=c.Bottom;
        switch(i){
            case 0:
                At(d,0,-.38,0,1.28);P(d,Stop,c.Done);d.Pop();break;
            case 1:
                O(d,0,0,14,c.Done);
                foreach(int j in new[]{0,90,180,270}){
                    At(d,0,0,j);Box(d,-1.11,-14.15,2.22,4.21,1.1,ink);d.Pop();}
                break;
            case 2:
                Wheel(d,c.Done,c.Done,11.31);break;
            case 3:
                At(d,0,0,0,1.1);Orbit(d,c.Done,c.Done);d.Pop();break;
        }
        At(d,0,i==0?-2.16:0,0,i==2||i==3?.89:1);
        P(d,"M-6.1 -.2 L-1.66 4.6 6.2 -4.9",null,3.66,ink);d.Pop();
    }

    static void Chopper(DrawingContext d,double p)
    {
        var orange=B("FF771B");var red=B("F14022");var shine=B("FFB62D");
        double wave=Sin(2*Tau*p);
        At(d,.84+.68*Sin(Tau*p),.08+wave*1.81,3.3*Cos(Tau*p-.53),.972);
        // Underframe and curved landing skids.
        P(d,"M1 11 L-2.55 19.7 M14.6 11.45 L17.8 19.7 M-9.45 19.7 H20 Q23.8 19.7 25.12 16.77",null,2.92);
        L(d,5,-18,5,-8.67,K,3.48);
        Box(d,-2,-14.1,13.78,6.7,3.28,red,2.19);
        L(d,.4,-10.96,5,-10.96,W,1.55);
        // Tail boom recedes into the fuselage.
        P(d,"M-6 5.99 L-23 1.5 -25.8 -11.45 -20.44 -11.45 -17.25 -4.09 -4.64 -3.16Z",orange,2.33);
        L(d,-15.1,-2.65,-16.68,1.9,W,1.77);
        L(d,-11.55,-2.08,-13.31,2.69,W,1.77);
        At(d,-22.94,-4.65,23-7*360*p);
        for(int j=0;j<3;j++){
            At(d,0,0,j*120);
            L(d,0,-1,.3,-6.2,K,3.38);d.Pop();
        }
        O(d,0,0,2.74,Sun,1.66);d.Pop();
        const string shell="M-10.86 2.38 Q-10.81 -10.87 1.34 -10.87 H10.45 C20.38 -10.87 26.91 -2.11 27.33 6.41 Q27.51 14.55 13.57 14.55 H1.64 Q-10.81 14.55 -10.86 2.38Z";
        P(d,shell,orange);
        d.PushClip(Shape(shell));
        P(d,"M-13 1 C-7 10.12 16 16.92 29 3.8 L28 17 H-14Z",red);
        Box(d,-13,5.05,43,3.23,0,W);
        P(d,"M-10 -3 Q-7.36 -8.5 3 -8.42 H17 V-12 H-10Z",shine);
        const string cockpit="M8.72 -10.87 H28 V2.03 H13.2 Q8.72 2.03 8.72 -3.04Z";
        P(d,cockpit,Glass);GlassShine(d,cockpit,8.7,-4.55,18,14,p*2);P(d,cockpit,null,2.45);
        d.Pop();P(d,shell,null,2.61);
        Box(d,-6.23,-6.84,11.2,9.25,2.4,Glass,2.07);
        P(d,"M-4.79 .23 L-.15 -5.67 H3.1 L-2.32 1.14 H-4.41Z",Aqua);
        Lamp(d,20.36,10.29,2.91,p*2);
        // Two opposed blade pairs in a foreshortened horizontal plane.
        double a=Tau*(4*p-.064);
        for(int j=1;j>=0;j--){
            double u=Cos(a+j*PI/2),v=Sin(a+j*PI/2);
            for(int s=-1;s<=1;s+=2){
                double x=22.35*u*s,y=4.19*v*s;
                L(d,5,-19.4,x+5,y-19.4,K,3.73);
                if(Abs(u)>.56)L(d,5+x*.79,-19.4+y*.79,5+x*.92,-19.4+y*.92,shine,1.89);
            }
        }
        O(d,5,-19.4,3.18,Sun,1.99);
        d.Pop();
    }

    // The boat heels about the keel. The pennant and the wave train have
    // separate periods, so the tip is never locked to the mast motion.
    static void Sailboat(DrawingContext d,double p)
    {
        Brush coral=B("FF4260"),deep=B("DF184C"),rope=B("0A2441"),deck=B("115591");
        double swell=Sin(Tau*p*2);
        At(d,1.15*Sin(Tau*p),.22+.99*swell,4.48*Sin(2*Tau*p-.52));
        L(d,1.39,-26.49,1.39,14,rope,2.34);
        At(d,1.4,-25.88,6.82*Sin(5*Tau*p));
        P(d,"M0 0 Q4 -2.26 8 -.17 L13.75 .24 10.23 3.84 13.4 7 Q9.62 8.13 5.49 6.62 Q3.01 5.29 0 6.85Z",Sun,1.96,rope);d.Pop();
        // Jib and its shadow, set a little behind the mainsail.
        P(d,"M5 -15.84 Q13.46 -10.06 21.38 6.64 Q13.99 4.27 5 6.16Z",B("FFD6D9"),2.16,rope);
        P(d,"M6.05 -9.38 Q11.08 -6.94 14.91 -2.93 L16.98 1 Q12.21 -1.83 6.05 -2.11Z",coral);
        // A broad ivory stripe wraps around the belly of a full sail.
        const string main="M-2.14 -22.25 Q-1.47 -6.62 -2.09 7.61 Q-12.29 4.96 -23.37 10.16 Q-20.96 -8.3 -2.14 -22.25Z";
        P(d,main,coral);
        d.PushClip(Shape(main));
        P(d,"M-25 -4.36 Q-12.92 -11.42 0 -12 V-5.38 Q-13.39 -4.47 -25 3.48Z",W);
        P(d,"M-25 9 Q-15 1.56 -1 1.74 L0 12 H-26Z",deep);
        d.Pop();P(d,main,null,2.55,rope);
        const string hull="M-24.2 12.96 Q.15 13.23 24.3 9.46 L17.98 20.41 Q16.6 23.17 12.84 23.17 H-12.02 Q-20 23.17 -24.2 12.96Z";
        P(d,hull,deck);
        d.PushClip(Shape(hull));
        P(d,"M-25 12.32 Q0 12.92 25 8.66 V13.06 Q3.2 17.1 -25 17.18Z",Sun);
        d.Pop();P(d,hull,null,2.45,rope);
        foreach(int j in new[]{-1,0,1})O(d,j*7.12,18.24-.51*j,1.16,W);
        d.Pop();
        At(d,-1.02*Sin(Tau*p*3),0);
        const string foam="M-24 24.7 Q-20 27.5 -16 24.7 Q-12 21.9 -8 24.7 Q-4 27.5 0 24.7 Q4 21.9 8 24.7 Q12 27.5 16 24.7 Q20 21.9 24 24.7";
        P(d,foam+" V27.87 H-24 Z",W);
        P(d,foam,null,5.2,W);P(d,foam,null,2.81,B("168DEE"));d.Pop();
    }

    static void Saucer(DrawingContext d,double p,bool twinkle)
    {
        var ink=B("111944");var violet=B("6757F2");var iris=B("3F41CB");var mint=B("62F2B9");
        double wave=Sin(Tau*p*2),steer=Sin(Tau*p);
        At(d,steer*1.53,-1.69+wave*1.87,5.18*Cos(Tau*p));
        // A cool blue canopy with a blinking passenger.
        const string dome="M-16.46 1.31 C-16.46 -13.82 -13.86 -23.53 0 -23.53 C13.86 -23.53 16.46 -13.82 16.46 1.31Z";
        P(d,dome,B("97DCFF"),2.83,ink);
        d.PushClip(Shape(dome));
        P(d,"M-18 2 V-15 Q-7 -7.56 16 -13 V3Z",B("58ACFC"));
        At(d,1.18*Sin(Tau*p-.46),-.05+wave*.54,3.2*steer);
        L(d,0,-11.25,1.2*steer,-16.35,ink,1.68);
        O(d,1.2*steer,-16.74,2.03,Sun,1.44,ink);
        P(d,"M-10.38 2.22 L-10.38 -4.21 Q-10.38 -13.03 0 -13.03 Q10.38 -13.03 10.38 -4.21 V2.22Z",mint,2.18,ink);
        double eye=1-Pulse(p-.57,.048);
        foreach(int s in new[]{-1,1}){
            double bx=s*4.68+steer*.62;
            d.DrawEllipse(ink,null,new(bx,-6.36),1.76,.59+2.14*eye);
            if(eye>.26)O(d,bx-.2,-6.37-eye,eye*.74,W);
        }
        P(d,"M-1.62 -3.88 Q0 -2.15 1.62 -3.88",null,1.26,ink);
        d.Pop();
        P(d,"M-12 -12 Q-10.64 -17.74 -5.22 -19.46",null,2.3,W);
        d.Pop();
        // Saucer rim and independently sequenced navigation lights.
        P(d,"M-19.8 8.55 Q-16.5 18 0 18 Q16.5 18 19.8 8.55Z",iris,2.33,ink);
        Box(d,-8.44,14.11,16.88,5.07,2.48,B("60F7FF"),2.1,ink);
        const string ring="M-25.88 6.11 Q-21.39 -.57 -13.88 -.57 H13.88 Q21.39 -.57 25.88 6.11 Q28.54 10.15 22.4 11.16 Q0 14.91 -22.4 11.16 Q-28.54 10.15 -25.88 6.11Z";
        P(d,ring,violet,2.62,ink);
        L(d,-15.67,1.85,14.67,1.85,B("B3ABFF"),1.38);
        foreach(int k in new[]{-1,0,1}){
            double charge=Pulse(Frac(p*2-k*.27),.38);
            O(d,k*14.42,k==0?6.77:6.08,3.1+charge*.4,k==0?Sun:B("56EDFF"),1.7,ink);
            if(charge>.02)O(d,k*14.42-.21,k==0?6.56:5.87,charge*1.93,W);
        }
        // Two exhaust strokes and a luminous centre, clear of the divider.
        for(int j=-1;j<=1;j++){
            L(d,j*5.22,22.32,j*6.39,24.66+(j==0?2.47:0)+1.43*Sin(Tau*4*p+j),j==0?iris:B("16CDE6"),2.4);
        }
        d.Pop();
        Glint(d,-22.18,-12.49,3.59+(twinkle?1.36*Cos(Tau*3*p):0),B("FFB000"));
        Glint(d,21.98,-17.35,2.93+(twinkle?1.5*Sin(Tau*3*p):0),B("7261FF"));
    }

    static void Scooter(DrawingContext d,double p)
    {
        var mint=B("34E3BA");var teal=B("00A387");var chrome=B("C0DEF1");var cream=B("FFF8D5");
        var wheel=B("203852");
        double curve=Sin(Tau*p),bob=.62*Cos(Tau*p*6);
        // Front tyre in road contact. The fork leans from the contact patch.
        At(d,0,26.8,2.2*curve);
        Box(d,-4.93,-16.8,9.86,17.14,3.65,wheel,2.3);
        d.PushClip(new RectangleGeometry(new(-3.67,-11.5,7.34,10.48),2.66,2.66));
        for(int k=-3;k<1;k++){
            double y=5.66*(k+Frac(p*10));
            Pave(d,y);
        }
        d.Pop();
        At(d,0,-26.8+bob);
        // Trim, pressed metal body and the long central horn cover.
        Box(d,-17.7,11.54,35.4,5.55,2.73,teal,2.26);
        const string body="M-15.45 9.9 Q-16.34 3.5 -12.34 -4 Q-10.48 -8.13 -3.8 -8.24 H3.8 Q10.48 -8.13 12.34 -4 Q16.34 3.5 15.45 9.9 Q15.4 14.8 10.86 14.8 H-10.86 Q-15.4 14.8 -15.45 9.9Z";
        P(d,body,mint,2.59);
        foreach(int s in new[]{-1,1}){
            Flip(d,s);P(d,"M8 -4 Q13 0 12.15 10",null,1.78,cream);
            Box(d,8.7,-.08,4.42,6.06,2.16,B("FF8A2B"),1.63);
            d.Pop();
        }
        Box(d,-4.95,-6.12,9.9,17.2,4.67,cream,1.64);
        for(int k=0;k<3;k++)L(d,-2.49,-.54+k*2.92,2.49,-.54+k*2.92,K,1.35);
        P(d,"M-8.8 17.4 Q-9.28 8.54 0 8.46 Q9.28 8.54 8.8 17.4 Q0 19.22 -8.8 17.4Z",teal,2.36);
        P(d,"M-6.5 15 Q-6.21 10.02 0 9.73 Q6.16 9.75 6.53 15Z",mint);
        L(d,-3.6,13.3,-1.22,12.6,W,1.47);
        // Mirror arms share the steering rotation with the headlight shell.
        At(d,-curve*.7,-13.23,-2.2*curve);
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            P(d,"M10 0 L14.8 -1.45 17.68 -8.76",null,2.46);
            O(d,18.7,-9.48,4.73,chrome,2.35);
            L(d,17.25,-9.36,18.96,-11.13,W,1.63);
            Box(d,11.94,-2.98,12.29,5.81,2.51,wheel,2);
            L(d,20.31,-1.15,20.31,1.1,chrome,1.64);
            d.Pop();
        }
        P(d,"M-14.8 -2.66 Q0 -9.58 14.8 -2.66 L14.8 2.69 Q0 7.08 -14.8 2.69Z",mint,2.37);
        O(d,0,-.7,9.96,chrome,2.34);
        O(d,0,-.7,6.94,B("FFCA29"),1.87);
        O(d,0,-.7,4.01+.93*Cos(Tau*p*3),B("FFF9B4"));
        L(d,-3.89,-1.04,-.64,-4.44,W,2.49);
        d.Pop();d.Pop();d.Pop();
    }
    static void Pave(DrawingContext d,double y)
    {
        L(d,-4,y,0,y+1.75,B("577991"),1.3);
        L(d,4,y,0,y+1.75,B("577991"),1.3);
    }
}
