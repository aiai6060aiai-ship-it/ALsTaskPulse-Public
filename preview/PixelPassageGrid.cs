// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // One lattice from the closed handle to the open sheet. The number,
    // order and identity of the cells do not depend on the direction of play.
    private readonly partial struct PassageGrid
    {
        private readonly int mode,nx,ny;
        private readonly double w,h,t,dx,dy,unit,hand,rise;
        private readonly bool row;
        public double Light=>Smooth(.043,.327,t)*(1-Smooth(.538,.891,t));

        public PassageGrid(int mode,double w,double h,double t,bool left,bool row=false)
        {
            this.mode=mode;this.w=w;this.h=h;this.t=t;this.row=row;
            hand=left?1:-1;
            (nx,ny)=mode switch
            {
                Catalog.PixelWing=>row?(30,6):(20,22),
                Catalog.PixelFrame=>row?(28,6):(18,18),
                Catalog.PixelBraid=>row?(32,6):(26,15),
                _=>row?(24,5):(13,16)
            };
            dx=w/nx;dy=h/ny;unit=Math.Min(dx,dy);
            rise=Smooth(.016,.367,t);
        }

        public (Geometry? mask,Drawing? pixels) Form()
        {
            if(t<=.016||t>=.912)return (null,null);
            var cut=new StreamGeometry{FillRule=FillRule.Nonzero};
            var art=new DrawingGroup();
            using(var g=cut.Open())
            using(var d=art.Open())
            {
                if(mode==Catalog.PixelRelief)Relief(d,g);
                else if(mode==Catalog.PixelBraid)Braid(d,g);
                else for(int j=0;j<ny;j++)
                    for(int i=0;i<nx;i++)
                    {
                        double u=2*(i+.5)/nx-1,v=2*(j+.5)/ny-1;
                        if(mode==Catalog.PixelWing)Wing(d,g,i,j,u,v);
                        else Ring(d,g,i,j,u,v);
                    }
            }
            cut.Freeze();art.Freeze();
            return (cut,art);
        }

        private static void QuadPath(StreamGeometryContext path,Point a,Point b,Point c,Point e)
        {
            path.BeginFigure(a,true,true);
            path.LineTo(b,false,false);path.LineTo(c,false,false);path.LineTo(e,false,false);
        }

        // A slight overlap only at the joined end prevents subpixel cracks.
        // The glint is carried by the cell, so it never shimmers in place.
        private void Tile(DrawingContext d,StreamGeometryContext path,int i,int j,
            Point target,double size,double lift,Brush color)
        {
            double width=Blend(dx+.63,size,lift),height=Blend(dy+.63,size,lift);
            double x=Blend((i+.5)*dx,target.X,lift)-width*.5;
            double y=Blend((j+.5)*dy,target.Y,lift)-height*.5;
            QuadPath(path,new(x,y),new(x+width,y),new(x+width,y+height),new(x,y+height));
            d.Box(x,y,width,height,Math.Min(1.45,size*.095)*lift,color);
            if(!row&&width>5)
                d.Box(x+width*.105,y+height*.062,width*.76,.84*lift,.34,"#78FFFFFF");
        }

        // A cached graded ramp keeps the moving reflections continuous as
        // the blocks change angle, without allocating brushes on each tick.
        private static Brush[] Ramp(params string[] stops)
        {
            var shades=stops.Select(Ink.Color).ToArray();
            var result=new Brush[129];
            for(int i=0;i<result.Length;i++)
            {
                int a=2*Math.Min(i/32,3);
                double progress=i/32d-a/2;
                Color Mix(Color start,Color end)=>System.Windows.Media.Color.FromRgb(
                    (byte)Math.Round(Blend(start.R,end.R,progress)),
                    (byte)Math.Round(Blend(start.G,end.G,progress)),
                    (byte)Math.Round(Blend(start.B,end.B,progress)));
                result[i]=new LinearGradientBrush(Mix(shades[a],shades[a+2]),Mix(shades[a+1],shades[a+3]),54);
                result[i].Freeze();
            }
            return result;
        }
        private static Brush Tone(Brush[] ramp,double level)=>ramp[(int)Math.Clamp(Math.Round(level*32),0,128)];
        private static readonly Brush[] Blue=Ramp("#E5FAFF","#AEDDFE","#ABE5FF","#64C3FE",
            "#85CCFF","#4C9FEE","#729CFF","#4666DA","#9BA3FF","#7770EF");
        private static readonly Brush[] Mint=Ramp("#E7FFF8","#BAFFF2","#99F9DD","#5AE2CF",
            "#5CDBCB","#29BEB2","#43BDBB","#269EAB","#268CA3","#226285");
        private static readonly Brush[] Peach=Ramp("#FFF3D9","#FFDCBE","#FFD3B0","#FFB08F",
            "#FFA88C","#FC8C70","#F3847D","#DC6168","#C05369","#9B466F");
        private static readonly Brush[] Violet=Ramp("#FFFCFF","#EBDFFF","#E8D8FF","#BEADFE",
            "#CCB1FF","#A997FD","#C1CAFF","#8F9EF8","#969BF4","#7768DB");

        // CG · Two pairs of wings. The inner columns stay close to the
        // three landmarks while the two outer tips sweep a larger arc.
        private void Wing(DrawingContext d,StreamGeometryContext path,int i,int j,double u,double v)
        {
            double a=Math.Abs(u),b=Math.Abs(v),upper=v<0?1:0;
            double spread=.67+.33*Math.Sin(Math.PI*b*.69);
            double beat=Math.Sin(Math.PI*Smooth(.198,.696,t));
            double reach=spread*(upper==1?1:.824)*(.924+.076*beat);
            double xx=Math.Sign(u)*(.027+.968*a*reach);
            double yy=v*(.308+.598*a)+Math.Sign(v)*a*.043-.029*a*beat;
            yy+=a*.024*Math.Sin(Math.PI*a*1.45)*b;
            double lift=rise*(1-Smooth(.438+.158*a,.696+.205*a,t));
            double size=unit*(.49+.391*a)*(.96+.04*Math.Cos(6*v-4*t));
            double ridge=Math.Cos(10.4*a-2.6*b+6.35*t);
            double shade=.48+2.63*a+1.22*ridge+.46*(1-upper);
            if((i+j*13)%17==0)shade=Math.Max(0,shade-2);
            Tile(d,path,i,j,new((1+xx)*w*.5,(1+yy)*h*.5),size,lift,Tone(Blue,shade));
        }

        // CH · Each cell has a perimeter coordinate on a square ring.
        // Adjacent rings slip past one another while the aperture opens.
        private void Ring(DrawingContext d,StreamGeometryContext path,int i,int j,double u,double v)
        {
            double a=Math.Abs(u),b=Math.Abs(v),r=Math.Max(a,b);
            double s=a>=b?(u>0?1+v/r:5-v/r):(v>0?3-u/r:7+u/r);
            int band=(int)(r*ny*.5);
            double lift=rise*(1-Smooth(.438+.156*(1-r),.679+.224*(1-r),t));
            double slip=hand*((band&1)==0?1:-1)*(.31+.32*(1-r))*Smooth(.052,.646,t);
            double pos=(s+slip+8)%8;
            double x=pos<2?1:pos<4?3-pos:pos<6?-1:pos-7;
            double y=pos<2?pos-1:pos<4?1:pos<6?5-pos:-1;
            double radius=.458+.542*r;
            double corner=1-.082*Smooth(.625,1,Math.Min(Math.Abs(x),Math.Abs(y)));
            Point center=new((1+x*radius*corner)*w*.5,(1+y*radius*corner)*h*.5);
            double light=.5+.5*Math.Cos(Math.PI*(s+.43*band-4.6*t));
            double color=(band%4) switch {0=>3.28,1=>1.53,2=>1.12,_=>2.6};
            Tile(d,path,i,j,center,unit*(.439+.096*light),lift,Tone(Mint,color-1.81*light));
        }

        private double Ribbon(double u)=>rise*(1-Smooth(.436+.157*u,.705+.184*u,t));
        private double Turn(double u,double lift)=>(u-.101)*Math.PI*(1.06+.296*Smooth(.238,.701,t))*lift;

        public Point BraidSeat(int k,Point target)
        {
            // Follow the moving strand under the badge. With a left dock
            // the badge also crosses the sheet as the braid straightens.
            double x=Blend(w*(hand>0?.899:.101),target.X,Smooth(hand>0?.555:.511,.806,t));
            double u=hand>0?1-x/w:x/w;
            double lift=Ribbon(u);
            double band=h*(.5+.305*Math.Sin(Turn(u,lift)+(k-1)*Math.Tau/3));
            double center=h*(k+.5)/3;
            double y=Blend(center,band,lift)+(target.Y-center)*Smooth(.594,.817,t);
            return new(x,y);
        }

        // CI · Three ribbons turn through one another in depth. Painting
        // the far strand first keeps each crossing legible in both directions.
        private void Braid(DrawingContext d,StreamGeometryContext path)
        {
            int width=ny/3;
            Span<int> order=stackalloc int[3];
            Span<double> depth=stackalloc double[3],center=stackalloc double[3];
            for(int i=0;i<nx;i++)
            {
                double u=(i+.5)/nx;
                if(hand>0)u=1-u;
                double lift=Ribbon(u);
                double twist=Turn(u,lift);
                for(int k=0;k<3;k++)
                {
                    double angle=twist+(k-1)*Math.Tau/3;
                    (center[k],depth[k])=Math.SinCos(angle);
                    int n=k;
                    while(n>0&&depth[order[n-1]]>depth[k]){order[n]=order[n-1];n--;}
                    order[n]=k;
                }
                foreach(int k in order)
                {
                    double z=(depth[k]+1)*.5;
                    for(int l=0;l<width;l++)
                    {
                        double v=(l+.5)/width-.5;
                        double y=h*(.5+.305*center[k])+unit*v*width*(.831+.207*z);
                        double streak=Math.Cos(10*u-5*t+k*.66+v*1.1);
                        double tone=1.7+1.39*streak+1.74*(.54-z)+v;
                        Brush color=Tone(k switch{0=>Blue,1=>Peach,_=>Mint},tone);
                        Tile(d,path,i,k*width+l,new((i+.5)*dx,y),unit*(.711+.224*z),lift,color);
                    }
                }
            }
        }
    }
}
