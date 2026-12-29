// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    private static Geometry FlightContour(Point[] corners,double[] trims)
    {
        var result=new StreamGeometry();
        using var g=result.Open();
        int n=corners.Length;
        for(int i=0;i<n;i++)
        {
            Point p=corners[i];
            int prev=(i+n-1)%n,next=(i+1)%n;
            Vector before=corners[prev]-p,after=corners[next]-p;
            double a=trims[i]/Math.Max(.01,Math.Max(before.Length,trims[prev]+trims[i]));
            double b=trims[i]/Math.Max(.01,Math.Max(after.Length,trims[next]+trims[i]));
            if(i==0)g.BeginFigure(p+before*a,true,true);
            else g.LineTo(p+before*a,true,true);
            g.BezierTo(p+before*(a*.447715),p+after*(b*.447715),p+after*b,true,true);
        }
        return result;
    }
    private static StreamGeometry FlightPlane(params Point[] p)
    {
        var geometry=new StreamGeometry();
        using var g=geometry.Open();
        g.BeginFigure(p[0],true,true);
        for(int i=1;i<p.Length;i++)g.LineTo(p[i],false,true);
        return geometry;
    }

    // CW. Both creases share the same nose. The two back corners first tuck
    // underneath the wings, then unbend along the edges of the final sheet.
    private static Point[] WingVertices(Glide f,double k)
    {
        Point P(double x,double y,double u,double v)
        {
            double along=Blend(x,u,k);
            return new((f.Left?1-along:along)*f.W,Blend(y,v,k)*f.H);
        }
        return [P(0,0,0,.007),P(1,0,1,.314),P(1,.537,.643,.544),
            P(1,1,.671,.858),P(.48,1,.483,.658),P(0,1,.278,1)];
    }
    private static Geometry WingShape(Glide f,double k)
    {
        double r=f.Radius;
        return FlightContour(WingVertices(f,k),
            [Blend(r,14,k),Blend(r,13,k),k*3.5,Blend(r,7,k),k*3.6,Blend(r,13,k)]);
    }
    private static void WingPaper(DrawingContext d,int skin,Glide f,double k)
    {
        if(k<=0)return;
        var p=WingVertices(f,k);
        double m=f.Left?1:0;
        d.Alpha(k*(skin==1?1:skin==4?.52:.36));
        d.DrawGeometry(Alloy(new(m,0),new(1-m,.77),(0,"#25FFFFFF"),(.64,"#BDFFFFFF"),(1,"#6AD4E9FE")),
            null,FlightPlane(p[0],p[1],p[2]));
        d.DrawGeometry(Tint("#ABB4D9F8","#C6819DD8",80),null,FlightPlane(p[0],p[2],p[3],p[4]));
        d.DrawGeometry(Tint("#985486BE","#D750699D",57),null,FlightPlane(p[0],p[4],p[3]));
        d.DrawGeometry(Alloy(new(.43,0),new(.45,1),(0,"#28E8F6FF"),(.45,"#B6D5ECFF"),(1,"#A897C4E9")),
            null,FlightPlane(p[0],p[4],p[5]));
        d.DrawLine(Edge("#CDFFFFFF",1.2),p[0],p[2]);
        d.DrawLine(Edge("#76EBFFFF",.95),p[0],p[4]);
        d.Pop();
    }

    // CY. Alternate hinges move in depth, with a slight camera elevation.
    // Normalising the projection keeps both docking directions within bounds.
    private static Point MapCrease(Glide f,double u,double v)
    {
        double k=AccordionLift(f.T),w=f.W,h=f.H;
        double depth=w/6*Math.Tan(.952*k);
        double pitch=.418*k;
        double half=h*.5*Math.Cos(pitch);
        double eye=548,sign=f.Left?-1:1;
        double X(double a,double z)=>(a-1.5)*w/3/(1+z/eye);
        double Y(double b,double z)=>((2*b-1)*half-z*Math.Sin(pitch))/(1+z/eye);
        double left=X(0,-depth*sign),right=X(3,depth*sign);
        double top=Math.Min(Y(0,-depth),Y(0,depth)),bottom=Math.Max(Y(1,-depth),Y(1,depth));
        double z=depth*sign*(1-2*Math.Abs(1-u%2));
        return new(w*(X(u,z)-left)/(right-left),h*(Y(v,z)-top)/(bottom-top));
    }
    private static Geometry FoldedSheet(Glide f,double k)
    {
        Point[] contour=new Point[8];
        double[] radius=new double[8];
        for(int i=0;i<=3;i++)
        {
            contour[i]=MapCrease(f,i,0);
            contour[7-i]=MapCrease(f,i,1);
            radius[i]=radius[7-i]=i is 0 or 3?Blend(f.Radius,13,k):6*k;
        }
        return FlightContour(contour,radius);
    }
    private static readonly Brush AwayPaper=Alloy(new(0,0),new(1,.16),
        (0,"#C2789DD1"),(.28,"#9DADC8ED"),(.89,"#50CADFFF"),(1,"#AEF3FFFF"));
    private static readonly Brush FacingPaper=Alloy(new(0,0),new(1,.08),
        (0,"#A5FFFFFF"),(.51,"#69F4FBFF"),(.944,"#29A5C0EF"),(1,"#804C82BB"));
    private static void ConcertinaPaper(DrawingContext d,int skin,Palette p,Glide f,double k)
    {
        if(k<=0)return;
        d.Alpha(k*(skin==1?1:skin==2?.27:.48));
        for(int i=0;i<3;i++)
        {
            Point a=MapCrease(f,i,0),b=MapCrease(f,i+1,0);
            Point c=MapCrease(f,i+1,1),e=MapCrease(f,i,1);
            bool lit=(i==1)==f.Left;
            d.DrawGeometry(lit?FacingPaper:AwayPaper,null,FlightPlane(a,b,c,e));
            if(i!=0)
            {
                d.DrawLine(Edge("#28FFFFFF",3.6),a,e);
                d.DrawLine(Edge("#CBFFFFFF",1.15),a,e);
            }
        }
        d.Pop();
        // The fine line is printed on the sheet. Its perspective is sampled
        // at each fold and meets all three markers in the folded position.
        double line=Smooth(.184,.352,f.T)*(1-Smooth(.446,.646,f.T));
        if(line<=0)return;
        var path=new StreamGeometry();
        using(var g=path.Open())
        for(int i=0;i<=72;i++)
        {
            double u=.5+i/36d;
            var pt=MapCrease(f,u,.49+.084*Math.Sin((u-.5)*Math.Tau));
            if(i==0)g.BeginFigure(pt,false,false);else g.LineTo(pt,true,true);
        }
        d.Alpha(line*.54);
        d.DrawGeometry(null,new Pen(Tint(p.Action,p.Done,0),1.65),path);
        d.Pop();
    }
}
