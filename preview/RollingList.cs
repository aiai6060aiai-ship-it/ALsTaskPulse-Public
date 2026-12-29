// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // CF. Project the live list over a horizontal drum. A moving tangent
    // carries the lines upwards while the two ends of the drum flatten out.
    private static void RollingList(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H,r=f.Radius;
        double k=Smooth(.082,.364,t)*(1-Smooth(.469,.864,t));
        double title=Smooth(.279,.466,t),body=Smooth(.291,.451,t);
        if(k<.001)
        {
            d.Shadow(0,0,w,h,r);d.Clip(0,0,w,h,r);
            Surface(d,skin,w,h,time,Smooth(.476,.841,t));
            EmergingText(d,s,skin,p,f,hover,time,title,body);
            SeventeenthPins(d,s,skin,p,f);
            d.Pop();Border(d,skin,w,h,r);
            return;
        }

        double halfAngle=1.223*k,tilt=(.179-.332*Smooth(.312,.679,t))*k;
        double radius=h/(2*halfAngle),distance=339+h*.249;
        double top=Math.Sin(tilt-halfAngle),bottom=Math.Sin(tilt+halfAngle);
        double Angle(double v)=>tilt+halfAngle*(2*v-1);
        Point3D Project(double x,double y)
        {
            double a=Angle(y/h);
            double z=radius*(Math.Cos(a)-1);
            double u=distance/(distance-z);
            return new(w*.5+(x-w*.5)*u,h*(Math.Sin(a)-top)/(bottom-top),z);
        }
        Point Screen(Point pt)
        {
            var a=Project(pt.X,pt.Y);
            return new(a.X,a.Y);
        }
        var shell=ProjectedOutline(w,h,r,(x,y)=>Screen(new(x,y)));
        QuietShade(d,f,shell,k);
        var page=new DrawingGroup();
        using(var g=page.Open())
        {
            g.PushTransform(new ScaleTransform(300/w,1));
            g.Clip(0,0,w,h,r);
            Surface(g,skin,w,h,time,Smooth(.476,.841,t));
            EmergingText(g,s,skin,p,f,hover,time,title,body);
            // The diffuse and reflected light depend on each normal, so the
            // highlight tracks the same curvature as the letters.
            var lighting=new LinearGradientBrush{StartPoint=new(.5,0),EndPoint=new(.5,1)};
            for(int i=0;i<=48;i++)
            {
                double v=i/48d,a=Angle(v);
                double shade=.392*(1-Math.Cos(a))+.03*Math.Sin(a);
                double reflection=k*.17*Math.Exp(-Math.Pow((a+.72)/.331,2));
                double light=reflection-shade;
                byte alpha=(byte)(255*Math.Abs(light)*(skin==1?1:.76));
                lighting.GradientStops.Add(new(light>0?System.Windows.Media.Color.FromArgb(alpha,255,255,255):
                    System.Windows.Media.Color.FromArgb(alpha,23,53,93),v));
            }
            g.Box(0,0,w,h,0,lighting);
            g.Pop();g.Pop();
        }

        const int rows=56,columns=10;
        var mesh=new MeshGeometry3D();
        for(int j=0;j<=rows;j++)
        for(int i=0;i<=columns;i++)
        {
            double u=i/(double)columns,v=j/(double)rows;
            var a=Project(u*w,v*h);
            int n=mesh.Positions.Count;
            mesh.Positions.Add(new(a.X-w*.5,h*.5-a.Y,a.Z));
            mesh.TextureCoordinates.Add(new(u,v));
            if(i>0&&j>0)FaceQuad(mesh,n-columns-2,n-1,n-columns-1,n);
        }
        TexturedMesh(d,page,h,mesh,new(-3,-3,w+6,h+6));
        QuietEdge(d,skin,f,shell,k);
        var mark=Screen(f.Logo);
        double size=(24+6*Smooth(.003,.54,t))*(1-.21*k);
        Mark(d,skin,mark.X-size*.5,Math.Max(3,mark.Y-size*.5),size);
        for(int i=0;i<2;i++)
        {
            var at=Screen(f.Badge(i==1,RestingBadge(skin,i==1)));
            double scale=1-.24*k;
            d.PushTransform(new ScaleTransform(scale,scale,at.X,at.Y));
            GlideBadge(d,f,skin,p,at,i==1,i==1?1:s.Count.Value);
            d.Pop();
        }
    }
}
