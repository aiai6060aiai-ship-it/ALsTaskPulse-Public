// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // 35 · 杂耍小丑 / 发条小丑 / 糖果小丑 / 夜猫弄臣
    private static class Carnival
    {
        static readonly Atlas Art=new(35);
        internal static void Draw(DrawingContext d,int i,int slot,double p)
        {
            if(slot<2){Emblem(d,i,slot==HeaderSlot,p);return;}
            if(slot==5){Shield(d,i);return;}
            switch(i)
            {
                case 0: Juggle(d,slot-2,p);break;
                case 1: Clockwork(d,slot-2,p);break;
                case 2: Bonbon(d,slot-2,p);break;
                case 3: NightCat(d,slot-2,p);break;
            }
        }
        static void Shield(DrawingContext d,int i)=>Art.Tile(d,4,i,0,-.54,Art.WidthAt(4,i,31.2,34.75));


        static void Lolly(DrawingContext d,double p)
        {
            // The white stick is fixed to its own pivot. Rotate only the spiral.
            var q=Frac(p+.026);
            var tilt=17.5+8.93*Sin(Tau*p-.69);
            At(d,-.12,.37+Sin(2*Tau*p),tilt);
            d.PushClip(new RectangleGeometry(new Rect(-3.14,4.2,6.28,13)));
            Art.Tile(d,2,1,0,0,33.31);d.Pop();
            At(d,.018,-5.19,360*(.23*q+.77*Ease((q-.20)/.67)));
            d.DrawEllipse(Night,null,new Point(0,0),11.41,11.41);
            d.PushClip(new EllipseGeometry(new Point(0,0),11.28,11.28));
            Art.Tile(d,2,1,0,5.19,33.31);
            d.Pop();d.Pop();
            Gleam(d,-6.83,-12.31,Bump(q,.794,.123),3.83,9);
            d.Pop();
        }
        static void Toffee(DrawingContext d,double p)
        {
            var t=Frac(p+.08);
            double q=Clamp((t-.206)/.61,0,1);
            var h=4*q*(1-q);
            var a=-21.54+360*Ease(q)+6.63*Cos(4*PI*t);
            var y=3.39-9.53*h;
            Shadow(d,0,14.3,9.23-h*4.18);
            At(d,0,y,a);
            Art.Tile(d,2,2,0,0,30.66);
            d.Pop();
            for(int j=-1;j<=1;j+=2){
                double k=Bump(t,.194+.04*j,.095);
                Gleam(d,j*9.63,y-j*4.46-5.94,k,3.26);
            }
        }
        static void Cake(DrawingContext d,double p)
        {
            double q=Frac(2*p+.309);
            var lift=Clamp((q-.089)/.653,0,1);
            var air=4*lift*(1-lift);
            var bounce=Bump(q,.78,.091)+.44*Bump(q,.016,.074);
            Shadow(d,0,17,9.15-air*3.51);
            At(d,0,1.57-air*5.51+1.52*bounce,3.42*Sin(Tau*q));
            d.PushTransform(new ScaleTransform(1+.058*bounce,1-.109*bounce));
            Art.Tile(d,2,3,0,0,29.6);
            d.Pop();d.Pop();
            for(int j=0;j<3;j++){
                var r=Frac(q+.7-.22*j);
                var sign=(j%2==0?1:-1);
                if(r>.53)continue;
                var pulse=Sin(PI*r/.53);
                At(d,(8.68+3.79*r)*sign,-2.31-r*27,127*r-34);
                if(j==2)Star(d,0,0,2.82*pulse);
                else Slash(d,j==1?Gold:White,1.9*pulse,-.97*pulse,0,.97*pulse,0);
                d.Pop();
            }
        }
        static void Bonbon(DrawingContext d,int row,double p)
        {
            if(row==0)Lolly(d,p);
            else if(row==1)Toffee(d,p);
            else Cake(d,p);
        }

        static void Ratchet(DrawingContext d,double p)
        {
            double t=Frac(p+.874);
            double a=0;
            for(int j=0;j<4;j++)a+=90*Ease((t-j*.25)/.169);
            Art.Tile(d,1,1,0,0,25.35,a);
            var q=Frac(4*t);
            if(q>.677){
                var k=Sin(PI*(q-.677)/.323);
                At(d,0,0,a);
                Slash(d,Gold,1.73*k,10.49,-10.98,11.62,-12.54);
                Slash(d,White,1.43*k,12.4,-8.91,14.44,-9.65);
                d.Pop();
            }
        }
        static void Surprise(DrawingContext d,double p)
        {
            // The spring and puppet are clipped by the front rim of the open toy box.
            double q=Frac(p+.361);
            double up=Ease((q-.14)/.125)-Ease((q-.687)/.195);
            double osc=q>.252?Exp(-9.55*(q-.252))*Sin((q-.252)*Tau*6):0;
            double y=14.9-up*23.31-osc*4.15;
            double x=1.54*Sin(Tau*(q*2+.34))*up;
            double box=9.72+1.56*Bump(q,.118,.089)+.48*osc;
            Art.Tile(d,1,2,.69,box,20.87,0);
            double lip=box-6.18;
            d.PushClip(new RectangleGeometry(new Rect(-16,-26,32,26+lip)));
            if(y+6.51<lip)
            {
                double top=y+6.33;
                At(d,0,top);
                d.PushTransform(new ScaleTransform(1,(lip-top+.54)/6.3));
                const string spring="M0 0 L2.9 1 L-2.8 2.28 L2.79 3.72 L-2.86 5.08 L.19 6.31";
                Curve(d,spring,null,Night,2.06);Curve(d,spring,null,White,1.06);
                d.Pop();d.Pop();
            }
            if(y-9.2<lip)Art.Tile(d,1,0,x,y,17.66,4.15*Sin(2*Tau*q)+7*osc);
            d.Pop();
            double rays=Bump(q,.312,.084);
            foreach(int s in new[]{-1,1}){
                At(d,0,0,0,1);
                d.PushTransform(new ScaleTransform(s,1));
                Gleam(d,11,-13.4,rays,2.54);
                d.Pop();d.Pop();
            }
        }
        static void Locomotive(DrawingContext d,double p)
        {
            double x=.63*Sin(2*Tau*p),y=3.23+.43*Sin(6*Tau*p);
            At(d,x,y);
            Art.Tile(d,1,3,0,0,29.08);
            // A crank pin on each driving wheel carries the connecting rod.
            double a=-4*Tau*p;
            double dx=1.48*Cos(a),dy=1.48*Sin(a)+7.8;
            Slash(d,Night,1.85,-5.91+dx,dy,8.77+dx,dy);
            Slash(d,White,.87,-5.91+dx,dy,8.77+dx,dy);
            foreach(double cx in new[]{-5.91,1.43,8.77})
                d.DrawEllipse(Red,Line(Night,.64),new(cx+dx,dy),1.01,1.01);
            for(int j=0;j<3;j++){
                double r=Frac(p*3+j/3d),s=Sin(PI*r);
                double tx=-6+11.94*r*r,ty=-10.16-r*13.95;
                if(s<.13)continue;
                d.PushOpacity(Min(1,2.64*s));
                d.DrawEllipse(White,Line(Night,.89*s),new(tx,ty),s*(1.44+1.24*r),s*(1.34+.89*r));
                d.Pop();
            }
            d.Pop();
        }
        static void Clockwork(DrawingContext d,int row,double p)
        {
            if(row==0)Ratchet(d,p);
            else if(row==1)Surprise(d,p);
            else Locomotive(d,p);
        }

        static void WindupHead(DrawingContext d,double opening)
        {
            // Joint between the gold key and its bearing. Only the loop turns.
            const double join=-10.94;
            d.PushClip(new RectangleGeometry(new Rect(-26,join,52,39)));
            Art.Tile(d,1,0,0,0,50);
            d.Pop();
            d.PushClip(new RectangleGeometry(new Rect(-26,-26,52,26.17+join)));
            Slash(d,Night,3.75,0,join,.01,join-3.5);
            Slash(d,Gold,2.32,0,join,.01,join-3.22);
            d.PushTransform(new ScaleTransform(opening,1));
            Art.Tile(d,1,0,0,0,50);
            d.Pop();d.Pop();
        }
        static void Emblem(DrawingContext d,int i,bool highlights,double p)
        {
            var a=Tau*p;
            var side=Art.WidthAt(i,0,50.59,50.74);
            double angle=i switch{
                0=>4.92*Sin(a*2+.14),
                1=>2.7*Sin(2*a-.22),
                2=>-4.09*Cos(2*a)+.89*Sin(4*a),
                _=>-5.4*Sin(a+.81)+.8*Cos(3*a)};
            double shift=i switch{
                0=>.83*Cos(4*a),1=>.72*Cos(2*a+.33),2=>.88*Sin(2*a+.5),_=>.7*Cos(2*a+.55)};
            At(d,0,-.33,0,side/50);
            At(d,0,shift,angle);
            var t=Frac(p+.035);
            if(i==1)WindupHead(d,Sqrt(.035+.965*Pow(Cos(Tau*Ease((t-.20)/.65)),2)));
            else Art.Tile(d,i,0,0,0,50);
            if(highlights)switch(i)
            {
                case 0: Gleam(d,4.32,-22.21,Bump(p,.265,.087),3.28,-9);break;
                case 1: Gleam(d,-6.77,-22.69,Bump(p,.13,.08),3.11,4);break;
                case 2: Gleam(d,.31,-14.79,Bump(p,.719,.111),3.54,-4);break;
                case 3: Gleam(d,20.46,-9.97,Bump(p,.648,.096),3.51,7);
                        Gleam(d,-21.74,-7.87,Bump(p,.172,.071),3.24,-7);break;
            }
            d.Pop();d.Pop();
        }

        // The grip and the bulb counterbalance at the club's centre of rotation.
        static void Toss(DrawingContext d,double p)
        {
            double t=Frac(2*p+.051);
            double q=Clamp((t-.14)/.686,0,1);
            double a=360*Ease(.73*q+.27*Ease(q))+6.8*Cos(Tau*t)-7;
            double lift=4*q*(1-q);
            double x=.49*Sin(Tau*(t-.25)),y=3.46-8.05*lift+1.12*Bump(t,.923,.12);
            At(d,x,y,a);
            Art.Tile(d,0,1,0,0,26.1,0,.512,.492);
            d.Pop();
            if(lift>.26){
                At(d,0,y,a-35);
                d.PushOpacity(.92*Ease((lift-.26)*1.6));
                Curve(d,"M-4 -14.7 Q1.16 -16.09 5.2 -13.14",null,White,1.41);
                Curve(d,"M-5 13.91 Q-2.36 15.6 .31 15.8",null,Gold,1.37);
                d.Pop();d.Pop();
            }else Gleam(d,2.78,y-9.23,Bump(t,.049,.075),3.13,11);
        }
        static readonly Brush Ground=Ink("#5305172A");
        static void Shadow(DrawingContext d,double x,double y,double r,double h=1.28)
            =>d.DrawEllipse(Ground,null,new Point(x,y),r,h);
        static void Step(DrawingContext d,double p)
        {
            double t=Frac(p+.17);
            double q=Clamp((t-.08)/.396,0,1);
            double lift=4*q*(1-q),stamp=Bump(t,.498,.067)+.68*Bump(t,.769,.054);
            double a=-14*Sin(Tau*q)-10.8*Bump(t,.659,.105);
            Shadow(d,0,13.82,10.9-4.49*lift);
            At(d,.17,1.13-6.97*lift+1.37*stamp,a);
            d.PushTransform(new ScaleTransform(1+stamp*.046,1-.128*stamp));
            Art.Tile(d,0,2,0,0,28.45);d.Pop();d.Pop();
            foreach(var pulse in new[]{.468,.744}){
                double g=(t-pulse)/.175;
                if(g<=0||g>=1)continue;
                for(int z=-1;z<=1;z+=2){
                    double s=Sin(PI*g);
                    Slash(d,Glint,1.87*s,z*(10.8+g*2),12.94-g*1.4,z*(11.4+g*3.54),12.97-4.43*g);
                }
            }
        }
        static readonly Geometry FivePoint=Geometry.Parse("M0 -1 L.282 -.34 .982 -.291 .44 .177 .59 .88 0 .511 -.59 .88 -.44 .177 -.982 -.291 -.282 -.34Z");
        static void JuggleBall(DrawingContext d,int j,double x,double y,double spin)
        {
            if(j==0){Art.Tile(d,0,3,x,y,11.52,spin*.36);return;}
            At(d,x,y);
            var sky=j==1;
            d.DrawEllipse(sky?Ink("#0E92FF"):Gold,Line(Night,1.01),new Point(0,0),5.18,5.18);
            Curve(d,"M-4.13 2.17 C-1.17 4.72 4.13 2.18 4.06 -2.21 A4.52 4.52 0 0 1 -4.13 2.17Z",sky?Ink("#054DB9"):Ink("#F79510"));
            At(d,.13,0,spin*.36,3.4);d.DrawGeometry(sky?White:Red,null,FivePoint);d.Pop();
            Slash(d,White,1.41,-3.38,-1.87,-2.44,-3.02);
            d.Pop();
        }
        static void Cascade(DrawingContext d,double p)
        {
            // Three balls offset by one third of the cycle. The crossings of the
            // vertical figure eight happen at different instants, even at 1x.
            for(int j=0;j<3;j++)
            {
                double t=Tau*Frac(p-Cover+j/3d);
                double x=10.35*Sin(2*t);
                double y=-13.14*Cos(t)+.46*Cos(2*t);
                JuggleBall(d,j,x,y,89*Sin(t));
            }
        }
        static void Juggle(DrawingContext d,int row,double p)
        {
            if(row==0)Toss(d,p);
            else if(row==1)Step(d,p);
            else Cascade(d,p);
        }

        static void Jingle(DrawingContext d,double p)
        {
            double t=Frac(2*p+.066);
            double intensity=1-.51*Sin(PI*t)*Sin(PI*t);
            double swing=Sin(2*Tau*t)*intensity;
            At(d,0,-6.53,16.59*swing);
            Art.Tile(d,3,1,0,0,26.18,0,.5,.232);d.Pop();
            foreach(int j in new[]{-1,1}){
                double s=Max(0,(j*swing-.38)/.62);
                if(s<.01)continue;
                At(d,0,0);
                d.PushTransform(new ScaleTransform(j,1));
                d.PushOpacity(s);
                Curve(d,"M10.7 10.57 Q12.08 9.36 12.44 7.31 M11.44 13.24 Q14.53 10.85 14.8 8.32",null,White,1.43);
                d.Pop();d.Pop();d.Pop();
            }
        }
        static void Spool(DrawingContext d,double p)
        {
            double phase=Tau*p;
            double x=-.44+4.26*Sin(2*phase+.66),y=-1.56+.33*Cos(4*phase);
            // The loose strand uncoils along the ground under the rolling ball.
            var g=new StreamGeometry();
            using(var c=g.Open()){
                c.BeginFigure(new Point(-14.35,12.87+.98*Cos(2*phase)),false,false);
                c.BezierTo(new Point(-9.57,13.8),new Point(-6.83,8.33-1.46*Cos(2*phase)),new Point(-4.14,11.91),true,true);
                c.BezierTo(new Point(-1.28,16.16),new Point(3.26,13.75),new Point(2.21,11.8),true,true);
                c.BezierTo(new Point(.37,8.48),new Point(-3.36+x*.89,11.52),new Point(x,y+9.26),true,true);
            }
            Shadow(d,x,10.4,9.4);
            d.DrawGeometry(null,Line(Night,3.22),g);
            d.DrawGeometry(null,Line(Ink("#FF549F"),1.51),g);
            Art.Tile(d,3,2,x,y,22.27,180*x/(PI*10.83));
            Gleam(d,x-6.75,y-6.24,Bump(p,.718,.092),2.45);
        }
        static void Nightlight(DrawingContext d,double p)
        {
            var u=Tau*p;
            At(d,-.73,1.3*Sin(u),6.66*Cos(u+.23));
            Art.Tile(d,3,3,0,0,29.76);
            double a=1.46+1.31*Sin(2*u+.7);
            Star(d,4.44,.11,a+1.39,White,4*Sin(u));
            Star(d,10.68,1.54,3.61-a,Light,-11);
            d.Pop();
            Gleam(d,-12.11,-10.15,Bump(p,.688,.152),2.93,11);
        }
        static void NightCat(DrawingContext d,int row,double p)
        {
            if(row==0)Jingle(d,p);
            else if(row==1)Spool(d,p);
            else Nightlight(d,p);
        }
    }
}
