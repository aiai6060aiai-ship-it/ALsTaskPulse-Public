// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // 32 · 北海战熊 / 赤焰凤凰 / 药剂黑猫 / 宫廷弄臣·北海
    private static class Guilds
    {
        static readonly Atlas Art=new(32);
        static void Tick(DrawingContext d,double x,double y,double size=1)
        {
            At(d,x,y,0,size);
            const string mark="M-6.9 -.85 L-1.9 4.21 6.59 -4.75";
            Curve(d,mark,null,Night,5.02);
            Curve(d,mark,null,White,3.31);
            d.Pop();
        }
        internal static void Draw(DrawingContext d,int i,int slot,double p)
        {
            if(slot<2){Emblem(d,i,slot==HeaderSlot,p);return;}
            if(slot==5){Complete(d,i);return;}
            switch(i)
            {
                case 0: Voyage(d,slot-2,p);break;
                case 1: Phoenix(d,slot-2,p);break;
                case 2: Potion(d,slot-2,p);break;
                case 3: Jester(d,slot-2,p);break;
            }
        }
        static readonly Brush Sunray=Ink("#FFFBD8"),Ice=Shade("#9BFEFF","#239DFF",106),
            Plum=Shade("#DF65FF","#6321CC"), Leaf=Shade("#D8FF52","#28B757",80);
        static void Jewel(DrawingContext d,double x,double y,double r,Brush fill,double stroke=1.06)
        {
            d.DrawEllipse(fill,Line(Night,stroke),new Point(x,y),r,r);
            d.DrawEllipse(White,null,new Point(x-.29*r,y-.34*r),.265*r,.213*r);
        }
        static void Complete(DrawingContext d,int i)
        {
            switch(i)
            {
                case 0:
                    // A brass ship's helm and a blue enamel boss.
                    for(int k=0;k<8;k++)
                    {
                        At(d,0,0,k*45);
                        d.DrawRoundedRectangle(Honey,Line(Night,1.27),new Rect(-1.79,-15.99,3.58,7.9),1.8,1.8);
                        d.Pop();
                    }
                    d.DrawEllipse(Honey,Line(Night,1.55),new Point(),12.37,12.37);
                    d.DrawEllipse(Sky,Line(Night,1.07),new Point(),9.88,9.88);
                    Tick(d,0,.13,.995);break;
                case 1:
                    Curve(d,"M-11 10 Q-18 2 -12.82 -8.83 Q-12 -5.9 -8.3 -4.5 C-9 -10 0 -12 -1 -17.33 Q9 -13 7.36 -4 Q10.5 -5 11.31 -10.16 C23 9 4 23 -11 10Z",Honey,Night,1.65);
                    Curve(d,"M-9 8 C-11.2 5 -10.9 .7 -10 -1 Q-8 .4 -6.06 .25 C-6.4 -4.5 .89 -7 .77 -10.91 Q5 -7.77 4.94 -.36 Q8 -1.87 9.8 -3.6 C17 9 -2 18 -9 8Z",Scarlet,Ink("#CD3D08"),.69);
                    Tick(d,0,3.11,.988);break;
                case 2:
                    for(int s=-1;s<=1;s+=2)
                    {
                        d.PushTransform(new ScaleTransform(s,1));
                        At(d,4.25,-11.71,13);
                        d.DrawEllipse(Honey,Line(Night,1.39),new Point(),3.64,4.95);
                        d.DrawEllipse(White,null,new Point(-.96,-2.35),1.03,.85);d.Pop();
                        At(d,12.18,-6.54,25);
                        d.DrawEllipse(Honey,Line(Night,1.38),new Point(),3.54,4.34);
                        d.DrawEllipse(White,null,new Point(-.77,-2.04),.96,.81);d.Pop();
                        d.Pop();
                    }
                    Curve(d,"M0 -6.16 Q6 -6.16 11.57 3.35 C16.21 12.26 9.5 15.68 3.92 13.95 Q0 12.6 -3.92 13.95 C-9.5 15.68 -16.21 12.26 -11.57 3.35 Q-6 -6.16 0 -6.16Z",Honey,Night,1.54);
                    Curve(d,"M0 -3.8 Q4 -4 9.48 4.59 C12 10.36 9.46 13.25 3.68 11.39 Q0 10.31 -3.68 11.39 C-9.46 13.25 -12 10.36 -9.48 4.59 Q-4 -4 0 -3.8Z",Emerald,Night,.91);
                    Tick(d,0,4.16,.954);break;
                default:
                    Curve(d,"M0 -16.79 L14.37 0 0 16.62 -14.37 0Z",Honey,Night,1.65);
                    Curve(d,"M0 -13.61 L11.83 0 0 13.39 -11.83 0Z",Violet,Night,.98);
                    Curve(d,"M0 -12.95 L11.2 0 H0Z M-11.2 0 H0 V12.8Z",Scarlet);
                    Jewel(d,-13.61,.13,2.39,Honey);
                    Jewel(d,13.61,.13,2.39,Honey);
                    Jewel(d,0,-14.37,2.42,Honey);
                    Tick(d,0,.52,.959);break;
            }
        }

        static void Emblem(DrawingContext d,int i,bool highlights,double p)
        {
            double u=Tau*p, size=i switch{0=>50.25,1=>50.52,2=>51.3,_=>50.6};
            double angle=i switch{
                0=>-2.44*Cos(2*u+.1)+.99*Sin(3*u),
                1=>3.15*Sin(u+.3)-1.37*Sin(2*u),
                2=>4.62*Bump(p,.269,.203)-2.61*Bump(p,.794,.173),
                _=>4.38*Sin(2*u+.47)};
            double shift=i switch{
                0=>.74*Sin(2*u+.23),1=>.88*Sin(2*u),2=>-.86*Bump(p,.28,.177),_=>-.76*Cos(4*u)};
            At(d,0,-.44,0,size/50);
            At(d,0,shift,angle);
            Art.Tile(d,i,0,0,0,50);
            if(highlights)switch(i){
                case 0:
                    Star(d,5.88,-14.78,3.68*Bump(p,.346,.113),White,11);
                    Star(d,2.29,18.62,3.41*Bump(p,.77,.094),White,-12);break;
                case 1:
                    Star(d,-1.47,-22.02,3.1*Bump(p,.188,.11),Sunray,9);
                    Star(d,6.15,17.77,4.11*Bump(p,.601,.109),White);break;
                case 2:
                    Star(d,-4.26,-12.42,3.73*Bump(p,.253,.126),Sunray,6);
                    Star(d,7.88,19.92,3.61*Bump(p,.796,.114),White,-12);break;
                case 3:
                    Star(d,19.33,-8.18,3.51*Bump(p,.158,.109),Sunray,19);
                    Star(d,-20.77,1.26,3.49*Bump(p,.678,.113),White,-11);
                    Star(d,3.34,-10.74,3.28*Bump(p,.399,.117),White,12);break;
            }
            d.Pop();d.Pop();
        }

        // Three alternating throws. A short dip at the end of each parabola
        // carries the ball inward before it leaves on the opposite arc.
        static Point Flight(double t)
        {
            double v=Frac(t*2)*.5,sign=Frac(t)<.5?1:-1;
            const double toss=.377;
            if(v<toss)
            {
                double f=v/toss;
                return new Point(sign*(-4.5+15.1*f+19.2*f*(1-f)),9.1-86.4*f*(1-f));
            }
            double h=(v-toss)/(.5-toss);
            return new Point(sign*(10.6-6.1*h*h),9.1+17.33*h*(1-h));
        }
        static void Juggle(DrawingContext d,double p)
        {
            for(int k=0;k<3;k++)
            {
                double t=2*p+k/3d+.04;
                var center=Flight(t);
                for(int j=6;j>=1;j--)
                {
                    var last=Flight(t-.009*j);
                    d.DrawEllipse(j<5?Light:Gold,null,last,1.22-.12*j,1.22-.12*j);
                }
                Jewel(d,center.X,center.Y,5.03,k switch{0=>Scarlet,1=>Honey,_=>Ice},1.19);
                d.DrawEllipse(White,null,new Point(center.X-.15,center.Y-2.48),.53,.55);
            }
        }
        static void Jester(DrawingContext d,int row,double p)
        {
            double t=Frac(2*p+.11);
            if(row==0)
            {
                double power=Bump(t,.268,.32);
                double angle=(8.36+8.31*power)*Sin(t*Tau*2);
                Art.Tile(d,3,1,0,-9.31,30.33,angle,.5,.192);
                for(int k=-1;k<=1;k+=2)
                {
                    d.PushTransform(new ScaleTransform(k,1));
                    double r=Bump(t,k==1?.399:.175,.117);
                    if(r>.042){
                        At(d,12.45,-4.21,0,r);
                        Curve(d,"M-2.53 -1.53 Q-.33 -.35 .44 2.16 M.22 -3.84 Q2.88 -1.67 3.19 .69",null,Gold,1.36);
                        d.Pop();
                    }
                    d.Pop();
                }
                return;
            }
            if(row==1){Juggle(d,p);return;}
            double a=Tau*(p*2+.089);
            double change=Sin(a);
            double action=Cos(a);
            // Give each mask its own bow; the smiling mask stays in front.
            Art.Tile(d,3,3,-4.65,-7.78-1.07*change,21.38-.72*change,-9.19+4.43*action);
            Art.Tile(d,3,2,4.21,7.24-1.35*change,21.88+.84*change,10.58+5.38*action);
            Star(d,11.31,-9.41,2.77*Bump(t,.428,.167),Light);
            Star(d,-11.29,9.41,2.93*Bump(t,.123,.161),White,7);
        }

        static readonly Brush FireTip=Shade("#FFEC40","#FD4800",91);
        static void EmberQuill(DrawingContext d,double p)
        {
            var t=p*Tau;
            At(d,.79*Sin(t),.35+2.1*Sin(2*t),-2.32+9.99*Cos(t),.96);
            Curve(d,"M-9.68 10.83 Q-15.2 3.7 -9.37 -5.89 L-8.75 -2.3 Q-7.09 -12.54 4.27 -14.88 Q8.76 -15.68 10.66 -18.9 Q15.22 -10.53 10.52 -2.58 L8.24 -4.11 9.73 1 C7.41 5.2 3.79 6.4 .06 6.85 L3.03 7.89 Q-2.11 12.92 -9.68 10.83Z",FireTip,Night,1.65);
            Curve(d,"M-9.55 9.7 Q-12.46 6.48 -10.67 .49 L-8.47 3 Q-8.32 -4.85 1.04 -9.56 Q6.28 -11.43 7.79 -12.72 Q6.89 -4.91 1.58 .03 L6.86 -1.53 Q4.56 3.82 -3.51 6.19 L-.09 7.79 Q-4.42 10.59 -9.55 9.7Z",Scarlet);
            Curve(d,"M-6.18 -5.08 Q-4.3 -11.19 3.81 -13.46",null,Sunray,1.68);
            Curve(d,"M-12.68 16.18 Q-8.66 7.49 4.5 -7.4",null,Night,2.79);
            Curve(d,"M-12.68 16.18 Q-8.66 7.49 4.5 -7.4",null,Honey,1.24);
            d.Pop();
            for(int k=0;k<3;k++)
            {
                var v=Frac(2*p+k/3d);
                Star(d,(k%2==0?10.74:-12.83)+1.28*Sin(v*Tau),11.3-21.4*v,2.01*Sin(v*PI),Light);
            }
        }
        const string Crack="M-12.04 -3.43 L-8.65 -5.81 -4.45 -3.92 0 -5.77 4.45 -3.92 8.65 -5.81 12.09 -3.43";
        static void Hatch(DrawingContext d,double p)
        {
            double q=Frac(p+.529);
            double open=Ease((q-.347)/.162)*(1-Ease((q-.671)/.156));
            double tilt=(1-open)*(7.43*Sin(10*PI*q)*Bump(q,.26,.25)+2.74*Sin(Tau*2*q));
            At(d,0,0,tilt);
            if(open<.003)
            {
                Art.Tile(d,1,1,0,0,33.49);
                Star(d,-6.41,-9.84,3.16*Bump(q,.144,.093),White,9);
                d.Pop();return;
            }
            // Both halves use the same serration so the complete egg closes flush.
            double lift=5.23*open;
            d.DrawEllipse(Amber,Line(Night,.73),new Point(0,-4.02),11.23,7.2*open);
            d.PushClip(new RectangleGeometry(new Rect(-10.21,-10.5,20.42,16.12)));
            Art.Tile(d,1,2,0,10.1-6.97*open,36.84,-3.7*Sin(q*Tau*4));
            d.Pop();
            At(d,0,-4.89*open,5.27*open);
            d.PushClip(PathOf(Crack+" H16 V-18 H-16 V-3.43Z"));
            Art.Tile(d,1,1,0,0,33.49);
            d.Pop();
            Curve(d,Crack,null,Night,1.17);
            d.Pop();
            At(d,0,lift);
            d.PushClip(PathOf(Crack+" H16 V18 H-16 V-3.43Z"));
            Art.Tile(d,1,1,0,0,33.49);
            d.Pop();
            Curve(d,Crack,null,Night,1.58);d.Pop();d.Pop();
            Star(d,11.55,-11.45,3.41*Bump(q,.488,.136),White);
            Star(d,-12.79,-9.6,2.7*Bump(q,.565,.108),Light);
        }
        static void Phoenix(DrawingContext d,int row,double p)
        {
            if(row==0){EmberQuill(d,p);return;}
            if(row==1){Hatch(d,p);return;}
            var q=Frac(p+.529);
            double a=Tau*4*p+1.32;
            double wave=Sin(a);
            At(d,0,1.88*wave+1.64*Cos(2*PI*q)-.27,-1.54*Sin(2*PI*p));
            for(int s=-1;s<=1;s+=2)
            {
                d.PushTransform(new ScaleTransform(s,1));
                Art.Tile(d,1,3,-4.71,3.47,11.08,7+28.6*Cos(a),.89,.828);
                d.Pop();
            }
            Art.Tile(d,1,2,0,.42,31.24);
            d.Pop();
            Star(d,-10.31,14.5,2.52*Bump(Frac(p*2),.506,.2),Light);
            Star(d,11.11,10.91,2.22*Bump(Frac(p*2),.643,.213),Light);
        }

        static readonly Brush BubbleGreen=Shade("#F5FF81","#59E11E",79),RoseFill=Shade("#FF90A4","#FF004D",88);
        static void Bubble(DrawingContext d,double x,double y,double r)
        {
            if(r<.15)return;
            At(d,x,y,0,r/3);
            d.DrawEllipse(BubbleGreen,Line(Night,.88),new Point(),3,3);
            d.DrawEllipse(White,null,new Point(-.88,-.91),.93,.77);
            d.Pop();
        }
        static void Heart(DrawingContext d,double x,double y,double scale,double angle)
        {
            if(scale<.016)return;
            At(d,x,y,angle,scale);
            Curve(d,"M0 -2.3 C-4.4 -6.99 -8.49 .23 0 5.68 C8.49 .23 4.4 -6.99 0 -2.3Z",RoseFill,Night,1.3);
            d.DrawEllipse(White,null,new Point(-2.25,-1.94),.95,.69);
            d.Pop();
        }
        static void Potion(DrawingContext d,int row,double p)
        {
            double t=Frac(p+.239),a=Tau*t;
            if(row==0)
            {
                double shake=Bump(t,.25,.2);
                At(d,.43,.14-1.81*shake,3.21*Sin(2*a)+7.03*Sin(7*a)*shake);
                Art.Tile(d,2,1,0,0,31.21);
                Star(d,-3.38,-1.27,2.89*Bump(t,.192,.108),White,7);
                Star(d,-1.09,2.22,2.34*Bump(t,.315,.104),White,-12);
                d.Pop();
                var f=Ease((t-.209)/.248);
                var r=Bump(t,.35,.137);
                if(r>.067)
                {
                    double x=1+10.71*Sin(f*2.45);
                    Jewel(d,x,2.47+13.82*f*f,3.17*r,RoseFill,1.07*r);
                }
                return;
            }
            if(row==1)
            {
                var pop=Bump(t,.43,.13);
                At(d,0,4.02-.87*pop,2.2*Sin(a*3));
                Art.Tile(d,2,2,0,0,31.76);
                for(int j=0;j<4;j++)
                {
                    var f=Frac(t*2+.25*j);
                    double r=2.64*Sin(PI*f)*(.91+.17*(j%2));
                    double x=-6+4.07*j+1.36*Sin(f*Tau+j*1.09);
                    Bubble(d,x,-3.29-18.21*f,r);
                    if(f>.78)Star(d,x,-18.92,1.97*Sin((f-.78)/.22*PI),Light,21);
                }
                Star(d,-2.92,6.63,2.29*Bump(t,.523,.155),White);
                d.Pop();
                return;
            }
            double h=Bump(t,.837,.168);
            double y=1.32-.91*h;
            double size=33.89;
            At(d,0,y,5.48*Sin(2*a)*(.91-h));
            Art.Tile(d,2,3,0,0,size);
            Star(d,-8.27,-1.21,3.13*Bump(t,.66,.116),White);
            Star(d,7.23,7.27,3.67*Bump(t,.92,.093),Sunray);
            d.Pop();
            double u=Ease((t-.673)/.305);
            Heart(d,9.43+2.07*u,-8.4-9.71*u,.857*h,11+9*u);
            Heart(d,-10.96,-7.73-6.31*u,.581*Bump(t,.788,.123),-21);
        }

        static void Voyage(DrawingContext d,int row,double p)
        {
            var a=p*Tau;
            if(row==0)
            {
                Art.Tile(d,0,1,0,0,31.52);
                double course=33+42*Sin(a)-15*Sin(3*a+.95);
                At(d,0,0,course);
                Curve(d,"M0 -10.4 L3.62 -.1 0 10.44 -3.62 -.1Z",Sky,Night,1.3);
                Curve(d,"M0 -10.4 L3.62 -.1 H-3.62Z",Red,Night,1.1);
                Curve(d,"M0 -8.44 V-2.4 L-2.22 -1.55Z",White);
                Jewel(d,0,0,2.05,Honey,1.12);d.Pop();
                Star(d,9.08,-10.1,3.4*Bump(p,.196,.105),White,12);
                Star(d,-9.31,10.28,2.77*Bump(p,.699,.113),White);
                return;
            }
            if(row==1)
            {
                double y=-1.51+1.49*Sin(a*2+.1);
                double heel=-5.97*Cos(a*2+.1)+2.26*Sin(3*a);
                Art.Tile(d,0,2,.2*Sin(2*a),y,31.03,heel);
                At(d,.65*Cos(3*a),12.97+.65*Sin(2*a),-1.81*Cos(2*a));
                Curve(d,"M-14.63 -1.3 Q-11.17 -4.15 -7.36 -1.74 Q-3 .5 .1 -1.84 Q3.25 -4.22 7.42 -1.96 Q10 0 14.42 -2.82 L13.02 .75 Q10.7 3.84 6.72 2.53 Q3 1.2 -.63 2.96 Q-5.08 4.4 -8.62 2.67 Q-13 2.42 -14.63 -1.3Z",Ice,Night,1.17);
                Curve(d,"M-13.5 -1.02 Q-11.44 -2.97 -7.43 -.92 Q-2.87 1.47 .47 -1.13 Q3.39 -3.23 7.07 -1.23 Q10.34 .68 13.39 -1.49",null,White,1.18);
                d.Pop();
                double v=Frac(3*p);
                for(int j=0;j<2;j++) {
                    var f=Frac(v+.43*j);
                    double h=Sin(f*PI);
                    d.DrawEllipse(White,null,new Point((8.4-5.48*j)-4.89*f,17.8+1.37*j),3.14*h,.71*h);
                }
                return;
            }
            double t=Frac(p+.502);
            var drop=Ease((t-.16)/.185)*(1-Ease((t-.518)/.424));
            double weight=Bump(t,.367,.086)-.42*Bump(t,.45,.092);
            double angle=7.06*Sin(2*a-.28)+1.65*Sin(a);
            Art.Tile(d,0,3,0,-2.91+5.96*drop+1.49*weight,32.94,angle);
            double splash=Bump(t,.396,.101);
            if(splash>.02)
            {
                for(int k=-1;k<=1;k+=2)
                {
                    d.PushTransform(new ScaleTransform(k,1));
                    At(d,10.74,17.0-1.5*splash,48,splash);
                    d.DrawEllipse(Ice,Line(Night,.69),new Point(),1.35,3.41);d.Pop();
                    d.DrawEllipse(White,null,new Point(14.66,17.71-.36*splash),1.31*splash,1.31*splash);
                    d.Pop();
                }
            }
            Star(d,-8.36,-7.53+5.96*drop,3.08*Bump(t,.679,.117),Sunray);
        }
    }
}
