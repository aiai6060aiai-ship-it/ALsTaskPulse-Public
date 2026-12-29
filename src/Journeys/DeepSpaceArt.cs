// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal sealed class DeepSpaceArt:JourneyArt
{
    internal DeepSpaceArt(int index):base(All[index]){}
    private static readonly Theme[] All=[
        new(0,"蓝焰星舰","#F0F6FF","#A4B5CB","#293442","#38BCFF","#3683CE","#67D9FF","#50CFFF","#0B1B30","#64EEFF","#AECAE4","#38C7FF","#070A10"),
        new(1,"鎏金黑洞","#FFF6F0","#C0AFA5","#3B302A","#FF9633","#D87728","#FFB651","#FFAA42","#24160D","#FFDB76","#E5C6A9","#FFAA36","#0D0A08"),
        new(2,"月牙星猫","#F7F3FF","#B9AECE","#342B43","#AE7CFF","#9565E1","#D1A5FF","#C999FF","#1C122D","#FFAFDC","#DDC4EC","#CD8AFF","#0C0910"),
        new(3,"极光地球","#EDFFF9","#A3C0BB","#223934","#36DEA7","#20A580","#62F9BF","#54EBAB","#09221E","#96FFD1","#AFE4D3","#40EEB6","#050D0D")
    ];

    protected override void Vehicle(DrawingContext d,int i,double p,bool twinkle)
    {
        switch(i){
            case 0: Shuttle(d,p,twinkle);break;
            case 1: BlackHole(d,p,twinkle);break;
            case 2: CatMoon(d,p,twinkle);break;
            case 3: Aurora(d,p,twinkle);break;
        }
    }

    static void Stars(DrawingContext d,Theme c)
    {
        // Keep the title and all three buttons clear, with a few points high
        // above the baseline and along the horizon of the header.
        (double x,double y)[] stars=[(76,-48),(89,-53),(118,-46),(137,-52),(178,-47),(192,-53),(211,-50),(247,-53),(261,-46),(274,-51),
            (75,-12),(90,-7),(123,-15),(143,-9),(155,-13),(167,-8),(187,-14)];
        for(int j=0;j<stars.Length;j++){
            var (x,y)=stars[j];
            d.PushOpacity(.4+.09*((j+c.ID)%4));
            O(d,x+.5,y+.5,j%5==2?1:.72,j%3==0?c.Cool:c.Border);d.Pop();
        }
        Glint(d,159,-50.21,2.52,c.Route);
        Glint(d,108,-12.72,1.85,c.Cool);
    }
    internal override void Header(DrawingContext d,double x,double y,double w)
    {
        At(d,x,y+61);
        var line=Paint.Route;
        Stars(d,Paint);
        switch(Paint.ID){
            case 0:
                Box(d,0,1.66,w,1.91,0,line);
                Box(d,72,-2.19,w-142,1.13,0,B("2878CD"));
                L(d,w-16,-1.64,w,-1.64,B("2878CD"),1.13);
                At(d,w-43,-5.64);
                for(int j=0;j<3;j++){
                    At(d,(j-1)*10,0);
                    P(d,"M-3.49 -4.97 L1 0 -3.49 4.97 H.57 L5.03 0 .57 -4.97Z",j==2?B("AAFBFF"):j==1?line:B("2578E7"));d.Pop();
                }
                d.Pop();break;
            case 1:
                Box(d,0,.38,w,2.19,0,line);
                At(d,w-46,-1.41);
                P(d,"M-29 .51 C-11.62 .31 -12.34 -12.12 -.03 -12.12 C11.77 -12.12 10.65 .31 29 .51",null,1.88,B("FF762B"));
                P(d,"M-18 .19 C-9.19 -1.62 -9.22 -9.14 -.36 -9.14 Q7.02 -9.14 10.75 -2.86",null,1.46,Paint.Done);
                Shine(d,13.76,-7.09,3.15,Paint.Done);
                O(d,-21.19,-7.31,1.43,line);d.Pop();break;
            case 2:
                Box(d,0,1.24,w,1.95,0,line);
                for(int j=73;j<w;j+=11)if(Abs(w-44-j)>26)O(d,j,-2.36,1.14,B("8357BF"));
                At(d,w-44,-6.57);
                P(d,"M-1.55 -9.52 C-16.83 -2.27 -3.11 16.19 8.56 1.19 Q-4.31 4.61 -1.55 -9.52Z",B("E7C9FF"));
                Glint(d,5.83,-4.81,3.23,B("FFE27B"));
                Shine(d,-16.23,-1.81,2.91,Paint.Done);
                Glint(d,17.58,.76,2.89,line);d.Pop();break;
            case 3:
                Box(d,0,1.48,w,1.86,0,line);
                At(d,w-47,.71);
                P(d,"M-39 0 Q-26.4 -11.67 -14.57 -7.01 Q-1.91 -2.53 9.34 -11.34 Q22.04 -16.48 35.74 0Z",B("123C36"));
                P(d,"M-39 0 Q-26.4 -11.67 -14.57 -7.01 Q-1.91 -2.53 9.34 -11.34 Q22.04 -16.48 35.74 0",null,1.67,line);
                P(d,"M-28.65 .44 Q-4.43 -7.62 5.08 -6.04 Q19.41 -4.21 27.44 .44",null,1.59,B("66DBFF"));
                Glint(d,-13.78,-13.48,3.77,Paint.Done);d.Pop();break;
        }
        d.Pop();
    }
    protected override void Route(DrawingContext d,Theme c,double y,double h)
    {
        var line=c.Route;
        switch(c.ID){
            case 0:
                for(int s=-1;s<=1;s+=2)Box(d,s*2.18-.82,y,1.64,h,0,line);
                break;
            case 1:
                Box(d,-1.44,y,2.88,h,0,line);
                O(d,0,y+27,3.66,c.Night,1.83,c.Route);O(d,0,y+27,1.46,c.Done);break;
            case 2:
                O(d,0,y+18.31,1.72,line);O(d,0,y+35.69,1.72,line);
                Glint(d,0,y+27,4.76,c.Done);break;
            case 3:
                Box(d,-1.66,y,3.32,h,0,line);
                for(int j=0;j<2;j++){
                    At(d,0,y+22.8+j*8.36);
                    P(d,"M-3.18 1.96 L0 -1.62 3.18 1.96",null,2.43,c.Night);
                    P(d,"M-3.18 -.61 L0 -3.92 3.18 -.61",null,1.92,line);d.Pop();
                }
                break;
        }
    }
    const string Shield="M-2.51 -11.16 Q0 -12.77 2.51 -11.16 L9.98 -6.01 V2.73 Q9.98 5.7 7.65 7.36 L1.68 11.48 Q0 12.91 -1.68 11.48 L-7.65 7.36 Q-9.98 5.7 -9.98 2.73 V-6.01Z";
    const string Kitty="M-11.08 -1.21 L-10.45 -10.86 Q-10.28 -12.63 -8.58 -11.26 L-4.03 -7.73 Q.11 -8.55 4.03 -7.73 L8.58 -11.26 Q10.28 -12.63 10.45 -10.86 L11.08 -1.21 C13.85 14.41 -13.85 14.41 -11.08 -1.21Z";
    static void HaloMark(DrawingContext d,Brush fill,Brush edge,double t)
    {
        At(d,0,0,-15);
        O(d,0,0,9.67,fill,t,edge);
        P(d,"M-9.04 -2.45 Q-14.87 -1.91 -14.92 -.18 C-14.92 3.63 14.92 3.63 14.92 -.18 Q14.87 -1.91 9.04 -2.45",null,1.89,edge);d.Pop();
    }
    protected override void Station(DrawingContext d,int i,int row,double p)
    {
        var c=All[i];var ink=c.Cool;var face=c.Night;
        double q=Pulse(p-row/3.0,.318);
        switch(i){
            case 0:
                P(d,Shield,face,2.41,ink);
                if(q>.01){
                    At(d,0,.83,0,.94*q);
                    P(d,"M0 -8.71 L6.04 5.26 L0 2.74 -6.04 5.26Z",c.Done);d.Pop();
                }
                break;
            case 1:
                HaloMark(d,face,ink,2.25);
                if(q>.01){
                    O(d,0,0,6.19*q,c.Done);
                    O(d,0,0,3.64*q,face);
                }
                break;
            case 2:
                P(d,Kitty,face,2.32,ink);
                if(q>.01){
                    At(d,0,.52,0,q);
                    P(d,"M-1.22 -5.82 C-11.82 -2.61 -3.22 12.36 6.03 1.66 Q-2.71 3.68 -1.22 -5.82Z",B("FFE27B"));
                    Glint(d,3.43,-2.33,2.53,c.Done);d.Pop();
                }
                break;
            case 3:
                O(d,0,0,10.93,face,2.43,ink);
                if(q>.01){
                    At(d,0,0,-19+9*Sin(Tau*p*3),q);
                    Oval(d,0,0,4.23,8.23,Brushes.Transparent,1.72,c.Done);
                    L(d,-7.86,0,7.86,0,c.Done,1.83);
                    d.Pop();
                }
                break;
        }
    }
    protected override void Finish(DrawingContext d,int i)
    {
        var c=All[i];var ink=c.Night;
        switch(i){
            case 0:At(d,0,0,0,1.17);P(d,Shield,c.Done,.93,c.Done);d.Pop();break;
            case 1:At(d,0,0,0,.993);HaloMark(d,c.Done,c.Done,3.83);d.Pop();break;
            case 2:At(d,0,.43,0,1.23);P(d,Kitty,c.Done,.79,c.Done);d.Pop();break;
            case 3:
                O(d,0,0,14.41,c.Done);
                for(int j=0;j<4;j++){
                    At(d,0,0,j*90-18);
                    L(d,0,-14.79,0,-11.76,ink,1.74);d.Pop();
                }
                break;
        }
        At(d,0,i==2?1.39:0,0,i==1?.89:1);
        P(d,"M-6.1 -.2 L-1.66 4.6 6.2 -4.9",null,3.65,ink);d.Pop();
    }

    static void Aurora(DrawingContext d,double p,bool twinkle)
    {
        var ocean=B("1568D6");var land=B("35E89E");
        var frost=B("98FFD9");var foam=B("D6FFF0");
        // The light sweeps across two folds. Luminous lower edges and a soft
        // falloff leave the rim of the planet visible at small sizes.
        for(int k=0;k<2;k++){
            Point Edge(int j,double elevation=0){
                double a=j/64.0, phase=Tau*(1.54*a+p)+2.3*k;
                double y=-11.4-5.45*Sin(a*PI)-.87*k+2.06*Sin(phase)+.74*Sin(phase*2+.6);
                double h=(7.74+.64*Cos(2*phase+1.36))*Pow(Max(0,Sin(a*PI)),.62);
                return new((a-.5)*(k==0?50.76:47.06)+(1.72+1.02*Sin(phase))*elevation,y-h*elevation);
            }
            for(int layer=0;layer<5;layer++){
                var ribbon=new StreamGeometry();
                using(var path=ribbon.Open()){
                    path.BeginFigure(Edge(0),true,true);
                    for(int j=1;j<=64;j++)path.LineTo(Edge(j),true,false);
                    for(int j=64;j>=0;j--)path.LineTo(Edge(j,1-layer*.19),true,false);
                }
                ribbon.Freeze();
                d.PushOpacity(.13+layer*.092);
                d.DrawGeometry(k==0?B("16BEDC"):B("27FFAA"),null,ribbon);
                d.Pop();
            }
            var rim=new StreamGeometry();
            using(var path=rim.Open()){
                path.BeginFigure(Edge(0),false,false);
                for(int j=1;j<=64;j++)path.LineTo(Edge(j),true,true);
            }
            rim.Freeze();
            d.DrawGeometry(null,Pen(k==0?B("11E1D8"):frost,k==0?1.13:1.47),rim);
        }
        Shine(d,24.69,-4.03,3.12+(twinkle?.74*Sin(Tau*3*p):0),frost);
        Shine(d,-23.45,15.38,3.28+(twinkle?.88*Cos(2*Tau*p):0),B("54CBFF"));
        O(d,21.91,17.09,1.14+.45*Sin(Tau*2*p),W);
        At(d,0,5.02+.61*Sin(Tau*2*p),-8.22+2.23*Sin(Tau*p));
        O(d,0,0,20.61,B("2A61FFAA"));
        const string globe="M-19.04 0 A19.04 19.04 0 1 1 19.04 0 A19.04 19.04 0 1 1 -19.04 0Z";
        P(d,globe,ocean);d.PushClip(Shape(globe));
        P(d,"M-19.37 -6.19 Q-3.22 -18.14 21.03 -6.27 V-20.44 H-19.64Z",B("28ABF7"));
        // The Atlantic, the Americas on the limb, Europe and Africa in front.
        At(d,-2.45+4.13*Sin(Tau*p+.53),.41);
        P(d,"M-29.9 -19.7 H-12.41 L-9.26 -14.38 -13.32 -13.79 -13.84 -10.36 -7.78 -11.21 -9.71 -7.46 -15.94 -4.65 -17.75 -.51 -14.03 2.43 -18.47 1.31 -23.36 -4.92 -28.41 -5.11Z",land);
        P(d,"M-15.73 1.47 L-10.51 .76 -7.85 2.89 -4.29 4.81 -6.43 9.19 -9.28 10.73 -10.88 16.71 -13.38 11.52 -13.08 7.19 -16.67 5.17Z",land);
        P(d,"M-6.71 -18.84 L-2.02 -19.69 .29 -16.36 -3.73 -13.31 -6.13 -15.37Z",frost);
        P(d,"M-1.24 -7.85 L2.96 -11.11 5.81 -10.92 4.87 -14.18 8.77 -16.34 11.36 -13.13 17.34 -14.97 21.87 -13.89 30.04 -17.87 31.01 -5.74 24.8 -5.22 20.61 -1.94 18.04 2.76 15.51 -2.33 10.11 -4.33 8.74 -2.79 5.6 -6.09 2.97 -5.2 1.92 -6.77 -1.44 -5.91Z",land);
        P(d,"M-.31 -3.72 L5.49 -3.33 8.81 -.21 12.08 1.39 11.12 4.54 8.92 6.61 7.61 11.66 4.85 13.89 2.69 9.02 2.72 4.74 -1.92 4.16 -3.07 1.26Z",land);
        Oval(d,11.64,9.53,1.03,2.29,land);
        d.Pop();
        P(d,"M-20.44 3.64 Q-1.82 23.01 19.41 -7.15 L20.18 21.12 H-20.12Z",B("55001D59"));
        P(d,"M-13.42 16.61 Q-9.82 14.61 -3.04 17.08 Q4.03 14.83 9.61 16.52 L7.11 20.17 H-9.72Z",frost);
        P(d,"M-15.01 -3.88 Q-13.48 -10.21 -6.47 -13.81",null,2.31,W);
        d.Pop();O(d,0,0,19.04,Brushes.Transparent,2.53,foam);d.Pop();
    }

    static void BlackHole(DrawingContext d,double p,bool twinkle)
    {
        var voidInk=B("020204");var dark=B("B53B12");var amber=B("FF881D");
        var light=B("FFE074");var hot=B("FFFAE3");var scarlet=B("FF5723");
        double phase=Tau*(p*2+.015);
        Shine(d,-19.83,-16.91,3.2+(twinkle?1.19*Cos(Tau*p*2):0),light);
        Shine(d,18.15,17.56,3.41+(twinkle?.63*Sin(Tau*p*3):0),B("FFB637"));
        O(d,9.41,-23.05,1.28+.48*Sin(Tau*p*2),hot);
        At(d,0,.69*Sin(Tau*2*p),-14.45+3.02*Sin(Tau*p));
        // Curved photon ring against a true black interior.
        O(d,0,.18,20.92,B("16FF601C"));
        O(d,0,.28,18.74,B("33FF821A"));
        P(d,"M-21.58 .91 C-16.42 .21 -18.71 -17.48 0 -17.48 C17.89 -17.48 15.04 -.61 23.74 .69",null,3.06,dark);
        O(d,0,.19,14.47,voidInk,4.32,scarlet);
        O(d,0,.19,13.76,voidInk,2.66,light);
        O(d,0,.19,11.52,voidInk,1.19,amber);
        At(d,0,.19,360*p);
        P(d,"M-14.22 -1.6 Q-12.38 -12.4 -1.67 -14.05",null,1.84,hot);
        P(d,"M10.57 10.75 Q4.99 15.85 -2.75 14.54",null,1.43,hot);
        d.Pop();
        P(d,"M-22.4 .49 C-13.12 -.1 -16.78 -15.59 0 -15.61 C15.1 -15.61 13.42 -.58 21.68 -.31",null,2.56,amber);
        P(d,"M-19.22 -.91 C-14.72 -3.91 -12.65 -14.33 -2.09 -14.33",null,2.41,hot);
        // The front half of the flow occludes the lower edge of the shadow.
        const string accretion="M-29.51 .79 Q-27.08 -2.08 -14.36 -1.82 Q3.65 -3.64 21.63 -.94 Q27.09 -.26 29.62 1.54 Q29.33 5.38 6.61 8.89 Q-8.2 11.21 -28.51 3.83Z";
        P(d,accretion,B("CB4417"),1.12,scarlet);
        P(d,"M-28.19 1.81 Q-6.36 -1.63 28.82 1.74 Q14.17 8.16 -1.97 7.14 Q-19.15 6.11 -28.19 1.81Z",amber);
        P(d,"M-27.19 1.93 Q9.54 3.61 26.38 1.13",null,2.48,light);
        P(d,"M-21.08 1.96 Q-6.02 4.01 10.72 2.75",null,1.41,hot);
        for(int j=0;j<3;j++){
            double q=phase+j*Tau/3;
            double v=Sin(q);
            if(v<=0)continue;
            double x=22.86*Cos(q),y=1.7+4.28*v;
            At(d,x,y,.51*x);
            d.PushOpacity(Smooth(v/.44));
            Oval(d,0,0,1.18+4.82*v,1,hot);
            d.Pop();d.Pop();
        }
        // Particles fall in along narrowing orbits. Fade at both ends of each path.
        for(int j=0;j<4;j++){
            double t=Frac(2*p+j*.25);
            double ang=j*PI*.5+t*1.85;
            double r=22.93-4.17*t;
            d.PushOpacity(Smooth(t/.17)*Smooth((1-t)/.25));
            At(d,0,0,ang*180/PI);
            L(d,-2.61,-r,1.85,-r,amber,1.68);d.Pop();d.Pop();
        }
        d.Pop();
    }

    static void CatMoon(DrawingContext d,double p,bool twinkle)
    {
        var dark=B("100B20");var fur=B("292039");var rim=B("DFBEFF");
        var moon=B("B383FF");var shade=B("7847EE");var pink=B("FFA9D9");var eye=B("FFDF64");
        double sway=Sin(Tau*2*p+.22);
        Shine(d,-23.16,-20.09,3.08+(twinkle?1.01*Sin(Tau*3*p):0),rim);
        Shine(d,22.86,20.84,3.04+(twinkle?.72*Cos(Tau*2*p):0),pink);
        At(d,21.9,-14.19+.91*Sin(Tau*3*p),-11.64+12.74*sway);
        Burst(d,0,0,5.77+.46*sway,eye);d.Pop();
        At(d,-.72,-.11+.99*Cos(Tau*2*p),-4.5+4.21*Sin(Tau*p));
        // The tail sits behind the cat, the crescent overlays its chest.
        At(d,8.31,7.49,-7.73+10.69*Sin(Tau*2*p-.36));
        const string tail="M.81 2.08 Q11.92 5.17 11.92 -4.37 Q11.92 -8.09 15.61 -8.72";
        P(d,tail,null,6.16,rim);P(d,tail,null,2.73,fur);d.Pop();
        Oval(d,3.59,8.12,10.24,8.3,fur,2.22,rim);
        At(d,2.35,-3.23+.5*Sin(Tau*3*p),3.67+4.7*Sin(Tau*2*p-.28));
        const string cat="M-12.42 -3.99 L-11.7 -14.14 Q-11.51 -16.66 -9.52 -15.14 L-3.42 -10.06 Q.21 -10.83 3.96 -10.06 L10.21 -14.92 Q12.41 -16.67 12.55 -14.11 L12.81 -4.51 C18.08 9.15 6.93 11.06 -.09 11.06 C-9.84 11.06 -17.15 6.72 -12.42 -3.99Z";
        P(d,cat,fur,2.34,rim);
        double blink=1-Pulse(p-.404,.06);
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            P(d,"M6.85 -8.74 L10.42 -11.82 L10.39 -6.8Z",pink);
            Oval(d,6.07,.25,1.8,.43+2.16*blink,eye);
            if(blink>.36)O(d,5.42,-.53,.51*blink,W);
            Oval(d,9.33,3.55,1.96,1.14,pink);
            d.Pop();
        }
        P(d,"M-1.35 2.3 H1.35 L0 3.98Z",pink,.53,pink);
        P(d,"M-2.75 4.68 Q-1.35 6.61 0 3.86 Q1.24 6.45 2.8 4.53",null,1.28,rim);
        d.Pop();
        const string arc="M-8.82 -24.94 C-32.78 -16.13 -29.12 16.14 -9.01 23.21 C5.47 28.68 22.64 20.39 25.41 4.58 C13.04 17.69 -7.87 11.13 -13.17 .83 C-17.06 -6.52 -16.08 -16.24 -8.82 -24.94Z";
        P(d,arc,moon);d.PushClip(Shape(arc));
        P(d,"M-25.95 -10.36 C-24.61 18.84 4.13 25.48 25.31 7.12 L16.24 27.87 L-18.04 26.4Z",shade);
        P(d,"M-19.61 -12.82 Q-23.42 -6.24 -20.64 .64",null,2.47,W);
        Glint(d,-13.11,11.61,3.11+(twinkle?.93*sway:0),W);
        Glint(d,-5.13,17.19,1.9+(twinkle?.31*sway:0),rim);
        d.Pop();P(d,arc,null,2.23,rim);
        foreach(int s in new[]{-1,1}){
            At(d,4.09+5.64*s,11.21+.98*s+.41*Sin(Tau*3*p+.4*s),s*6.07);
            Box(d,-3.25,-3.21,6.5,6.83,3.09,fur,1.75,rim);d.Pop();
        }
        d.Pop();
    }

    // Top view of a delta-wing shuttle. The hull banks, the two engines
    // breathe out of phase and stars leave the viewport behind it.
    static void Shuttle(DrawingContext d,double p,bool twinkle)
    {
        var cyan=B("50E6FF");var royal=B("176BFF");var edge=B("080F21");
        var ice=B("C5E5FF");var pale=B("F1FAFF");
        for(int j=0;j<4;j++){
            double u=Frac(p*3+j*.247);
            double x=(j%2==0?1:-1)*(j<2?26.9:20.9);
            double y=-21.51+40*u;
            d.PushOpacity(Smooth(u/.18)*Smooth((1-u)/.22));
            L(d,x,y,x,y+(j<2?5.03:2.23),j<2?B("2189FF"):cyan,j<2?1.45:1.16);d.Pop();
        }
        Shine(d,-16.65,-17.03,3.76+(twinkle?1.14*Sin(3*Tau*p):0),cyan);
        Shine(d,16.96,-10.88,2.87+(twinkle?1.08*Cos(2*Tau*p):0),W);
        At(d,1.04*Sin(Tau*2*p),-.37+.53*Cos(Tau*3*p),5.18*Sin(Tau*p+.35));
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            // Jet plumes taper from cobalt into a white-hot core.
            double power=.87+.109*Cos(5*Tau*p-.64*s)+.062*Sin(7*Tau*p+.31*s);
            At(d,8.85,11.39);
            d.PushTransform(new ScaleTransform(.96+.05*Sin(6*Tau*p),power));
            P(d,"M-3.83 0 Q-3.74 10.77 0 15.98 Q3.74 10.77 3.83 0Z",royal);
            P(d,"M-2.68 0 Q-2.3 8.45 0 12.33 Q2.3 8.45 2.68 0Z",cyan);
            P(d,"M-1.46 0 L0 8.12 L1.46 0Z",pale);d.Pop();d.Pop();
            Box(d,4.85,7.66,8.04,5.88,1.86,B("4572BB"),1.55,ice);
            // Swept wing with a blue tip inset and navigation light.
            const string wing="M4.78 -9.64 L22.48 8.73 Q23.71 10.12 23.5 15.01 L7.13 9.31 L3.56 10.79Z";
            P(d,wing,royal,2.36,pale);
            P(d,"M6.73 -6.21 L20.44 8.76 L12.11 6.63 L5.48 1.13Z",ice);
            L(d,19.56,9.82,22.21,11.08,cyan,1.87);
            L(d,12.09,1.2,15.08,4.23,edge,1.54);
            d.Pop();
        }
        const string main="M-5.41 12.49 Q-10.22 -12.59 -1.17 -25.33 Q0 -27.03 1.17 -25.33 Q10.22 -12.59 5.41 12.49 L0 15.84Z";
        P(d,main,pale);d.PushClip(Shape(main));
        P(d,"M0 -26 Q7.99 -7.01 1.96 14.43 L8.5 13.17 V-21Z",B("95C8FF"));
        Box(d,-8,-27,16,8.29,0,cyan);d.Pop();
        P(d,main,null,2.16,edge);
        P(d,"M-6.17 -11.56 Q-5.16 -20.31 -1.04 -25.27 Q0 -26.91 1.04 -25.27 Q5.16 -20.31 6.17 -11.56",null,1.93,pale);
        const string glass="M-4.02 -4.41 Q-3.94 -15.39 0 -16.11 Q3.94 -15.39 4.02 -4.41 L0 -2.03Z";
        P(d,glass,B("135EC9"));
        d.PushClip(Shape(glass));
        At(d,1.27*Sin(Tau*2*p),0);
        P(d,"M-5.42 -5.43 L3.59 -13.06 V-9.63 L-4 -3.01Z",cyan);d.Pop();d.Pop();
        P(d,glass,null,1.93,edge);
        P(d,"M0 1.88 L3.46 13.12 L0 17.21 L-3.46 13.12Z",royal,1.66,edge);
        L(d,0,7.78,0,14.06,cyan,1.59);d.Pop();
    }
}
