// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    private readonly partial struct AssemblyGrid
    {
        private static void Chip(DrawingContext d,double x,double y,double size,string ink)
        {
            if(size<.22)return;
            d.Box(x-size/2,y-size/2,size,size,size*.12,ink);
        }

        // BY · A curved diagonal crest. Some cells begin as four smaller
        // squares that come together just ahead of the full-size tiles.
        private bool Wave(DrawingContext d,StreamGeometryContext path,double x,double y,
            double u,double v,int seed)
        {
            double noise=seed/997d;
            double crest=.046*Math.Sin(7.2*v-1.1*u);
            double start=Math.Clamp(.319*u+.302*v+crest+.115*(noise-.42),0,.698);
            double q=(t-start)/.275;
            if(q>=1)return true;
            if(q<=0)return false;
            double hit=Smooth(.04,.77,q),tail=(1-hit)*unit;
            double px=x-Hand*tail*(.41+noise),py=y-tail*(.32+.92*noise);
            double size=unit*(.12*Smooth(0,.12,q)+.83*Smooth(0,.684,q));
            string color=(seed%6) switch
            {
                0=>"#5386FF",1=>"#87CCFF",2=>"#7E8EFF",
                3=>"#4473ED",4=>"#59B9FF",_=>"#B0DFFF"
            };
            if(seed%3==0&&q<.67)
            {
                double merge=Smooth(.25,.67,q);
                double gap=size*(.42-.17*merge);
                for(int i=0;i<4;i++)
                    Chip(d,px+gap*((i&1)==0?1:-1),py+gap*(i<2?-1:1),
                        size*(.28+.22*merge),i==1&&merge<.85?"#CEEFFF":color);
            }
            else Chip(d,px,py,size,color);
            Join(path,x,y,Smooth(.49,1,q));
            return false;
        }

        // BZ · Each column has a fixed drop delay. Bottom cells land first,
        // with a short compression and a line of fine trailing pixels.
        private bool Rain(DrawingContext d,StreamGeometryContext path,double x,double y,
            double u,double v,int i,int seed)
        {
            double delay=.66*Seed(i,53)/997d+.18*(1-Math.Cos(u*Math.Tau*2.6))+.08*u;
            double drop=.184+.524*(1-v)+.148*delay+.012*seed/997d;
            double flight=.055+.172*v;
            double q=(t-drop)/.093;
            if(q>=1)return true;
            if(t<=drop-flight)return false;
            double fall=Math.Clamp(1+(t-drop)/flight,0,1);
            double position=y*fall*fall;
            double light=Smooth(.1,1,fall);
            double size=unit*(.21*Smooth(0,.18,fall)+.54*light+.19*Smooth(0,.52,q));
            double squash=Smooth(.84,1,fall)*(1-Smooth(0,.36,q));
            double width=size*(1+.18*squash),height=size*(1-.25*squash);
            string mint=(seed%5) switch
            {
                0=>"#35CABB",1=>"#66EAC6",2=>"#5FCBED",3=>"#93F3DF",_=>"#2DAEB2"
            };
            double trail=Smooth(.06,.48,fall)*(1-Smooth(-.35,.21,q));
            if(!line&&trail>0)
            {
                Chip(d,x,position-size*.94,unit*.261*trail,"#B3A2FCE7");
                Chip(d,x,position-size*1.61,unit*.16*trail,"#9057DDD5");
                if(v>.53)Chip(d,x,position-size*2.29,unit*.115*trail,"#7288F9E2");
            }
            d.Box(x-width*.5,position-height*.5,width,height,unit*.09,mint);
            double shine=light*(1-Smooth(.08,.64,q));
            d.Box(x-width*.36,position+height*.23,width*.72,unit*.12*shine,.56,"#BCF3FFFB");
            Join(path,x,y,Smooth(.03,1,q));
            return false;
        }

        private static void Face(StreamGeometryContext g,Point a,Point b,Point c,Point e)
        {
            g.BeginFigure(a,true,true);
            g.LineTo(b,false,false);g.LineTo(c,false,false);g.LineTo(e,false,false);
        }

        // CA · Two interleaving sets pivot about perpendicular axes. Project
        // the four corners at different depths, keeping the winding consistent
        // with the merged rectangles as each front face becomes flush.
        private bool Flip(DrawingContext d,StreamGeometryContext path,double x,double y,
            double u,double v,int i,int j,int seed)
        {
            bool vertical=((i+j)&1)!=0;
            double begin=.012+.189*u+.138*v+.033*seed/997d+(vertical?.203:0);
            double q=(t-begin)/.403;
            if(q>=1)return true;
            if(q<=0)return false;
            double width=vertical?dy:dx,height=vertical?dx:dy;
            double ready=Smooth(0,.31,q);
            double angle=Math.PI*(1-Smooth(.119,.974,q));
            var (sine,cosine)=Math.SinCos(angle);
            double gap=Blend(.79,1,Smooth(.643,1,q));
            double side=(width+.64)*.5*gap*ready;
            double half=(height+.64)*.5*gap*ready;
            double depth=.135*sine*ready*Hand;
            Point Corner(double a,double b)
            {
                double z=1/(1-a*depth);
                double xx=side*a*cosine*z,yy=half*b*z;
                return vertical?new(x-yy,y+xx):new(x+xx,y+yy);
            }
            Point a=Corner(-1,-1),b=Corner(1,-1),c=Corner(1,1),e=Corner(-1,1);
            if(sine>.002)
            {
                Point near=Hand<0?a:b,far=Hand<0?e:c;
                d.Alpha(ready*Smooth(.002,.26,sine));
                d.DrawLine(Edge("#D5955F",line?1.15:2.3),near,far);
                d.Pop();
            }
            if(cosine>=0)Face(path,a,b,c,e);
            else
            {
                var tile=new StreamGeometry();
                using(var g=tile.Open())Face(g,a,b,c,e);
                tile.Freeze();
                Brush back=vertical?Tint("#FFF1CB","#F3AE72",110):Tint("#FFDBA4","#DD8754",34);
                d.DrawGeometry(back,null,tile);
                if(!line&&q>.21&&q<.475)
                {
                    double glint=.34*Math.Sin((q-.21)*Math.PI/.265);
                    Point mid=a+(e-a)*.17+(b-a)*.5;
                    d.DrawLine(Edge("#A8FFFEEC",1.6),mid-(b-a)*glint,mid+(b-a)*glint);
                }
            }
            return false;
        }

        // CB · Assign each destination to the nearest of three spiral arms.
        // The radius contracts while the last part of the flight fans out
        // from the winding track into the exact rectangular grid.
        private bool Swirl(DrawingContext d,StreamGeometryContext path,double x,double y,
            double u,double v,int seed)
        {
            double xx=2*u-1,yy=2*v-1;
            double radius=Math.Sqrt(xx*xx+yy*yy),r=radius*.70710678;
            double theta=Math.Atan2(yy,xx);
            double bend=theta+2.62*radius;
            double noise=seed/997d;
            double land=.278+.561*r+.095*Math.Sin(3*bend)*Math.Min(1,3*r)+.043*(noise-.5);
            double q=1+(t-land)/(.294+.107*r);
            if(q>=1)return true;
            if(q<=0)return false;
            double drift=1-Smooth(.446,.897,q);
            double offset=Math.IEEERemainder(bend,Math.Tau/3);
            double spin=theta-offset*.94*drift-1.91*(1-q)*(1-q);
            double ring=Math.Min(1,radius)*(.31+.69*q)+(1-q)*(.638+.091*noise);
            var (sn,cs)=Math.SinCos(spin);
            double px=Blend(x,w*.5*(1+Hand*cs*ring),drift);
            double py=Blend(y,h*.5*(1+sn*ring),drift);
            double size=unit*(.076*Smooth(0,.08,q)+.28*Smooth(0,.34,q)+.586*Smooth(.43,.861,q));
            string color=(seed%6) switch
            {
                0=>"#7F82FD",1=>"#B5A1FF",2=>"#B3CCFF",
                3=>"#DDC7FF",4=>"#9367EF",_=>"#AB7DFF"
            };
            if(!line&&drift>.01&&seed%2==0)
            {
                double a=spin-.106*drift;
                Chip(d,w*.5*(1+Hand*Math.Cos(a)*ring),h*.5*(1+Math.Sin(a)*ring),
                    size*.37*drift,"#BECAAFFF");
            }
            Chip(d,px,py,size,color);
            Join(path,x,y,Smooth(.796,1,q));
            return false;
        }
    }
}
