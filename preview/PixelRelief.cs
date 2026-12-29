// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    private readonly partial struct PassageGrid
    {
        // CJ · Orthographic projection of a grid of rising blocks. The top
        // face, both visible walls and the three landmarks use the same basis.
        private readonly struct Plane
        {
            private readonly double cx,cy,c,s,ct,st,scale;
            public Plane(double width,double height,double hand,double lift,bool row)
            {
                cx=width*.5;cy=height*.5;
                (s,c)=Math.SinCos((row?.024:.548)*hand*lift);
                (st,ct)=Math.SinCos((row?.48:.782)*lift);
                scale=1/(c+Math.Abs(s)*height/width);
            }

            public Point Project(double x,double y,double z)
            {
                double a=(x-cx)*scale,b=(y-cy)*scale;
                return new(cx+c*a-s*b,cy+(s*a+c*b)*ct-st*z);
            }
        }

        private double AngleWeight=>rise*(1-Smooth(.475,.895,t));

        private double HeightAt(double u,double v)
        {
            double distance=.56*(hand<0?1-u:u)+.44*v;
            double crest=Math.Cos(8.56*distance-10.7*t);
            double ridge=.5+.5*Math.Sin(Math.PI*(6.83*u+3.28*v)+4.2*t);
            double height=.34+1.52*Math.Pow(.5+.5*crest,2)+.83*ridge;
            return (row?.48:1)*unit*height*rise*(1-Smooth(.421+.169*distance,.72+.175*distance,t));
        }

        public Point RaisedSeat(int i,Point final,double glide)
        {
            var plane=new Plane(w,h,hand,AngleWeight,row);
            (double u,double v)=i switch{0=>(.195,.242),1=>(.769,.432),_=>(.405,.803)};
            if(hand>0)u=1-u;
            // Glide over the plate before projection so the icon cannot
            // detach from the receding corner as it returns to the header.
            double x=Blend(w*u,final.X,glide),y=Blend(h*v,final.Y,glide);
            double z=HeightAt(u,v)+unit*.265;
            return plane.Project(x,y,z);
        }

        private static void Face(DrawingContext d,Brush fill,Point a,Point b,Point c,Point e)
        {
            var face=new StreamGeometry();
            using(var g=face.Open())QuadPath(g,a,b,c,e);
            face.Freeze();
            d.DrawGeometry(fill,null,face);
        }

        private void Relief(DrawingContext d,StreamGeometryContext path)
        {
            double lift=AngleWeight;
            var plane=new Plane(w,h,hand,lift,row);
            double gap=unit*.081*lift-.32*(1-lift);
            var side=Tint("#7258CE","#3D3598",74);
            var apron=Tint("#AF93FA","#7460D2",98);
            double baseZ=-unit*.43*lift;
            for(int j=0;j<ny;j++)
            for(int k=0;k<nx;k++)
            {
                int i=hand<0?nx-1-k:k;
                double u=(i+.5)/nx,v=(j+.5)/ny;
                double x0=i*dx+gap,y0=j*dy+gap,x1=(i+1)*dx-gap,y1=(j+1)*dy-gap;
                double z=HeightAt(u,v);
                Point a=plane.Project(x0,y0,z),b=plane.Project(x1,y0,z),
                    c=plane.Project(x1,y1,z),e=plane.Project(x0,y1,z);
                QuadPath(path,a,b,c,e);
                Point lowL=plane.Project(x0,y1,baseZ),lowR=plane.Project(x1,y1,baseZ);
                if(hand<0)Face(d,side,a,e,lowL,plane.Project(x0,y0,baseZ));
                else Face(d,side,b,c,lowR,plane.Project(x1,y0,baseZ));
                Face(d,apron,e,c,lowR,lowL);
                double value=z/unit+.23*Math.Sin(i*3.5+j*5.77);
                Brush top=Tone(Violet,4.71-2*value);
                Face(d,top,a,b,c,e);
                if(!row)
                {
                    d.DrawLine(Edge("#93FFFFFF",.75),a,b);
                    d.DrawLine(Edge("#57FFFFFF",.73),b,c);
                }
            }
        }
    }
}
