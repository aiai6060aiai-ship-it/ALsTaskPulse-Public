// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BL. A single rigid plate approaches the camera while settling front
    // on. Type, icons, bevel and shadow use one projection at all times.
    private static void TurnPlane(DrawingContext d,Pose s,int skin,Palette p,Glide f,double k,int hover,double time)
    {
        double w=f.W,h=f.H;
        var (sy,cy)=Math.SinCos(-f.Hand*k*.559);
        var (sp,cp)=Math.SinCos(-.243*k);
        var (sr,cr)=Math.SinCos(f.Hand*.136*k);
        Point3D Camera(double u,double v)
        {
            double x=u-w*.5,y=v-h*.5;
            double across=x*cy,away=-x*sy;
            double vertical=y*cp-away*sp,depth=y*sp+away*cp;
            double zoom=545/(545-depth);
            return new((across*cr-vertical*sr)*zoom,(across*sr+vertical*cr)*zoom,depth);
        }
        Point3D[] pts=[Camera(0,0),Camera(w,0),Camera(w,h),Camera(0,h)];
        double x0=pts.Min(pt=>pt.X),x1=pts.Max(pt=>pt.X);
        double y0=pts.Min(pt=>pt.Y),y1=pts.Max(pt=>pt.Y);
        double scale=Math.Min(1,Math.Min(w/(x1-x0),h/(y1-y0)));
        Point Map(double x,double y)
        {
            var q=Camera(x,y);
            return new(w*.5+(q.X-(x0+x1)*.5)*scale-f.Hand*(w-scale*(x1-x0))*.28,
                h*.5+(q.Y-(y0+y1)*.5)*scale);
        }
        var outline=ProjectedOutline(w,h,f.Radius,Map);
        double lift=Smooth(.004,.185,k);
        d.Alpha(1-lift);d.Shadow(0,0,w,h,f.Radius);d.Pop();
        d.Alpha(lift);CastSilhouette(d,outline,4+k*6);
        d.At(-f.Hand*2.4*k,3.64*k);
        d.DrawGeometry(Tint("#CFDCF1","#7F94B2",74),Edge("#A4FFFFFF",1.12),outline);
        d.Pop();d.Pop();
        var face=new DrawingGroup();
        using(var g=face.Open())
        {
            g.PushTransform(new ScaleTransform(300/w,1));
            g.Clip(0,0,w,h,f.Radius);
            Surface(g,skin,w,h,time);
            if(skin==1)
            {
                g.Alpha(k*.65);
                g.Box(0,0,w,h,0,Tint("#C7D8EE","#E7EFFE",25));
                double x=1.26-1.75*Smooth(.011,.912,f.T);
                g.Box(0,0,w,h,0,Alloy(new(x-.491,.25),new(x+.325,.651),
                    (0,"#00FFFFFF"),(.558,"#C7FFFFFF"),(1,"#00FFFFFF")));
                g.Pop();
            }
            DrawLandmarks(g,s,skin,p,f,hover,time,false);
            g.Pop();g.Pop();
        }
        const int cols=14,rows=16;
        var mesh=new MeshGeometry3D();
        for(int j=0;j<=rows;j++)
        for(int i=0;i<=cols;i++)
        {
            double u=i/(double)cols,v=j/(double)rows;
            var a=Map(w*u,h*v);
            int n=mesh.Positions.Count;
            mesh.Positions.Add(new(a.X-w*.5,h*.5-a.Y,Camera(w*u,h*v).Z));
            mesh.TextureCoordinates.Add(new(u,v));
            if(i>0&&j>0)FaceQuad(mesh,n-cols-2,n-1,n-cols-1,n);
        }
        TexturedMesh(d,face,h,mesh,new Rect(-3,-3,w+6,h+6));
        d.DrawGeometry(null,Edge(skin is 1 or 4?"#EAFFFFFF":p.Line,1.23),outline);
        UprightPins(d,s,skin,p,f,pt=>Map(pt.X,pt.Y));
    }
}
