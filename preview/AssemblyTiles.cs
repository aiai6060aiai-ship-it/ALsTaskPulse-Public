// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // One material grid. Vertex (u,v) starts at (42u,84v) on the handle
    // and finishes at (300u,Hv) on the panel, relative to the same dock.
    // There is no emitter, lifetime or second set of tiles on the return.
    private sealed class AssemblyTiles
    {
        private readonly Glide f;
        private readonly int mode,cols,rows;
        private readonly double w,h,t,dx,dy,bend;
        private readonly Point logo,live,done;
        public Point Logo=>MapLocal(logo);
        public Point Live=>MapLocal(live);
        public Point Done=>MapLocal(done);

        public AssemblyTiles(Glide frame,int skin)
        {
            f=frame;mode=f.Mode;w=f.W;h=f.H;t=f.T;
            (cols,rows)=mode switch
            {
                Catalog.PixelWave=>(18,24),Catalog.PixelRain=>(16,21),
                Catalog.PixelFlip=>(11,15),_=>(19,25)
            };
            dx=w/cols;dy=h/rows;
            bend=Smooth(.031,.413,t)*(1-Smooth(.381,.689,t));
            double seat=Smooth(.02,.481,t),z=f.Zoom;
            logo=new(21+9*t,19+10*t);
            live=new(Blend(21,RestingBadge(skin,false)*z,seat),
                Blend(43,h-(f.NativeHeight-79)*z,seat));
            done=new(Blend(21,RestingBadge(skin,true)*z,seat),
                h-Blend(17.5,77.5*z,seat));
        }

        private Point MapLocal(Point at)=>Map(f.Left?at.X/w:1-at.X/w,at.Y/h);
        private Point Map(double u,double v)
        {
            double x=u*w,y=v*h;
            if(bend>0)
            {
                switch(mode)
                {
                    case Catalog.PixelWave:
                        double crest=.54*Math.Sin(6.4*v-.4-1.7*t)+.82*(1-2*v);
                        x+=bend*(w*.243)*crest*u;
                        y+=bend*h*.049*Math.Sin(4.55*u+1.96*v-2.8*t)*u;
                        break;
                    case Catalog.PixelRain:
                        double arc=.73+.08*Math.Sin(8.95*u-.4);
                        y-=bend*h*arc*(.144+.05*v);
                        x+=bend*w*.051*Math.Sin(Math.PI*u)*(1.32-v);
                        break;
                    case Catalog.PixelFlip:
                        x+=bend*w*.092*u*Math.Sin(5.8*v+1.25*t);
                        y+=bend*h*.046*Math.Sin(4.2*u-3.7*t)*u;
                        break;
                    default:
                        double a=2*u-1,b=2*v-1,r=Math.Sqrt(a*a+b*b);
                        double angle=Math.Atan2(b,a);
                        double turn=bend*(2.22-1.55*r);
                        double lobe=Math.Cos(3*angle+5.2*r);
                        double radius=r*(1-bend*(.219*Math.Pow(Math.Sin(2*angle),2)+.026+.055*lobe));
                        var (sn,cs)=Math.SinCos(angle+turn);
                        x=w*.5*(1+radius*cs);y=h*.5*(1+radius*sn);
                        break;
                }
            }
            return new(f.Left?x:w-x,y);
        }

        // A tile opens a gap after leaving its neighbours. The same scalar
        // closes the gap and drains the colour into the real skin at landing.
        private (double free,double phase,double shade) Phase(double u,double v,double noise,bool odd)
        {
            double sweep,launch,dock,shade;
            switch(mode)
            {
                case Catalog.PixelWave:
                    sweep=.48*u+.48*v+.088*Math.Sin(v*6.3-1.46*u)+.086*(noise-.5);
                    launch=.006+.068*(1-u)+.018*v;
                    dock=.45+.512*sweep;
                    shade=.27+.48*noise+.23*Math.Cos(14*sweep-11*t);
                    break;
                case Catalog.PixelRain:
                    double stream=.5+.27*Math.Sin(21*u)+.23*Math.Cos(37*u);
                    sweep=.51*(1-v)+.312*stream+.17*u;
                    launch=.006+.062*(1-u)+.023*stream;
                    dock=.484+.475*sweep;
                    shade=.20+.48*noise+.24*stream+.12*Math.Cos(11*v-19*t);
                    break;
                case Catalog.PixelFlip:
                    sweep=.546*u+.254*v+(odd?.16:0)+.035*noise;
                    launch=.005+.056*(1-u)+(odd?.035:0);
                    dock=.479+.478*sweep;
                    shade=.15+.52*noise+(odd?.26:0);
                    break;
                default:
                    double a=2*u-1,b=2*v-1,r=Math.Sqrt(a*a+b*b);
                    double arm=.5+.5*Math.Cos(3*Math.Atan2(b,a)+5.2*r);
                    sweep=Math.Clamp(.527*r+.254*arm,0,1);
                    launch=.005+.043*(1-u)+.046*arm;
                    dock=.57+.397*sweep;
                    shade=.067+.38*noise+.54*arm;
                    break;
            }
            double open=Smooth(launch,launch+.112+.061*(1-u),t);
            double land=Smooth(dock-.224,dock+.032,t);
            double phase=Smooth(launch+.127*(1-u)+(odd?.065:0),Math.Max(launch+.31,dock),t);
            return (open*(1-land),phase,Math.Clamp(shade,0,1));
        }

        // Interpolate a small cache of palette ramps once. All shading is on
        // the individual cells, so changing the background never fills gaps.
        private static readonly Brush[][][] Ramps=[
            MakeRamp("#C7F2FF","#6DC3FF","#5186FC","#6356DA"),
            MakeRamp("#C1F9ED","#57E8C8","#20BCB9","#267CB0"),
            MakeRamp("#FFF4C8","#FFDA89","#F8A449","#D56D34"),
            MakeRamp("#EEDEFF","#C1AEFF","#A17CFF","#6555DC")
        ];
        private static Brush[][] MakeRamp(params string[] stops)
        {
            var colors=stops.Select(Ink.Color).ToArray();
            Color TintAt(double q,byte alpha)
            {
                q=3*Math.Clamp(q,0,1);
                int i=Math.Min(2,(int)q);
                var from=colors[i];var to=colors[i+1];
                byte Lerp(byte a,byte b)=>(byte)Math.Round(Blend(a,b,q-i));
                return System.Windows.Media.Color.FromArgb(alpha,Lerp(from.R,to.R),
                    Lerp(from.G,to.G),Lerp(from.B,to.B));
            }
            var ramp=new Brush[32][];
            for(int j=0;j<32;j++)
            {
                ramp[j]=new Brush[33];
                double q=j/31d;
                for(int k=0;k<=32;k++)
                {
                    byte a=(byte)Math.Round(255*k/32d);
                    var b=new LinearGradientBrush(TintAt(q-.145,a),TintAt(q+.106,a),59);
                    b.Freeze();ramp[j][k]=b;
                }
            }
            return ramp;
        }

        private static double Seed(int i,int j)
        {
            long n=17+187*i+491*j+29*i*j;
            return ((n*n*13+37*n)%1051)/1051d;
        }

        // The icon and each counter travel with their local patch of tiles.
        // Their cells keep contact; there are no independent white carriers.
        private double Clearance(Point q)
        {
            double band=Math.Min(dx,dy)*.55;
            double a=(q-logo).Length-(10.5+4*t)-band;
            double b=(q-live).Length-7-band;
            double c=(q-done).Length-7-band;
            return Smooth(-2,Math.Max(4,1.28*band),Math.Min(a,Math.Min(b,c)));
        }

        public (Geometry mask,DrawingGroup? ink) Form()
        {
            if(t<=0||t>=1)
                return (new RectangleGeometry(new Rect(-.5,-.5,w+1,h+1)),null);
            var shape=new StreamGeometry{FillRule=FillRule.Nonzero};
            var ink=new DrawingGroup();
            var nodes=new Point[rows+1,cols+1];
            for(int j=0;j<=rows;j++)
                for(int i=0;i<=cols;i++)nodes[j,i]=Map((double)i/cols,(double)j/rows);
            using(var g=shape.Open())
            using(var d=ink.Open())
            {
                for(int j=0;j<rows;j++)
                for(int i=0;i<cols;i++)
                {
                    double u=(i+.5)/cols,v=(j+.5)/rows;
                    double noise=Seed(i,j);
                    bool odd=((i+j)&1)==1;
                    var (free,phase,shade)=Phase(u,v,noise,odd);
                    double room=Clearance(new((f.Left?u:1-u)*w,v*h));
                    free*=room;
                    Point center=Map(u,v);
                    double unit=Math.Min(dx,dy);
                    double x=center.X,y=center.Y;
                    double sx=1,sy=1,lean=0;
                    if(mode==Catalog.PixelWave)
                    {
                        x+=f.Hand*free*unit*(.74*noise+.53*Math.Sin(10*v+1.9*u));
                        y+=free*unit*(.62*(Seed(j+9,i)-.5)+.58*Math.Cos(6*u-4.2*v));
                    }
                    else if(mode==Catalog.PixelRain)
                    {
                        double column=Seed(i,77);
                        double drop=1-Smooth(.30+.147*column,.697+.111*column,t);
                        y-=free*unit*(.16+3.81*column+.88*noise)*drop;
                        x+=f.Hand*free*unit*.21*Math.Sin(11*u);
                        sy+=free*.091*drop;
                    }
                    else if(mode==Catalog.PixelFlip)
                    {
                        var (sn,cs)=Math.SinCos(phase*Math.PI);
                        double lift=1-room*(1-Math.Abs(cs));
                        if(odd)sy=lift;else sx=lift;
                        lean=sn*.15*room;
                        shade=Math.Clamp(shade+.17*sn-.20*phase,0,1);
                    }
                    else
                    {
                        double aa=2*u-1,bb=2*v-1;
                        double r=Math.Sqrt(aa*aa+bb*bb);
                        double angle=Math.Atan2(bb,aa);
                        double gather=Math.Sin(3*angle+5.2*r)*free*unit*.78;
                        x-=f.Hand*gather*Math.Sin(angle);y+=gather*Math.Cos(angle);
                    }
                    double gap=mode switch
                    {
                        Catalog.PixelFlip=>.12+.055*noise,
                        Catalog.PixelRain=>.157+.195*noise,
                        Catalog.PixelSwirl=>.126+.31*shade,
                        _=>.175+.225*noise
                    };
                    double size=unit*(1-gap);
                    // Detached squares stay rigid in flight. Only their centres
                    // travel along the curved paths; weld the corners at rest.
                    double rigid=free+(1-free)*bend*Smooth(.027,.459,free);
                    double shrink=rigid>0?free/rigid:0;
                    double tw=Blend(dx,size,shrink),th=Blend(dy,size,shrink);
                    Point Vertex(int xx,int yy)
                    {
                        var origin=nodes[j+yy,i+xx];
                        double a=xx*2-1,b=yy*2-1;
                        double depth=1/(1+lean*(odd?b:a));
                        Point end=new(x+f.Hand*a*tw*.5*sx*depth,y+b*th*.5*sy*depth);
                        return origin+(end-origin)*rigid;
                    }
                    Point tl=Vertex(0,0),tr=Vertex(1,0),br=Vertex(1,1),bl=Vertex(0,1);
                    Quad(g,tl,tr,br,bl);
                    if(free<.012)continue;
                    var tile=new StreamGeometry();
                    using(var path=tile.Open())Quad(path,tl,tr,br,bl);
                    tile.Freeze();
                    var pigment=Ramps[mode-Catalog.PixelWave][(int)Math.Round(31*shade)][(int)Math.Round(32*free)];
                    d.DrawGeometry(pigment,null,tile);
                    if(mode==Catalog.PixelFlip&&lean>.009)
                    {
                        d.Alpha(free*lean/.15);
                        d.DrawLine(Edge("#BD90482B",1.5),tl,odd?tr:bl);
                        d.Pop();
                    }
                }
            }
            shape.Freeze();ink.Freeze();return (shape,ink);
        }

        private static void Quad(StreamGeometryContext g,Point a,Point b,Point c,Point d)
        {
            g.BeginFigure(a,true,true);
            g.LineTo(b,false,false);g.LineTo(c,false,false);g.LineTo(d,false,false);
        }

        public Brush Letters()
        {
            double q=(t-.584)/.282,soft=.432;
            GradientBrush result;
            if(mode==Catalog.PixelSwirl)
                result=new RadialGradientBrush{RadiusX=.707,RadiusY=.707};
            else
            {
                Point start=new(f.Left?0:1,0),end=new(f.Left?1:0,1);
                if(mode==Catalog.PixelRain){start=new(0,1);end=new(0,0);}
                result=new LinearGradientBrush{StartPoint=start,EndPoint=end};
            }
            result.GradientStops.Add(new(Colors.Black,q-soft));
            result.GradientStops.Add(new(Colors.Transparent,q));
            result.Freeze();return result;
        }
    }
}
