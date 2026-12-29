// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal sealed class TownArt:JourneyArt
{
    internal TownArt(int index):base(All[index]){}
    private static readonly Theme[] All=[
        new(0,"草莓餐车","#281929","#735366","#E9C6C9","#F62C4C","#FF8495","#D20936","#D80A37","#441F31","#FFD957","#FFD8DB","#FF415C"),
        new(1,"小鸭游船","#082741","#42647C","#B4D9EA","#009CDD","#45CCFC","#006AA3","#0072AE","#093653","#FFE340","#BDEBFF","#09ACEC"),
        new(2,"麦田农车","#152E27","#506B57","#C7D9C4","#49A329","#9AD764","#2D7716","#33791A","#17392C","#FFD93D","#DBF1C0","#61BB31"),
        new(3,"星邮火箭","#1A1B43","#53567C","#CDCEF5","#6651EE","#9D96FF","#5034CB","#5640CF","#22204F","#6CF5F4","#D5D6FF","#8564FF")
    ];

    protected override void Vehicle(DrawingContext d,int i,double p,bool twinkle)
    {
        switch(i){
            case 0: CreamVan(d,p);break;
            case 1: DuckBoat(d,p);break;
            case 2: Tractor(d,p);break;
            case 3: Rocket(d,p,twinkle);break;
        }
    }

    internal override void Header(DrawingContext d,double x,double y,double w)
    {
        At(d,x,y+61);
        var line=Paint.Route;
        switch(Paint.ID){
            case 0:
                // A candy stripe under the display window.
                Box(d,0,-.68,w,3.87,0,line);
                for(int j=3;j<w-4;j+=12){
                    At(d,j,0);P(d,"M0 3.23 H3.56 L6.28 -.72 H2.72Z",B("FFCED3"));d.Pop();
                }
                At(d,w-44,-6.54);
                Glint(d,-17.64,1.41,3.37,line);
                Glint(d,17.64,-1.55,3.97,line);
                At(d,0,0,13,.807);
                P(d,BerryBody,W,5.38,W);P(d,Crown,W,4.36,W);
                Fruit(d,B("B60938"),B("FF3853"),1.94);
                d.Pop();d.Pop();break;
            case 1:
                Box(d,0,.62,w,3.33,0,line);
                Box(d,0,-3.4,w-80,1.41,0,B("5BC9FA"));
                At(d,w-80,-2.47);
                P(d,"M0 0 H9.41 Q15.53 0 21.31 -4 Q26.8 .02 32.55 0 Q37.78 .01 43.59 -4 Q49.42 .03 54.89 0 H80",null,2.07,B("15B5F6"));
                P(d,"M25 -13.78 Q30.22 -14.24 33.16 -9.79 Q35.5 -14.48 42.06 -16.02 M50.58 -9.34 Q53.36 -9.46 55.83 -6.71 Q57.2 -9.22 61.26 -10.62",null,2.02,line);
                d.Pop();break;
            case 2:
                Box(d,0,-1.3,w,3.39,0,line);
                Box(d,0,3.42,w,1.22,0,B("92D64C"));
                At(d,w-60,.31);
                L(d,0,0,27.13,-8.76,line,1.94);
                for(int j=0;j<3;j++){
                    At(d,8.76+7.37*j,-3.37-2.26*j,-17);
                    P(d,"M0 -.41 Q-6.63 -1.31 -5.71 -7.03 Q.12 -6.81 0 -.41Z",B("FED639"),1.27,B("BD7703"));
                    P(d,"M1.45 .4 Q1.26 5.04 -4.52 6.51 Q-5.2 1.26 1.45 .4Z",B("FED639"),1.27,B("BD7703"));
                    d.Pop();
                }
                At(d,25.21,-8.21,-18);
                P(d,"M0 0 Q4.01 -5.15 10.28 0 Q4.7 5.32 0 0Z",B("FFD337"),1.26,B("BD7703"));d.Pop();d.Pop();break;
            case 3:
                Box(d,0,1.24,w,2.9,0,line);
                for(int j=75;j<w-85;j+=12)L(d,j,-2.86,j+4.21,-2.86,B("A08AFC"),1.78);
                At(d,w-47,-2.86);
                P(d,"M-38 0 Q-32.51 -1 -29.08 -3.61 M-25.23 -6.3 Q-18.18 -12.7 -17.84 -6.42 Q-18.35 -2.33 -22.86 -4.4 M-18.57 -.55 Q-12.43 2.16 -7.58 -1.74",null,1.77,line);
                P(d,"M-5 -6.66 L17.83 -14 L10.42 3 L4.56 -2.73 L1.32 .56 L1.02 -4.21Z",B("94F0FF"),1.81,line);
                P(d,"M1.19 -4.13 L16.68 -13.1 L4.47 -2.37",null,1.46,line);
                Glint(d,26.94,-5.48,3.46,line);d.Pop();break;
        }
        d.Pop();
    }
    protected override void Route(DrawingContext d,Theme c,double y,double h)
    {
        var line=c.Route;
        switch(c.ID){
            case 0:
                Box(d,-2.69,y,5.38,h,0,line);
                for(int k=0;k<3;k++){
                    At(d,0,y+17.91+k*8.98);
                    P(d,"M-2.77 0 L2.77 -3.24 V.21 L-2.77 3.49Z",B("FFCED3"));d.Pop();
                }
                break;
            case 1:
                O(d,-.27,y+17.73,1.94,line);
                O(d,0,y+27,3.08,W,1.89,line);
                O(d,.27,y+36.27,1.94,line);break;
            case 2:
                Box(d,-2.81,y,5.62,h,0,line);
                for(int k=0;k<4;k++){
                    At(d,0,y+17.11+k*6.57);
                    P(d,"M-2.88 -2.39 L0 -.62 L2.88 -2.39 V-.18 L0 1.59 L-2.88 -.18Z",W);d.Pop();
                }
                break;
            case 3:
                L(d,0,y+14.23,0,y+18.14,line,3.44);
                L(d,0,y+35.86,0,y+39.77,line,3.44);
                Glint(d,0,y+27,4.71,line);break;
        }
    }
    static void Cog(DrawingContext d,Brush stroke,Brush body)
    {
        O(d,0,0,11.45,stroke);
        for(int k=0;k<10;k++){
            At(d,0,0,k*36);
            Box(d,-2.64,-13.13,5.28,3.41,.96,stroke);d.Pop();
        }
        O(d,0,0,8.79,body);
    }
    protected override void Station(DrawingContext d,int i,int row,double p)
    {
        var c=All[i];var ink=c.Border;
        double q=Pulse(p-row/3.0,.318);
        switch(i){
            case 0:
                P(d,BerryBody,W,2.41,ink);
                if(q>.01){
                    At(d,0,1.16,0,.852*q);
                    P(d,BerryBody,c.Route);Seeds(d,W);d.Pop();
                }
                P(d,Crown,q>.55?B("43CC69"):W,2.03,ink);break;
            case 1:
                At(d,0,0,45);FloatRing(d,W,c.Route,ink,11.53,1.77);d.Pop();
                if(q>.01){
                    At(d,0,.16,0,q);
                    P(d,"M0 -4.81 Q7.64 4.38 0 4.42 Q-7.64 4.38 0 -4.81Z",c.Route);
                    d.Pop();
                }
                break;
            case 2:
                Cog(d,ink,W);
                if(q>.01){
                    At(d,0,0,360*p,q);
                    O(d,0,0,6.96,c.Route);O(d,0,0,3.32,Sun);
                    for(int j=0;j<3;j++){
                        At(d,0,0,j*120);
                        O(d,0,-5.2,.97,W);d.Pop();
                    }
                    d.Pop();
                }
                break;
            case 3:
                Mail(d,W,ink,2.49);
                if(q>.01){
                    At(d,0,-.37,0,1.24*q);
                    P(d,"M0 -2.31 C-3.88 -7.43 -10.36 -1.27 0 5.42 C10.36 -1.27 3.88 -7.43 0 -2.31Z",B("FF3767"),1.67,W);d.Pop();
                }
                break;
        }
    }
    protected override void Finish(DrawingContext d,int i)
    {
        var c=All[i];var ink=c.Bottom;
        switch(i){
            case 0:
                At(d,0,0,0,1.15);P(d,BerryBody,c.Done,.87,c.Done);P(d,Crown,c.Done,.87,c.Done);d.Pop();break;
            case 1:
                O(d,0,0,14.68,c.Done);
                for(int k=0;k<4;k++){
                    At(d,0,0,45+90*k);
                    P(d,"M-2.71 -14.88 L-2.04 -10.65 Q0 -10.97 2.04 -10.65 L2.71 -14.88Z",ink);d.Pop();
                }
                break;
            case 2:
                At(d,0,0,0,1.14);Cog(d,c.Done,c.Done);d.Pop();break;
            case 3:
                At(d,0,0,0,1.24);Box(d,-12.08,-8.78,24.16,17.56,2.79,c.Done);
                P(d,"M-12 -6.67 L-7.03 -3.97 M12 -6.67 L7.92 -4.34",null,1.31,ink);d.Pop();
                break;
        }
        At(d,0,i==0?1.67:0,0,i==0?.91:1);
        P(d,"M-6.1 -.2 L-1.66 4.6 6.2 -4.9",null,3.66,ink);d.Pop();
    }

    // The fruit keeps its crown when it becomes a route marker.
    const string BerryBody="M0 -6.4 C7.1 -10.78 13.89 -5.48 10.13 2.49 C7.2 9.19 2.44 12.38 0 12.38 C-2.44 12.38 -7.2 9.19 -10.13 2.49 C-13.89 -5.48 -7.1 -10.78 0 -6.4Z";
    const string Crown="M-1.19 -9.66 Q-3.05 -13.13 .41 -13.6 Q2.57 -13.87 2.42 -10.25 Q7.38 -12.04 8.52 -8.43 L3.82 -6.14 L5.27 -3.36 Q1.65 -3.7 .04 -5.56 Q-1.97 -3.5 -5.11 -3.36 L-3.9 -6.11 L-8.54 -8.38 Q-6.87 -11.69 -1.19 -9.66Z";
    static void Seeds(DrawingContext d,Brush color)
    {
        foreach(int s in new[]{-1,1})L(d,4.1*s,-.65,3.89*s,.4,color,2.37);
        L(d,0,4.59,0,5.68,color,2.32);
    }
    static void Fruit(DrawingContext d,Brush edge,Brush body,double t)
    {
        P(d,BerryBody,body,t,edge);
        P(d,Crown,B("43CC69"),t*.84,edge);
        Seeds(d,B("FFF6C4"));
    }
    static void CreamVan(DrawingContext d,double p)
    {
        var red=B("FF3853");var shade=B("CB143E");
        var cream=B("FFF6D9");var edge=B("201A32");
        double rise=.54*Cos(4*Tau*p)+.26*Cos(2*Tau*p);
        At(d,0,rise,.94*Sin(Tau*p*2));
        // Rounded driver's cab and the refrigerated display share a chassis.
        const string cab="M.66 -8.3 H14.47 Q18.09 -8.3 19.72 -4.76 L23.83 3.55 Q27.36 4.25 27.36 8.53 V14.96 Q27.36 18.64 23.47 18.64 H.66Z";
        P(d,cab,red,2.58,edge);
        const string glass="M9.14 -4.69 H14.38 Q15.82 -4.69 16.66 -3.03 L19.69 3.81 H9.14Z";
        P(d,glass,Glass);GlassShine(d,glass,5.78,-.48,14.67,9.6,p*2);P(d,glass,null,1.94,edge);
        Box(d,8.52,7.04,5.02,1.93,.96,cream);
        Box(d,22.91,7.71,4.56,4.49,1.43,Sun,1.42,edge);
        Box(d,-26.03,-11.58,32.77,30.27,3.31,cream,2.61,edge);
        Box(d,-24.75,10.66,30.19,6.72,.7,red);
        Box(d,-27.74,14.53,56.45,4.9,2.07,shade,2.29,edge);
        // Bakery counter. A golden bun is visible behind the glass.
        Box(d,-22.64,-5.31,25.92,13.83,1.83,Glass,1.84,edge);
        P(d,"M-19.96 8.03 C-20.51 1.11 -9.1 .84 -9.03 8.03Z",B("FFB73B"));
        L(d,-15.16,3.94,-16.05,5.34,cream,1.38);
        Box(d,-5.95,2.8,4.83,5.01,1.14,B("71E1CF"));
        Box(d,-24.4,7.82,29.36,3.7,1.55,cream,1.98,edge);
        // The strawberry sign rocks on its mount as the van goes over the road.
        At(d,-9.52,-18.41,-10+6.31*Sin(4*Tau*p-.5),.697);
        Fruit(d,edge,red,2.85);d.Pop();
        At(d,-9.67,-10.3);
        d.PushTransform(new ScaleTransform(1.0,.981+.063*Sin(4*Tau*p-.22)));
        const string canopy="M-15.33 -1.57 H15.33 L17.92 5.57 C18.11 10.65 11.43 11.25 10.76 6.22 C10.24 10.97 4.23 10.97 3.58 6.22 C3.03 11.19 -3.03 11.19 -3.58 6.22 C-4.23 10.97 -10.24 10.97 -10.76 6.22 C-11.43 11.25 -18.11 10.65 -17.92 5.57Z";
        P(d,canopy,red);
        d.PushClip(Shape(canopy));
        P(d,"M-9.38 -1.82 H-3.14 L-3.75 11.06 H-11.96Z M9.38 -1.82 H3.14 L3.75 11.06 H11.96Z",W);
        Box(d,-18.1,4.51,36.2,6.34,0,B("36BD0D45"));d.Pop();
        P(d,canopy,null,2.19,edge);d.Pop();d.Pop();d.Pop();
        foreach(int s in new[]{-1,1}){
            At(d,s*15.72,19.51,p*720);
            O(d,0,0,7.59,edge);O(d,0,0,4.62,cream);O(d,0,0,2.53,red);
            L(d,0,-2.27,0,-4.58,red,1.51);L(d,0,2.27,0,4.58,red,1.51);d.Pop();
        }
    }

    static void FloatRing(DrawingContext d,Brush inner,Brush stripe,Brush edge,double r,double t)
    {
        At(d,0,0,0,r/10);
        O(d,0,0,10,W);
        for(int i=0;i<4;i++){
            At(d,0,0,i*90);
            P(d,"M-4.56 -8.91 Q0 -11.21 4.56 -8.91 L2.54 -4.01 H-2.54Z",stripe);d.Pop();
        }
        O(d,0,0,10,Brushes.Transparent,t,edge);
        O(d,0,0,5.89,inner,t*.73,edge);
        d.Pop();
    }
    static void DuckBoat(DrawingContext d,double p)
    {
        var yellow=B("FFDE32");var orange=B("FF9127");var blue=B("1976F6");
        var cyan=B("12B7F1");var hull=B("1047AD");
        double slow=Sin(Tau*2*p-.62);
        // Clip against the moving waterline before applying roll to the hull.
        const string wave="M-28 0 Q-21 -5.57 -14 0 Q-7 5.57 0 0 Q7 -5.57 14 0 Q21 5.57 28 0";
        double wx=1.18*Cos(2*Tau*p),wy=23.34+.56*Cos(2*Tau*p);
        At(d,wx,wy);
        d.PushClip(Shape(wave+" H36 V-60 H-36 V0Z"));
        At(d,-wx,-wy+.65+.97*slow,3.32*Sin(2*Tau*p+.41));
        P(d,"M-26.05 4.34 Q-17.28 8.03 21 2.14 L13.47 13.91 H-22Z",K,2.59);
        P(d,"M-20.01 7.82 Q-16.16 -3.04 -22.14 -6.01 Q-15.58 -7.19 -10.91 -3.78 L1.37 -7.8 Q14.22 -7.91 14.51 7.94Z",yellow,2.49);
        At(d,3.85,-8.24+.47*Sin(3*Tau*p),2.93*Sin(3*Tau*p+.31),.947);
        P(d,"M-12.01 12.81 C-16.86 .59 -13.26 -11.8 -.36 -12.7 C9.86 -13.42 16.08 -4.47 12.36 6.26 Q11.17 11.8 5.35 13.47",yellow,2.48);
        // A two-part brim and golden badge keep the cap legible in the 38 px dock.
        At(d,-3.8,-11.12,-13+3.72*Sin(3*Tau*p-.37));
        P(d,"M-8.62 1.31 C-15.21 -5.48 -7.47 -8.02 .11 -8.15 C8.83 -8.19 14.06 -5.47 8.34 .57Z",W,2.24);
        Box(d,-9,-1.97,18.01,4.07,1.23,blue,1.97);
        L(d,6.47,1.29,12.12,1.29,K,2.39);
        O(d,1.32,-3.42,2.44,Sun,1.56);d.Pop();
        P(d,"M12.15 .03 Q15.94 1.92 19.61 1.49 C25.23 .61 22.51 8.49 14.16 8.48 Q7.71 8.76 7.39 4.62 Q7.21 2.03 12.15 .03Z",orange,2.22);
        L(d,16.23,4.92,20.37,4.25,B("D65516"),1.22);
        double lid=1-Pulse(p-.552,.057);
        d.DrawEllipse(K,null,new(3.88,-1.18),2.15,.51+2.42*lid);
        if(lid>.43)O(d,4.49,-2.42,.64*lid,W);
        d.DrawEllipse(B("FF8558"),null,new(-1.85,2.45),3.04,1.69);d.Pop();
        At(d,-8.67,1.97,-12+10.34*Sin(Tau*3*p+.22));
        P(d,"M1.52 4.91 Q-6.84 5.7 -9.72 -2.89 C-6.25 -.14 1.37 -6.82 5.8 -.57 Q7.67 4.32 1.52 4.91Z",B("FFB620"),1.95);d.Pop();
        const string boat="M-27.79 4.01 Q-13.09 6.07 5.19 4.29 L26.95 1.52 Q25.17 16.47 11.57 20.93 H-18.56 Q-24.52 16.19 -27.79 4.01Z";
        P(d,boat,cyan);
        d.PushClip(Shape(boat));
        P(d,"M-29.06 13.72 Q5.33 15.51 28 7.13 V24.15 H-26Z",hull);
        P(d,"M-28.86 9.48 Q4.04 12.07 27.84 5.39",null,2.84,W);d.Pop();
        P(d,boat,null,2.61);
        foreach(double q in new[]{9.82,17.16})O(d,q,14.21-(q-9.82)*.27,1.63,W);
        At(d,-10.21,12.04,-38+6*slow);FloatRing(d,blue,B("FF4E36"),K,7.82,2.28);d.Pop();d.Pop();
        d.Pop();
        P(d,wave,null,5.06,W);P(d,wave,null,2.97,B("009CDD"));d.Pop();
    }

    static void Mail(DrawingContext d,Brush paper,Brush edge,double t)
    {
        Box(d,-12.08,-8.78,24.16,17.56,2.79,paper,t,edge);
        P(d,"M-11.14 -6.5 L-1.58 .5 Q0 1.64 1.58 .5 L11.14 -6.5",null,t*.86,edge);
    }
    static void Seal(DrawingContext d,Brush red)
    {
        P(d,"M0 -2.31 C-3.88 -7.43 -10.36 -1.27 0 5.42 C10.36 -1.27 3.88 -7.43 0 -2.31Z",red);
    }
    static void Rocket(DrawingContext d,double p,bool twinkle)
    {
        var edge=B("181838");var cap=B("8053F6");var mid=B("513BD2");
        var cool=B("71F5FF");var rose=B("FF3767");
        double h=Sin(Tau*2*p-.49),jet=.5+.27*Sin(8*Tau*p)+.23*Sin(5*Tau*p+.32);
        // The nozzle and the inner flame use different strokes of the same cycle.
        At(d,.68+.97*h,-.88-1.13*h,41.25+2.97*Sin(Tau*p),.943);
        At(d,0,18.55,0,1);
        d.PushTransform(new ScaleTransform(.92+.12*Sin(Tau*6*p),.55+.46*jet));
        P(d,"M-6 -.74 Q-8.44 6.48 0 18.45 Q8.44 6.48 6 -.74Z",B("FF673A"),2.33,edge);
        P(d,"M-3.5 .18 Q-4.97 4.57 0 11.92 Q4.97 4.57 3.5 .18Z",Sun);
        d.Pop();d.Pop();
        foreach(int s in new[]{-1,1}){
            Flip(d,s);
            P(d,"M9.13 -3.76 Q21.09 1.35 19.37 19.79 L8.41 13.66Z",cap,2.76,edge);
            P(d,"M13.18 5.42 L16.87 12.68 L11.72 10.47Z",mid);d.Pop();
        }
        P(d,"M-6.48 11.92 H6.48 L9.23 19.37 H-9.23Z",cool,2.53,edge);
        const string hull="M-8.92 14.16 C-18.01 -2.94 -11.4 -24.27 -2.18 -32.97 Q0 -35.19 2.18 -32.97 C11.4 -24.27 18.01 -2.94 8.92 14.16Z";
        P(d,hull,W);
        d.PushClip(Shape(hull));
        P(d,"M-4.63 -33.27 C7.78 -23.42 11.88 3.53 2.72 15.5 H15 V-36Z",B("BFD6FE"));
        P(d,"M-14.11 -18.20 Q0 -13.74 14.11 -18.2 V-36.01 H-14.11Z",cap,2.04,edge);
        P(d,"M-14.36 7.03 Q0 10.9 14.36 7.03 V16.63 H-14.36Z",mid,1.78,edge);
        L(d,-4.51,-22.64,-2.24,-26.03,B("CFBCFF"),2.06);
        d.Pop();P(d,hull,null,2.76,edge);
        // Airmail emblem on the side. A heart seals the flap.
        At(d,0,-4.29,-22,.771);
        Mail(d,cool,edge,2.56);
        At(d,0,.41,0,1+.15*Sin(3*Tau*p));Seal(d,rose);d.Pop();d.Pop();
        d.Pop();
        Glint(d,-17.73,-15.93,4.43+(twinkle?1.16*Sin(Tau*3*p+.4):0),B("FFB300"));
        Glint(d,-5.32,-24.3,2.59+(twinkle?1.03*Cos(Tau*3*p):0),cap);
        Glint(d,20.9,16.74,3.92+(twinkle?1.24*Cos(Tau*2*p):0),cap);
    }

    static void TractorWheel(DrawingContext d,double x,double y,double r,double a)
    {
        var rim=B("FFB821");var tire=B("102436");
        At(d,x,y,a,r/13.1);
        O(d,0,0,12.34,tire);
        for(int k=0;k<10;k++){
            At(d,0,0,k*36);Box(d,-2.63,-13.66,5.26,3.79,.92,tire);d.Pop();
        }
        O(d,0,0,8.41,rim);
        O(d,0,0,6.14,B("FFDE39"));
        O(d,0,0,3.08,tire);
        for(int j=0;j<3;j++){
            At(d,0,0,j*120.0);
            O(d,0,-5.48,1.14,tire);d.Pop();
        }
        d.Pop();
    }
    static void Tractor(DrawingContext d,double p)
    {
        Brush green=B("74CE39"),dark=B("158956"),gold=B("FFB31C");
        // The small front wheel makes three turns per two turns of the large rear one.
        At(d,0,.67*Cos(4*Tau*p),-1.31*Sin(Tau*2*p));
        for(int k=0;k<2;k++){
            double u=Frac(p*2+k*.5+.145);
            double r=(.23+.77*Smooth(u*5))*Smooth((1-u)*3.1);
            if(r>.03){
                At(d,13.5-5.11*u+.23*Sin(Tau*u),-16.49-10.53*u,0,r*(.62+.47*u));
                O(d,0,0,3.17,B("D4E9F6"),1.72);d.Pop();
            }
        }
        // Upright exhaust, rounded bonnet and yellow intake stripe.
        Box(d,11.43,-12.85,4.02,15.19,1.22,B("405B72"),2.09);
        L(d,10.69,-12.74,15.95,-12.74,K,2.71);
        Box(d,-21.14,-1.47,45.89,17.9,3.07,dark,2.43);
        P(d,"M.02 -4.87 H19.79 Q25.24 -4.87 25.24 .76 V9.23 H.02Z",green,2.54);
        L(d,6.41,-.59,18.24,-.59,Sun,2.38);
        for(int k=0;k<3;k++)L(d,7.46+k*3.98,3.12,7.46+k*3.98,5.28,K,1.68);
        Lamp(d,24.03,2.11,3.05,4*p);
        Box(d,21.16,10.38,7.99,4.28,1.49,B("95B6C9"),2.14);
        const string window="M-19.41 -18.4 H-.97 L3.81 -2.17 V5.83 H-19.41Z";
        P(d,window,Glass);
        GlassShine(d,window,-18.79,-8.92,19.24,19.28,p*2);P(d,window,null,2.81);
        L(d,-13.4,-16.57,-13.4,.19,K,2.02);
        // Roof lamp alternates between amber and pale yellow.
        Box(d,-15.07,-26.85,7.92,7.93,2.76,gold,2.19);
        O(d,-11.11,-23.67,1.17+1.26*Pulse(p*4,.37),B("FFF6B0"));
        Box(d,-23.04,-21.58,26.28,5.65,2.51,green,2.43);
        L(d,-18.87,-19.11,-6.37,-19.11,B("D5FD6B"),1.54);
        P(d,"M-26.56 1.43 C-22.17 -5.01 -6.42 -5.81 -.41 5.17 L-1.69 11.26 H-23.32Z",green,2.48);
        Box(d,-3.9,10.39,13.94,6.96,1.28,dark,2.24);
        L(d,.74,13.73,5.06,13.73,B("CFF76B"),1.72);
        d.Pop();
        TractorWheel(d,-14.67,13.05,13.54,720*p);
        TractorWheel(d,18.12,17.6,8.99,1080*p+.86);
    }
}
