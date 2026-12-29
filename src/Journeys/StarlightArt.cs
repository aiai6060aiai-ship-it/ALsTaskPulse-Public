// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal sealed class StarlightArt:JourneyArt
{
    internal StarlightArt(int index):base(All[index]){}
    private static readonly Theme[] All=[
        new(0,"星际邮差","#F3F9FF","#A7BBD9","#28394D","#349FFF","#316ABE","#69CBFF","#60BBFF","#0C1B36","#62F3FF","#C2DCF5","#509FFF","#060A12"),
        new(1,"流光沙漏","#FFF3FE","#CDB6CE","#40263F","#FF61B2","#C9478E","#FF92D2","#FF89C3","#2A1129","#FFC1F1","#F7C6E6","#FF75B4","#0E0710"),
    ];

    protected override void Vehicle(DrawingContext d,int i,double p,bool twinkle)
    {
        switch(i){
            case 0: Postbot(d,p,twinkle);break;
            case 1: Hourglass(d,p,twinkle);break;
        }
    }

    static void Stars(DrawingContext d,Theme c)
    {
        (double x,double y)[] stars=[(77,-50),(92,-53),(121,-46),(142,-52),(169,-47),(181,-53),(205,-47),(228,-52),(258,-47),(273,-50),
            (78,-9),(91,-13),(122,-9),(145,-13),(160,-8),(181,-14),(197,-7)];
        for(int j=0;j<stars.Length;j++){
            var (x,y)=stars[j];
            d.PushOpacity(.39+.09*((j+c.ID)%4));
            O(d,x+.5,y+.5,j%5==2?1:.71,j%3==0?c.Cool:c.Border);d.Pop();
        }
        Glint(d,155,-49.82,2.57,c.Cool);
        Glint(d,104,-9.71,2.25,c.Done);
    }
    internal override void Header(DrawingContext d,double x,double y,double w)
    {
        At(d,x,y+61);
        var c=Paint;
        Stars(d,c);
        Box(d,0,1.39,w,1.94,0,c.Route);
        At(d,w-48,-6.84);
        switch(c.ID){
            case 0:
                for(int j=0;j<3;j++)L(d,-32.07+j*6.64,.81+2.32*j,-5.41+j*3.6,-3.13+3.1*j,c.Route,1.32);
                At(d,8.64,-.3,-12.84);
                Box(d,-8.92,-5.47,17.84,10.94,1.64,c.Cool,1.36,c.Done);
                P(d,"M-8.32 -4.33 L0 1.24 8.32 -4.33",null,1.43,c.Night);
                O(d,0,.97,1.66,B("FFCC42"));d.Pop();
                Glint(d,26.63,-3.26,3.07,c.Done);break;
            case 1:
                P(d,"M-35 -4.68 Q-22.21 -3.38 -15.49 .71 Q-.1 8.38 15.49 .71 Q22.21 -3.38 35 -4.68",null,1.41,c.Route);
                P(d,"M-33.51 3.73 Q-24.36 2.94 -13.77 -1.6 Q0 -7.09 13.77 -1.6 Q24.36 2.94 33.51 3.73",null,1.41,c.Cool);
                O(d,0,0,6.36,c.Night);
                Glint(d,0,0,6.33,B("FFE98B"));
                O(d,-23.98,-6.51,1.45,c.Done);O(d,23.98,-6.51,1.45,c.Done);break;
        }
        d.Pop();d.Pop();
    }
    protected override void Route(DrawingContext d,Theme c,double y,double h)
    {
        At(d,0,y);
        switch(c.ID){
            case 0:
                Box(d,-1.21,0,2.42,17.36,0,c.Route);Box(d,-1.21,36.64,2.42,h-36.64,0,c.Route);
                for(int k=0;k<2;k++){
                    At(d,0,23.2+7.32*k);
                    P(d,"M-3.29 -2.17 L0 1.21 3.29 -2.17",null,2.06,k==0?c.Route:c.Done);d.Pop();
                }
                break;
            case 1:
                O(d,0,18.32,1.48,c.Cool);O(d,0,35.68,1.48,c.Cool);
                Glint(d,0,27,4.96,B("FFE98B"));break;
        }
        d.Pop();
    }
    const string ClockGlass="M-9.41 -10.73 H9.41 C9.41 -5.39 5.03 -2.83 1.89 0 C5.03 2.83 9.41 5.39 9.41 10.73 H-9.41 C-9.41 5.39 -5.03 2.83 -1.89 0 C-5.03 -2.83 -9.41 -5.39 -9.41 -10.73Z";
    protected override void Station(DrawingContext d,int i,int row,double p)
    {
        var c=All[i];var ink=c.Cool;var face=c.Night;
        double q=Pulse(p-row/3.0,.318);
        switch(i){
            case 0:
                Box(d,-11.71,-8.66,23.42,17.32,3.11,face,2.3,ink);
                P(d,"M-10.89 -6.43 L-1.53 .67 Q0 1.88 1.53 .67 L10.89 -6.43",null,1.97,ink);
                if(q>.01)O(d,0,1.32,4.16*q,B("FFCC42"),1.01*q,face);break;
            case 1:
                P(d,ClockGlass,face,2.17,ink);
                L(d,-10.64,-10.85,10.64,-10.85,ink,2.49);
                L(d,-10.64,10.85,10.64,10.85,ink,2.49);
                if(q>.01){
                    At(d,0,0,0,q);
                    P(d,"M-5.09 -7.52 H5.09 L0 -2.48Z M-5.35 7.53 H5.35 L0 3.11Z",B("FFE98B"));
                    O(d,0,.48,1.29,c.Done);d.Pop();
                }
                break;
        }
    }
    protected override void Finish(DrawingContext d,int i)
    {
        var c=All[i];var ink=c.Night;
        switch(i){
            case 0:
                Box(d,-13.88,-11.09,27.76,22.18,4.06,c.Done);
                L(d,-13.39,-8.71,-7.81,-4.46,ink,1.86);
                L(d,13.39,-8.71,8.22,-4.81,ink,1.86);break;
            case 1:
                P(d,"M-11.88 -12.87 H11.88 Q11.66 -6.44 8.29 0 Q11.66 6.44 11.88 12.87 H-11.88 Q-11.66 6.44 -8.29 0 Q-11.66 -6.44 -11.88 -12.87Z",c.Done);
                for(int s=-1;s<=1;s+=2)L(d,-12.71,12.31*s,12.71,12.31*s,c.Done,2.73);
                break;
        }
        At(d,0,i==0?.82:0,0,i==1?.78:.89);
        P(d,"M-6.1 -.2 L-1.66 4.6 6.2 -4.9",null,3.65,ink);d.Pop();
    }

    static void Hourglass(DrawingContext d,double p,bool twinkle)
    {
        var rose=B("FF4E9F");var blush=B("FFB3E7");var pearl=B("FFF0FB");
        var purple=B("6E3DE0");var ink=B("2B175D");var gold=B("FFC242");var hot=B("FFE98B");
        double s=Frac(p+.247);
        double pour=Clamp(s/.746,0,1),turn=Smooth((s-.77)/.23);
        // Two open arcs frame the dial. Each glint slides along its own arc.
        At(d,0,0,-16.33+3.07*Sin(Tau*p));
        for(int j=0;j<2;j++){
            At(d,0,0,j*180);
            P(d,"M-26.37 7.29 A27.36 27.36 0 0 1 -19.34 -19.35",null,1.37,B("904598"));
            At(d,0,0,17.9+16.96*Sin(Tau*p+j*.49));
            Shine(d,-26.82,0,2.7+(twinkle?.54*Cos(2*Tau*p+j):0),j==0?blush:hot);
            d.Pop();d.Pop();
        }
        d.Pop();
        // Exchange full and empty chambers by a half turn after the last grains fall.
        At(d,0,.45*Sin(Tau*2*p),9.44+2.65*Sin(Tau*p)+180*turn);
        const string bulb="M-12.89 -18.96 H12.89 C13.11 -10.41 9.22 -6.09 2.76 -1.96 Q.41 0 2.76 1.96 C9.22 6.09 13.11 10.41 12.89 18.96 H-12.89 C-13.11 10.41 -9.22 6.09 -2.76 1.96 Q-.41 0 -2.76 -1.96 C-9.22 -6.09 -13.11 -10.41 -12.89 -18.96Z";
        P(d,bulb,ink);
        d.PushClip(Shape(bulb));
        for(int j=0;j<2;j++){
            At(d,0,0,180*j);
            P(d,"M-14.07 -19.52 Q-11.16 -10.24 -2.12 -5.03 L-.45 -1.21 -13.83 -8.89Z",purple);
            P(d,"M9.11 -18.93 Q10.26 -13.46 3.65 -6.1 L13.99 -10.97 V-19.16Z",purple);
            d.Pop();
        }
        // The upper surface sinks into the funnel. The lower pile rises to a peak.
        double top=-18.98*Sqrt(1-pour),lower=18.98*(1-pour);
        double stream=Smooth(pour/.068)*Smooth((1-pour)/.106);
        if(pour<1){
            Box(d,-14.1,top,28.2,-top,0,rose);
            d.PushOpacity(stream);
            Box(d,-13.96,top,27.92,1.61,.72,hot);
            Glint(d,-2.26,top*.6,Min(3.26,-top*.214),pearl);
            Glint(d,4.08,top*.72,Min(1.92,-top*.13),hot);
            d.Pop();
        }
        if(pour>0){
            Box(d,-14.11,lower,28.22,18.98-lower,0,rose);
            d.PushOpacity(stream);At(d,0,lower,0,Sin(pour*PI));
            P(d,"M-12.41 1.31 Q-6.85 1.21 -.12 -3.59 Q6.91 1.26 12.41 1.31Z",hot);d.Pop();
            Box(d,-13.96,lower,27.92,1.32,.59,gold);
            d.Pop();
        }
        d.PushOpacity(stream);
        L(d,0,-1.98,0,lower,B("FF86B2"),1.86);
        for(int j=0;j<4;j++){
            double t=Frac(3*p+j*.25);
            O(d,1.02*t*Sin(t*12),lower*t,.91+.28*Sin(PI*t),hot);
        }
        d.Pop();
        Glint(d,4.08,14.98,2.42,pearl);
        Glint(d,-4.08,-14.98,2.42,pearl);
        d.Pop();P(d,bulb,null,2.34,blush);
        for(int j=0;j<2;j++){
            At(d,0,0,j*180);
            P(d,"M-10.14 -15.48 Q-9.93 -11.66 -6.25 -8.46",null,1.69,pearl);
            Box(d,-16.94,-23.26,33.88,5.37,2.46,rose,2.04,pearl);
            L(d,-12.78,-21.16,-6.24,-21.16,blush,1.48);
            At(d,0,-20.39);
            P(d,"M0 -4.41 L4.86 0 0 4.41 -4.86 0Z",gold,1.5,ink);
            Glint(d,0,0,2.59,pearl);
            d.Pop();d.Pop();
        }
        d.Pop();
        Shine(d,-17.47,4.51,3.27+(twinkle?.89*Sin(2*Tau*p):0),blush);
        Shine(d,16.83,-3.8,3.18+(twinkle?.87*Cos(3*Tau*p):0),hot);
    }

    static void Postbot(DrawingContext d,double p,bool twinkle)
    {
        var ink=B("091931");var blue=B("3472ED");var pale=B("9ADFFF");var ice=B("ECFAFF");
        var cyan=B("55F8FF");var gold=B("FFCC42");var coral=B("FF694A");
        double a=Tau*p;
        Shine(d,-24.88,-14.58,3.18+(twinkle?.58*Sin(3*a):0),cyan);
        Shine(d,21.21,-19.94,3.76+(twinkle?.77*Cos(2*a):0),gold);
        O(d,25.46,17.55,.98+.51*Cos(3*a),ice);
        O(d,-21.93,20.36,1.13+.51*Sin(2*a),cyan);
        At(d,1.01*Sin(a),1.29*Sin(2*a),2.47*Sin(a+.4));
        // Twin thrusters follow the body, while the mail wings pivot independently.
        for(int s=-1;s<=1;s+=2){
            Flip(d,s);
            At(d,7.02,16.21);
            d.PushTransform(new ScaleTransform(1,.95+.13*Cos(6*a+s*1.3)));
            P(d,"M-3.69 0 Q-3.41 7.38 0 11.03 Q3.41 7.38 3.69 0Z",blue);
            P(d,"M-2.51 .01 Q-1.8 5.29 0 8.34 Q1.8 5.29 2.51 .01Z",cyan);
            P(d,"M-1.41 -.04 L0 5.84 1.41 -.04Z",ice);d.Pop();
            Box(d,-4.18,-1.63,8.36,4.01,1.44,blue,1.64,ice);d.Pop();
            At(d,12.37,7.89,-11.61*Sin(3*a-.22));
            P(d,"M-1.31 -1.67 Q5.49 -4.06 14.81 -8.4 Q15.9 -4.5 10.75 -1.88 Q13.09 -.43 7.53 2.34 Q9.47 5.61 1.13 6.22Z",pale,2.03,ice);
            P(d,"M.06 -1.13 L14.58 -8.12 Q14.97 -4.82 8.48 -2.66 L.09 .57Z",ice);
            L(d,6.62,1.01,10.43,-.42,blue,1.23);
            d.Pop();d.Pop();
        }
        // Ball antenna on a spring above the enamel shell.
        At(d,0,-6.27+.41*Cos(2*a),-6.43*Sin(a+.51));
        At(d,.07,-10.63,12.36*Sin(a*3+.3));
        L(d,0,0,0,-7.24,pale,2.25);
        O(d,0,-7.85,3.21,coral,1.52,ice);
        O(d,-.61,-8.66,.96+.48*Cos(4*a),W);d.Pop();
        Box(d,-20.93,-5.53,41.86,12.33,4.62,blue,1.93,ice);
        Box(d,-17.25,-11.91,34.5,24.78,9.74,pale,2.36,ice);
        Box(d,-16.32,-11.78,32.65,17.72,8.97,ice);
        Box(d,-14.27,-7.87,28.54,16.29,7.54,ink,1.94,blue);
        P(d,"M-11.87 -2.08 Q-10.33 -5.81 -6.84 -5.66",null,1.47,B("456097"));
        At(d,1.47*Sin(a),.56*Sin(a*2));
        double blink=Pulse(p-.23,.054)+Pulse(p-.732,.046);
        for(int s=-1;s<=1;s+=2){
            double x=6.43*s,h=7.64-5.87*blink;
            Box(d,x-1.94,-.04-h*.5,3.88,h,1.94,cyan);
        }
        P(d,"M-2.36 2.36 Q0 5.38 2.36 2.36",null,1.62,cyan);d.Pop();d.Pop();
        // A letter overlaps the lower edge, held between two mitts.
        At(d,0,10.7,3.6*Sin(a+.91));
        Box(d,-12.84,-7.04,25.68,14.08,2.24,gold,2.21,ink);
        Box(d,-12.46,-6.69,24.92,13.38,1.97,gold,1.27,B("FFF5D6"));
        P(d,"M-11.83 5.81 L-4.33 .08 M11.83 5.81 L4.33 .08",null,1.32,B("D47927"));
        P(d,"M-11.38 -5.78 L-.07 2.64 11.4 -5.78Z",B("FFF5D6"));
        P(d,"M-11.27 -5.51 L0 2.41 11.27 -5.51",null,1.4,B("AD511C"));
        O(d,0,1.29,2.75,coral);
        for(int s=-1;s<=1;s+=2){
            At(d,12.93*s,1.71,21*s);
            Box(d,-3.26,-4.01,6.52,8.02,2.86,blue,1.7,ice);
            L(d,-.96,-1.27,1.04,-1.27,pale,1.16);d.Pop();
        }
        d.Pop();d.Pop();
    }
}
