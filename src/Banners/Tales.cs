// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // 36 · 赤蜡蜂后 / 蓝蜡远航 / 金球蛙王 / 月夜蝠爵
    private static class Tales
    {
        static readonly Atlas Art=new(36);
        internal static void Draw(DrawingContext d,int i,int slot,double p)
        {
            if(slot<2){Emblem(d,i,slot==HeaderSlot,p);return;}
            if(slot==5){Shield(d,i);return;}
            switch(i)
            {
                case 0: Apiary(d,slot-2,p);break;
                case 1: Voyage(d,slot-2,p);break;
                case 2: Frog(d,slot-2,p);break;
                case 3: Count(d,slot-2,p);break;
            }
        }
        static void Shield(DrawingContext d,int i)=>Art.Tile(d,4,i,0,-1.43,Art.WidthAt(4,i,32.4,33.76));


        static void Belfry(DrawingContext d,double p)
        {
            double glow=Pow(.5+.5*Sin(Tau*p*2+.28),1.32);
            Art.Tile(d,3,1,-.82,-.34,32.67);
            // Pin the amber glow to the lancet windows and let the stones stay cool.
            var lamp=new RadialGradientBrush(Hex("#FFFFFDD3"),Hex("#00FFCA17"));
            d.PushOpacity(.26+.74*glow);
            d.DrawEllipse(lamp,null,new Point(.98,5.84),5.33,6.75);
            d.Pop();
            for(int i=0;i<3;i++){
                double t=Frac(p+.286*i);
                double x=i==0?-11.83:(i==1?11.73:8.87);
                double size=1.77*Sin(Tau*t)+1.72;
                Star(d,x,(i==0?1.31:i==1?-3.87:-10.17)-1.99*Sin(Tau*t),size,i==0?White:Light,4.1*Cos(Tau*t));
            }
            Gleam(d,-8.34,-10.98,Bump(p,.124,.14),2.76,8);
        }
        static void NightKey(DrawingContext d,double p)
        {
            double t=Frac(p+.115);
            // Rotate in the lock, pause, then swing back with a small overshoot.
            double turn=Ease((t-.316)/.163)-Ease((t-.669)/.184);
            double a=60*turn+6.38*Sin(Tau*t*2)+3.3*Bump(t,.5,.061);
            At(d,-.11,-.17+1.68*Cos(Tau*t*2),a);
            Art.Tile(d,3,2,0,0,26.33);
            Gleam(d,2.36,-7.96,Bump(t,.197,.097),3.9,-9);
            d.Pop();
            var click=Bump(t,.552,.102);
            Rays(d,6.76,-6.21,15.17,click,2.21);
            for(int i=0;i<2;i++){
                double q=Frac(t+.51*i);
                Star(d,-9.84+19.78*q,9.79+2.54*Sin(Tau*q),2.16*Bump(q,.52,.301),Glint);
            }
        }
        static void LittleCount(DrawingContext d,double p)
        {
            double beat=p*Tau*5,soar=Sin(beat),bank=5.37*Sin(Tau*p);
            double y=2.91*Sin(2*Tau*p-.48)+.93*Cos(beat+.2);
            At(d,0,y,bank);
            // Pivot each membrane at the shoulder. Fold the span on the upstroke.
            for(int i=-1;i<=1;i+=2){
                d.PushTransform(new ScaleTransform(i,1));
                At(d,-4.84,1.86,-26+33*soar);
                d.PushTransform(new ScaleTransform(1-.132*Max(0,Sin(beat+.27)),1));
                Art.Tile(d,3,3,0,0,10.21,0,.92,.832);
                d.Pop();d.Pop();d.Pop();
            }
            Art.Tile(d,3,0,0,-.25,19.14);
            d.Pop();
            for(int i=-1;i<=1;i+=2){
                double t=Frac(2*p+.214*i);
                Star(d,i*(7.06+4.42*t),5.65+10.46*t,2.53*Bump(t,.406,.296),Light,27*t);
            }
        }
        static void Count(DrawingContext d,int row,double p)
        {
            if(row==0)Belfry(d,p);
            else if(row==1)NightKey(d,p);
            else LittleCount(d,p);
        }

        static void Emblem(DrawingContext d,int i,bool highlights,double p)
        {
            double a=Tau*p;
            double size=Art.WidthAt(i,0,50.34,50.46);
            double angle=i switch {
                0=>2.24*Sin(a*3),
                1=>3.65*Sin(2*a-.43),
                2=>3.8*Sin(a+.27)-1.54*Sin(2*a+.22),
                _=>-4.17*Cos(a-.53)+1.23*Sin(3*a)};
            double shift=i switch {
                0=>.69*Cos(3*a),1=>.86*Sin(a*2-.94),
                2=>-.88*Cos(2*a+.21),_=>1.16*Cos(2*a+.25)};
            At(d,0,-.6,0,size/50);
            At(d,0,shift,angle);
            Art.Tile(d,i,0,0,0,50);
            if(highlights)switch(i) {
                case 0:
                    Gleam(d,-12,-19.21,Bump(p,.31,.11),3.79,-11);
                    Gleam(d,-.18,-15.78,Bump(p,.704,.071),3.14,4);break;
                case 1:
                    Gleam(d,-12.04,-19.11,Bump(p,.468,.107),3.68,-8);
                    Gleam(d,7.22,3.78,Bump(p,.804,.091),3.08,13);break;
                case 2:
                    Gleam(d,.78,-20.94,Bump(p,.689,.081),3.98,-11);
                    Gleam(d,3.47,18.44,Bump(p,.258,.088),2.71,9);break;
                case 3:
                    Gleam(d,2.1,17.56,Bump(p,.576,.126),3.14,7);break;
            }
            d.Pop();d.Pop();
        }

        static readonly Brush Pool=Shade("#41EEFF","#1480D2",84);
        static void Ripples(DrawingContext d,double y,double q,double r)
        {
            double spread=(.78-.17*Cos(q*Tau))*r;
            At(d,0,y);
            d.PushTransform(new ScaleTransform(spread/13.12,1));
            Curve(d,"M-13.07 .29 C-12.33 -2.31 -8.46 -2.36 -4.13 -2.14 Q.05 -3.81 4.97 -2.36 Q11.26 -2.32 13.1 -.35 C14.84 2.16 7.85 3.31 1.46 3.05 Q-7.98 4.43 -13.07 .29Z",Pool,Night,.9);
            Curve(d,"M-10.86 -.37 Q-8.76 -1.56 -5.34 -1.41 M-4.01 1.51 Q3.28 2.69 8.89 .33",null,White,1.14);
            d.Pop();
            double s=.63+.38*Sin(q*Tau);
            Slash(d,White,.83,-7.93,4.01,-6.59+2.59*s,4.01);
            Slash(d,Pool,.96,4.56,4.02,5.41+3.09*s,4.02);
            d.Pop();
        }
        static void Splash(DrawingContext d,double ground,double t)
        {
            if(t<=0||t>.314)return;
            double q=t/.314;
            for(int k=0;k<4;k++){
                double s=(k%2==0?1:-1),u=k<2?q:Clamp((q-.097)*1.31,0,1),air=4*u*(1-u);
                if(air<.048)continue;
                At(d,(6.63+(k<2?7.32:5.67)*u)*s,ground-(k<2?11.43:6.82)*air,28*s,air*(k<2?.96:.76));
                Curve(d,"M0 -3.6 Q-1.93 -1.13 -1.84 .78 C-1.84 3.46 1.84 3.46 1.84 .78 Q1.93 -1.13 0 -3.6Z",Pool,Night,.89);
                Slash(d,White,.81,-.56,-.3,-.74,.68);
                d.Pop();
            }
        }
        static void LostBall(DrawingContext d,double p)
        {
            double t=Frac(2*p+.307);
            double air=Clamp((t-.128)/.74,0,1);
            double arc=4*air*(1-air);
            double depth=Bump(t,.992,.118);
            double cy=6.54+4.56*depth-15.38*arc;
            double y=11.09;
            Ripples(d,y,Frac(t+.118),14.8);
            d.PushClip(new RectangleGeometry(new Rect(-15,-22,30,33.52)));
            Art.Tile(d,2,1,.75*Sin(Tau*t),cy,20.68,9*Sin(Tau*t));
            d.Pop();
            Curve(d,"M-10.41 10.99 Q-3.14 13.9 10.83 11.19",null,Glint,1.17);
            Gleam(d,-4.84,cy-6.26,Bump(t,.411,.12),3.42,-6);
            Splash(d,10.42,Frac(t+.128));
        }
        static void Lotus(DrawingContext d,double p)
        {
            double t=Frac(p+.327);
            double up=Ease((t-.134)/.117)-Ease((t-.611)/.132);
            double bob=1.04*Sin(Tau*p*2);
            double baseY=1.32+3.83*up+bob;
            Ripples(d,baseY+8.53,Frac(p*2+.31),15.12);
            // The pond hides the frog's body while the crown peeks over the flower.
            At(d,0,baseY);
            d.PushClip(new RectangleGeometry(new Rect(-14,-27,28,26)));
            Art.Tile(d,2,3,-4.07+.64*Sin(Tau*p),10.36-20.07*up,18.71,-4.34*Sin(2*Tau*p));
            d.Pop();
            Art.Tile(d,2,2,.49,-.61,28.19,5.27*Sin(Tau*p+.47));
            d.Pop();
            Gleam(d,5.86,baseY-6.39,Bump(p,.734,.112),3.88,13);
        }
        static void Hop(DrawingContext d,double p)
        {
            double t=Frac(p*2+.219),q=Clamp((t-.164)/.61,0,1);
            double h=4*q*(1-q);
            double fast=Bump(t,.79,.1)+.67*Bump(t,.106,.065);
            Ripples(d,14.14,.5+.44*Cos(Tau*t),14.36);
            At(d,.96*Sin(Tau*t),1.13-8.47*h+1.45*fast,4.31*Sin(Tau*t));
            d.PushTransform(new ScaleTransform(1+.07*fast,1-.145*fast));
            Art.Tile(d,2,3,0,0,25.79);
            Gleam(d,-2.96,4.34,Bump(t,.282,.154),3.84,4);
            d.Pop();d.Pop();
            Splash(d,14.13,Frac(t-.746));
        }
        static void Frog(DrawingContext d,int row,double p)
        {
            if(row==0)LostBall(d,p);
            else if(row==1)Lotus(d,p);
            else Hop(d,p);
        }

        static void Worker(DrawingContext d,double x,double y,double a,double flap,double scale=1)
        {
            At(d,x,y,a,scale);
            // A hind wing and forewing pivot independently about the thorax.
            for(int i=0;i<2;i++){
                At(d,i==0?-1.04:.17,-1.17,(i==0?-19:21)+(i==0?15:28)*flap);
                d.DrawEllipse(i==0?Sky:Steel,Line(Night,.87),new Point(0,-2.12),1.65,2.82);
                d.Pop();
            }
            Curve(d,"M2.35 -.24 L5.72 .12 2.66 1.14Z",Night,Night,.81);
            d.DrawEllipse(Honey,Line(Night,1.04),new Point(.41,.25),3.98,2.88);
            Curve(d,"M.25 -2.43 Q-.83 .29 .15 2.92 L1.86 2.76 Q1.01 .27 1.95 -2.24Z",Night);
            d.DrawEllipse(Night,null,new Point(-2.97,.22),2.37,2.37);
            d.DrawEllipse(White,null,new Point(-3.85,-.41),.62,.67);
            d.Pop();
        }
        static void Blossom(DrawingContext d,double p)
        {
            double a=p*Tau,sway=5.93*Sin(a*2-.46),land=Bump(p,.472,.213);
            At(d,-1.83,5.89+land*1.31,sway);
            Art.Tile(d,0,1,0,0,24.82);d.Pop();
            double x=5.12+3.99*Cos(a+.34),y=-10.37+2.0*Sin(a*3)+land*9.52;
            Worker(d,x,y,-11+14*Cos(a+.82),Sin(16*a),1.08);
            Gleam(d,-8.22,1.76,Bump(p,.748,.098),3.25,3);
        }
        static void Drizzle(DrawingContext d,double p)
        {
            double t=Frac(p*2+.264),release=.518;
            double r=Clamp((t-release)/.251,0,1),grow=Ease(t/release);
            double a=4.67*Sin(Tau*(t-.23));
            const double h=27.61,join=7.21,ax=-8.62;
            At(d,.67,-4.36+.39*Sin(Tau*t),a);
            // Split at the narrow neck. Shorten residual honey after each drop.
            d.PushClip(new RectangleGeometry(new Rect(-18,-18,36,18+join+.08)));
            Art.Tile(d,0,2,0,0,h);d.Pop();
            double stretch=.31+.69*grow-.69*Ease((t-release)/.095);
            At(d,0,join);
            d.PushTransform(new ScaleTransform(1,stretch));
            d.PushClip(new RectangleGeometry(new Rect(-18,-.16,36,13)));
            Art.Tile(d,0,2,0,-join,h);
            d.Pop();d.Pop();d.Pop();d.Pop();
            double hit=Bump(t,.793,.117);
            d.DrawEllipse(Amber,Line(Night,.94),new Point(-8.13,15.17),5.44+hit*.86,1.92-.33*hit);
            Slash(d,Glint,.91,-11,14.78,-8.98,14.56);
            if(t>release&&r<1){
                At(d,ax+.23,6.07+8.57*r*r,0,1.0-.21*r);
                Curve(d,"M0 -3.41 C-.46 -1.66 -1.96 -.35 -1.96 .97 A1.96 1.96 0 0 0 1.96 .97 C1.96 -.35 .46 -1.66 0 -3.41Z",Honey,Night,.82);
                Slash(d,White,.85,-.92,.21,-.97,.87);
                d.Pop();
            }
            if(hit>.06){
                foreach(int m in new[]{-1,1})Gem(d,-8.36+m*5.46,14.41-3.22*hit,1.11*hit,Gold,.72*hit);
            }
            Gleam(d,10.86,-12.92,Bump(t,.144,.115),2.59,8);
        }
        static void Nectar(DrawingContext d,double p)
        {
            double a=Tau*p;
            At(d,.21,3.17-.98*Bump(p,.41,.096),2.68*Sin(2*a+.32));
            Art.Tile(d,0,3,0,0,26.56);
            Gleam(d,-4.77,-8.84,Bump(p,.39,.15),3.28,12);
            Gleam(d,4.52,-2.46,Bump(p,.861,.082),2.94,-5);
            d.Pop();
            // Honeycomb pieces spiral down into the jar, with their own highlights.
            for(int k=0;k<2;k++){
                double q=Frac(p+.21+.47*k);
                if(q>.44)continue;
                double f=q/.44,s=Pow(Sin(PI*f),.5);
                At(d,(k==1?1:-1)*(6.26-4.31*f),-16.95+11.43*f*f,31+f*83,s);
                Curve(d,"M0 -3.33 L2.89 -1.66 2.89 1.66 0 3.33 -2.89 1.66 -2.89 -1.66Z",Amber,Night,1);
                Slash(d,Light,.94,-1.91,-1.15,0,-2.34);d.Pop();
            }
        }
        static void Apiary(DrawingContext d,int row,double p)
        {
            if(row==0)Blossom(d,p);
            else if(row==1)Drizzle(d,p);
            else Nectar(d,p);
        }

        static void Navigate(DrawingContext d,double p)
        {
            var a=Tau*p;
            At(d,0,-.12+Cos(2*a)*.53,4.12*Sin(a-.24));
            Art.Tile(d,1,1,0,0,34.33);
            // The centre is below the sprite's midpoint because of the brass loop.
            At(d,.04,3.19);
            for(int j=0;j<4;j++){
                At(d,0,0,45+90*j);
                Slash(d,Ink("#96662F"),1.04,0,-8.22,0,-9.74);
                d.Pop();
            }
            double t=Frac(p+.757);
            double azimuth=34+360*Ease((t-.091)/.418);
            if(t>.509)azimuth+=47.8*Sin(Tau*4.16*(t-.509))*Exp(-8.3*(t-.509))*Ease((.986-t)/.123);
            At(d,0,0,azimuth);
            Curve(d,"M0 -9.57 L3.04 .14 L0 9.52 L-3.04 .14Z",Night,Night,.85);
            Curve(d,"M0 -8.58 L2.38 0 H-2.41Z",Scarlet);
            Curve(d,"M0 -8.58 L-2.41 0 H0Z",Ink("#FF5760"));
            Curve(d,"M0 8.51 L-2.41 0 H2.39Z",China);
            Curve(d,"M0 8.51 L-2.41 0 H0Z",Sky);
            Gem(d,0,0,1.68,Honey);
            d.Pop();d.Pop();
            Gleam(d,-10.11,-5.38,Bump(p,.317,.094),3.66,-9);
            d.Pop();
        }
        static void Caravel(DrawingContext d,double p)
        {
            var a=2*Tau*p;
            At(d,.56*Sin(a),-.98+1.31*Sin(a-.47),5.65*Cos(a+.35));
            Art.Tile(d,1,2,0,0,27.84);
            d.Pop();
            // Two parallax breakers travel in opposite phases across the hull.
            for(int j=0;j<2;j++){
                double x=1.42*Sin(a+PI*j);
                At(d,x,11.45+j*3.29+.87*Cos(a+PI*j),j==0?2.6:-2.6,j==0?1:.79);
                Curve(d,"M-14.23 .32 Q-10.63 -3.21 -6.81 -.53 Q-3.13 2.37 .43 -.43 Q3.85 -3.21 7.26 -.7 Q10.55 1.95 13.76 -.68 C10.31 3.22 5.18 2.59 1.08 2.96 Q-10.57 3.47 -14.23 .32Z",Sky,Night,.98);
                Curve(d,"M-13.57 .02 Q-10.63 -2.49 -6.81 -.13 Q-3.13 2.63 .43 -.16 Q3.85 -2.97 7.26 -.53 Q10.55 1.95 13.17 -.22",null,White,1.54);
                d.Pop();
            }
            double q=Frac(4*p+.278),shine=Sin(PI*q);
            if(shine>.09)Gem(d,13.31+1.81*q,10.34-3.89*shine,1.21*shine,Steel,.59*shine);
        }
        static void Doubloon(DrawingContext d,double x,double y,double phase,double r)
        {
            At(d,x,y,12+16*Sin(phase),r);
            double side=.34+.66*Abs(Cos(phase));
            d.DrawEllipse(Amber,Line(Night,.33),new Point(0,0),side,1);
            if(side>.38){
                d.DrawEllipse(Honey,Line(Ink("#C77706"),.13),new Point(-.034,0),side*.69,.71);
                Slash(d,White,.26,-.43*side,-.41,-.13*side,-.63);
            }
            d.Pop();
        }
        static void Treasure(DrawingContext d,double p)
        {
            Art.Tile(d,1,3,0,3.46+.54*Bump(p,.78,.07),27.01,1.7*Sin(2*Tau*p));
            for(int i=-1;i<=1;i++)
            {
                double t=Frac(2*p+.313-.138*i);
                if(t>.789)continue;
                double q=t/.789,air=4*q*(1-q);
                double size=Ease(q/.106)*Ease((1-q)/.121);
                Doubloon(d,i*(4.23+3.72*air)+1.67*Sin(q*PI*2),1.53-air*(18.17-Abs(i)*4.79),Tau*(q-.54)*1.01+.87*i,3.16*size);
            }
            Gleam(d,-10.23,-6.14,Bump(p,.717,.122),3.14,4);
            Gleam(d,9.06,.08,Bump(p,.136,.091),3.46,-13);
        }
        static void Voyage(DrawingContext d,int row,double p)
        {
            if(row==0)Navigate(d,p);
            else if(row==1)Caravel(d,p);
            else Treasure(d,p);
        }
    }
}
