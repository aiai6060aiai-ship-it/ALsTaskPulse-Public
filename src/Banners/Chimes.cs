// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static System.Math;

namespace ALsTaskPulse;

internal static partial class BannerArt
{
    // 37 · 赤蜡金钟 / 蓝蜡天鹅 / 橡果骑士 / 紫晶鼹鼠
    private static class Chimes
    {
        static readonly Atlas Art=new(37);
        internal static void Draw(DrawingContext d,int i,int slot,double p)
        {
            if(slot<2){Emblem(d,i,slot==HeaderSlot,p);return;}
            if(slot==5){Shield(d,i);return;}
            switch(i)
            {
                case 0: Bells(d,slot-2,p);break;
                case 1: Swan(d,slot-2,p);break;
                case 2: Oak(d,slot-2,p);break;
                case 3: Mine(d,slot-2,p);break;
            }
        }
        static void Shield(DrawingContext d,int i)=>Art.Tile(d,4,i,0,-1.43,Art.WidthAt(4,i,32.4,33.76));


        // Interlocked pinion, with highlights that stay fixed relative to the dial.
        static StreamGeometry Pinion(int teeth,double angle)
        {
            var shape=new StreamGeometry();
            using(var c=shape.Open()){
                Point Polar(double turn,double radius)=>new(radius*Sin(angle+Tau*turn/teeth),-radius*Cos(angle+Tau*turn/teeth));
                c.BeginFigure(Polar(-.5,5.52),true,true);
                for(int j=0;j<teeth;j++){
                    c.LineTo(Polar(j-.30,5.52),true,false);
                    c.LineTo(Polar(j-.186,7.57),true,false);
                    c.LineTo(Polar(j+.186,7.57),true,false);
                    c.LineTo(Polar(j+.30,5.52),true,false);
                }
            }
            shape.Freeze();return shape;
        }
        const double Strike=.821;
        static void Movement(DrawingContext d,double p)
        {
            double time=Frac(p-Strike);
            var a=360*(.82*time+.18*Ease((time-.148)/.674));
            Art.Tile(d,0,1,-4.21,-4.64,23.16,a);
            At(d,7.54,6.95);
            d.DrawGeometry(Steel,Line(Night,1.02),Pinion(6,(45-a*8/6)*PI/180));
            d.DrawEllipse(Sky,Line(Night,1.06),new Point(0,0),2.69,2.69);
            Slash(d,Glint,1.04,-1.36,-.94,-.64,-1.43);
            d.Pop();
            Gleam(d,-8.83,-11.67,Bump(p,.218,.089),3.67,-9);
        }
        static void Dial(DrawingContext d,double p)
        {
            double t=Frac(p-Strike);
            double run=Clamp((t-.131)/.855,0,1)*12;
            double tick=Floor(run)+Ease(Frac(run)/.594);
            Art.Tile(d,0,2,0,.51,28.51);
            At(d,0,.51);
            At(d,0,0,-58.9+3.4*Sin(Tau*t));
            Curve(d,"M-1.43 1.03 L-1.21 -4.5 -2.05 -4.63 0 -7.52 2.05 -4.63 1.21 -4.5 1.43 1.03Z",China,Night,.88);
            d.Pop();
            At(d,0,0,30*tick);
            Curve(d,"M-.68 2.53 L-1.17 -5.14 -1.88 -5.58 0 -9.26 1.88 -5.58 1.17 -5.14 .68 2.53Z",Scarlet,Night,.81);
            d.Pop();Gem(d,0,0,1.76,Honey,.91);
            d.Pop();
            Gleam(d,-8.41,-9.97,Bump(t,.052,.085),3.74,4);
        }
        static void Ring(DrawingContext d,double p)
        {
            double t=Frac(p-Strike);
            double gain=.21+.79*Bump(t,.19,.27);
            double swing=Sin(3*Tau*t)*gain;
            At(d,0,-6.55,19.84*swing);
            Art.Tile(d,0,3,0,0,25.09,0,.5,.24);
            d.Pop();
            foreach(var sign in new[]{-1,1}){
                double k=Clamp((-swing*sign-.2)/.63,0,1);
                if(k<.04)continue;
                d.PushOpacity(k);
                d.PushTransform(new ScaleTransform(sign,1));
                Curve(d,"M11.47 -7.47 Q13.65 -5.49 12.86 -2.16",null,White,1.46);
                Curve(d,"M13.74 -9.22 Q16.59 -5.45 15.16 -1.38",null,Gold,1.49);
                d.Pop();d.Pop();
            }
            Gleam(d,-3.49,-2.13,Bump(t,.36,.123),2.92,11);
        }
        static void Bells(DrawingContext d,int row,double p)
        {
            if(row==0)Movement(d,p);
            else if(row==1)Dial(d,p);
            else Ring(d,p);
        }

        static void Emblem(DrawingContext d,int i,bool highlights,double p)
        {
            double a=Tau*p;
            double size=Art.WidthAt(i,0,50.34,50.46);
            double angle=i switch {
                0=>3.71*Sin(a*3-.73),
                1=>2.7*Sin(a-.41)+.82*Sin(2*a),
                2=>3.8*Sin(a+.27)-1.54*Sin(2*a+.22),
                _=>-4.17*Cos(a-.53)+1.23*Sin(3*a)};
            double shift=i switch {
                0=>.69*Cos(3*a),1=>.86*Sin(a*2-.94),
                2=>-.88*Cos(2*a+.21),_=>.75*Cos(3*a+.25)};
            At(d,0,-.6,0,size/50);
            At(d,0,shift,angle);
            Art.Tile(d,i,0,0,0,50);
            // The lamp lens brightens with the portrait. The small star is independent.
            double glow=i==3?Bump(p,.163,.137)+.43*Bump(p,.321,.067):0;
            if(glow>.05){
                d.PushOpacity(glow*.75);
                d.DrawEllipse(Glint,null,new Point(7.16,-16.62),4.63,4.77);
                d.Pop();
            }
            if(highlights)switch(i) {
                case 0:
                    Gleam(d,-12,-19.21,Bump(p,.31,.11),3.79,-11);
                    Gleam(d,.81,-11.74,Bump(p,.704,.071),3.14,4);break;
                case 1:
                    Gleam(d,-12.04,-19.11,Bump(p,.468,.107),3.68,-8);
                    Gleam(d,7.22,3.78,Bump(p,.804,.091),3.08,13);break;
                case 2:
                    Gleam(d,-11.54,-19.38,Bump(p,.689,.081),3.98,-11);
                    Gleam(d,7.46,17.97,Bump(p,.258,.088),2.71,9);break;
                case 3:
                    Gleam(d,8.87,-17.93,glow,6.43,10);
                    Gleam(d,3.82,19.22,Bump(p,.576,.126),3.14,7);break;
            }
            d.Pop();d.Pop();
        }

        static void Pick(DrawingContext d,double p)
        {
            double q=Frac(2*p+.535);
            double force=Ease((q-.382)/.194)-Ease((q-.579)/.4);
            double swing=-.34-.66*Sin(q*PI*1.88)*Ease((1-q)/.31)+2.24*force;
            double a=swing*14.2;
            At(d,9.49,12.39+.65*Bump(q,.583,.073));
            Curve(d,"M-6.61 2.12 L-4.88 -1.07 -2.51 -1.49 -.82 -4.73 3.28 -3.52 5.84 .24 4.94 2.11Z",Steel,Night,1.32);
            Curve(d,"M-2.51 -1.49 L.6 -.39 1.23 1.53 -4.86 1.53Z",Ink("#7488AD"));
            Curve(d,"M-.82 -4.06 L2.56 -3.19 .31 -1.59 -1.94 -2.03Z",White);
            d.Pop();
            Art.Tile(d,3,1,-6.54,6.86,25.04,a,.15,.86);
            Gleam(d,1.92,-10.67,Bump(q,.307,.105),3.04,-6);
            double u=Frac(q-.546);
            if(u<.27){
                double k=Sin(PI*u/.27);
                Star(d,11.33,9.18,k*4.79,Honey,11+80*u);
                Rays(d,10.18,8.12,-22,k,3.95);
            }
        }
        static void Geode(DrawingContext d,double p)
        {
            double q=Frac(p+.601);
            double rise=Ease((q-.111)/.414)-Ease((q-.768)/.231);
            double lift=2.19*Bump(q,.504,.17);
            double sway=Sin(Tau*q);
            d.DrawEllipse(Ink("#341965"),null,new Point(0,12.77),12.02,1.9);
            Art.Tile(d,3,2,-4.12,11.76,14.46+2.31*sway,-31.24,.5,1);
            Art.Tile(d,3,2,4.07,11.82,17.95-1.72*sway,23.42,.5,1);
            double h=22.43+4.12*rise+lift;
            Art.Tile(d,3,2,0,13,h,3.07*sway,.5,1);
            Gleam(d,-3.49,13-.77*h,Bump(q,.636,.126),4.34,6);
            Gleam(d,9.41,-2.47,Bump(q,.251,.09),3.51,-12);
            Star(d,-10.37,-7.17,Bump(q,.522,.163)*3.27,Glint,10);
            Star(d,8.91,-11.08,Bump(q,.747,.164)*2.79,Gold,-9);
        }
        static void Cart(DrawingContext d,double p)
        {
            double track=Frac(p*10.0);
            for(int j=-1;j<=2;j++){
                double x=(j-track)*10.43;
                double size=Ease((16.13-Abs(x))/3.02);
                if(size<.09)continue;
                Slash(d,Night,3.05*size,x,12.11,x,14.78);
                Slash(d,Brass,1.76*size,x,12.11,x,14.78);
            }
            Slash(d,Night,3.26,-14.48,12.27,14.48,12.27);
            Slash(d,Steel,1.57,-14.51,11.96,14.51,11.96);
            double hop=Pow(Max(0,Sin(5*Tau*p+.41)),2);
            double dx=1.34*Sin(2*Tau*p);
            At(d,dx,-1.52-.82*hop,1.89*Cos(5*Tau*p));
            Art.Tile(d,3,3,0,0,27.74);
            for(int i=-1;i<=1;i+=2){
                At(d,6.27*i,8.31,p*1440+1.93*dx);
                d.DrawEllipse(null,Line(Night,.76),new Point(0,0),3.92,3.92);
                Slash(d,White,1.12,-1.77,-2.12,-.44,-2.92);
                Slash(d,Steel,.94,1.77,2.12,.44,2.92);
                Gem(d,0,0,1.57,Brass,.74);
                d.Pop();
            }
            Gleam(d,.43,-10.38,Bump(p,.529,.111),3.62,-11);
            Gleam(d,-8.66,-6.28,Bump(p,.832,.128),3.05,8);
            d.Pop();
            for(int j=0;j<2;j++){
                double t=Frac(5*p+j*.456);
                double s=Sin(PI*t);
                if(s>.05)Gem(d,-10.41-4.89*t,10.84-(3.41+j*2.32)*t,1.55*s,Steel,.83*s);
            }
        }
        static void Mine(DrawingContext d,int row,double p)
        {
            if(row==0)Pick(d,p);
            else if(row==1)Geode(d,p);
            else Cart(d,p);
        }

        static void Seed(DrawingContext d,double p)
        {
            double t=Frac(p+.286),q=Clamp((t-.159)/.632,0,1);
            double h=4*q*(1-q);
            double second=Clamp(Frac(t-.791)/.368,0,1);
            double y=2.21-9.86*h-3.21*4*second*(1-second);
            double rock=7.2*Sin(Tau*t)-6.49*h;
            d.DrawEllipse(Ink("#003E34"),null,new Point(.03,14.17),10.52-4.74*h,1.48-.51*h);
            At(d,.49+.74*Sin(Tau*t),y,rock);
            Art.Tile(d,2,1,0,0,25.82);
            Gleam(d,-7.61,1.33,Bump(t,.473,.119),3.41,7);
            d.Pop();
            double dust=Frac(t-.783);
            if(dust<.205){
                for(int k=-1;k<=1;k+=2){
                    double m=dust/.205,c=4*m*(1-m);
                    if(c<.028)continue;
                    Gem(d,-5.2+k*8.48*m,13.43-4.17*c,1.43*c,Brass,.57*c);
                    Gem(d,-5.16+k*5.81*m,13.43-2.46*c,.92*c,Amber,.41*c);
                }
            }
        }
        static void Seedling(DrawingContext d,double p)
        {
            double t=Frac(p+.481);
            double rise=Ease((t-.074)/.41)-Ease((t-.774)/.222);
            double spring=Bump(t,.447,.092);
            // The soil and cracked seed coat stay still. The stem is rooted in their opening.
            double scale=.63+.37*rise+.063*spring;
            d.PushClip(new RectangleGeometry(new Rect(-16,-22,32,25.26)));
            At(d,.46,3.27,3.91*Sin(Tau*t*2),scale);
            Art.Tile(d,2,2,-.46,-3.27,27.16);
            d.Pop();d.Pop();
            d.PushClip(new RectangleGeometry(new Rect(-16,3.16,32,13)));
            Art.Tile(d,2,2,0,0,27.16);
            d.Pop();
            double u=Frac(t+.103);
            if(u<.43){
                double q=u/.43,shine=Ease(q*6)*Ease((1-q)*8);
                if(shine>.05){
                    At(d,-7.31+1.38*q,-16.73+17.33*q*q,8,shine);
                    Curve(d,"M0 -3.37 Q-1.99 -.35 -1.99 .8 C-1.99 3.43 1.99 3.43 1.99 .8 Q1.99 -.35 0 -3.37Z",Sky,Night,.87);
                    Slash(d,White,.94,-.58,-.29,-.9,.67);
                    d.Pop();
                }
            }
            Gleam(d,9.71,-10.16,Bump(t,.575,.112),3.48,-8);
        }
        static void Orchard(DrawingContext d,double p)
        {
            double a=Tau*p;
            At(d,0,12.62,3.68*Cos(a)+1.11*Sin(a*3));
            Art.Tile(d,2,3,0,0,28.18,0,.5,1);
            Gleam(d,.41,-19.84,Bump(p,.447,.11),3.12,4);
            d.Pop();
            for(int i=-1;i<=1;i+=2){
                double t=Frac(p+(i>0?.279:.779));
                if(t>=.463)continue;
                double q=t/.463,fall=Clamp(q/.748,0,1),bounce=Clamp((q-.748)/.252,0,1);
                double k=Ease(q/.114)*Ease((1-q)/.12);
                if(k<.029)continue;
                double y=-1.12+14.29*fall*fall-3.94*(4*bounce*(1-bounce));
                Art.Tile(d,2,1,i*(8.17+4.43*q),y,6.75*k,i*(51+207*q));
            }
        }
        static void Oak(DrawingContext d,int row,double p)
        {
            if(row==0)Seed(d,p);
            else if(row==1)Seedling(d,p);
            else Orchard(d,p);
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
        static void Plume(DrawingContext d,double p)
        {
            double q=Frac(p+.537),s=Sin(q*Tau);
            double drift=Cos(q*Tau);
            double angle=14.86*s-4.72;
            double x=2.26*s, y=-2.36+4.12*drift;
            Ripples(d,12.85,Frac(q+.728),14.18);
            At(d,x,y,angle);
            Art.Tile(d,1,1,0,0,24.48);
            Gleam(d,4.2,-3.59,Bump(p,.123,.128),3.31,7);
            d.Pop();
            double r=Frac(q-.866);
            if(r<.3){
                double h=Sin(r/.3*PI);
                d.PushOpacity(h);
                d.DrawEllipse(null,Line(Glint,.92),new Point(-7.12,12.54),2.2+12.9*r,.73+2.97*r);
                d.Pop();
            }
        }
        static void Hatch(DrawingContext d,double p)
        {
            double t=Frac(p+.543),a=t*Tau;
            double shake=Bump(t,.318,.16)+Bump(t,.675,.158);
            At(d,0,10.87-1.23*shake,Sin(a*9)*5.29*shake);
            Art.Tile(d,1,2,0,-10.24,27.41);
            double length=Ease((t-.236)/.178)*.39+Ease((t-.54)/.131)*.61-Ease((t-.871)/.124);
            if(length>.005){
                d.PushClip(new RectangleGeometry(new Rect(-10,-23.23,20,2.7+15.47*length)));
                Curve(d,"M.41 -23.15 L-2.01 -19.38 .74 -17.86 -1.82 -15.19 2.13 -14.06 -.94 -10.69 .48 -9.4 -.62 -6.06 M.36 -12.17 L3.53 -10.71 4.42 -11.38",null,Night,1.38);
                d.Pop();
            }
            Gleam(d,-4.72,-19.81,Bump(p,.565,.094),3.18,-4);
            d.Pop();
            Rays(d,4.43,-11.83,31,Bump(t,.662,.114),3.58);
            Rays(d,-4.61,-11.42,-41,Bump(t,.357,.118),2.98);
        }
        static void Glide(DrawingContext d,double p)
        {
            var a=2*Tau*p;
            At(d,1.08*Sin(a/2),-1.62+1.26*Sin(a-.47),3.73*Cos(a+.35));
            Art.Tile(d,1,3,0,0,27.59);
            Gleam(d,-7.27,-11.78,Bump(p,.261,.11),3.51,10);
            d.Pop();
            // Two parallax breakers travel in opposite phases along the swan’s breast.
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
        static void Swan(DrawingContext d,int row,double p)
        {
            if(row==0)Plume(d,p);
            else if(row==1)Hatch(d,p);
            else Glide(d,p);
        }
    }
}
