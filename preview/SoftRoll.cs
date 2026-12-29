// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // BS. The lower edge follows a circular arc of constant material length.
    // The reverse side occludes the front in a depth-buffered mesh. Even a
    // partially reversed gesture uses exactly the same material coordinates.
    private static void RollPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,k=RollPhase(t),w=f.W,h=f.H,r=f.Radius;
        if(k<.0001)
        {
            d.Shadow(0,0,w,h,r);
            d.Clip(0,0,w,h,r);Surface(d,skin,w,h,time,Smooth(.672,.865,t));
            EmergingText(d,s,skin,p,f,hover,time,Smooth(.285,.46,t),Smooth(.766,.898,t));
            SeventeenthPins(d,s,skin,p,f);
            d.Pop();Border(d,skin,w,h,r);
            return;
        }
        const double start=.483;
        double turn=2.77*k,length=h*(1-start),radius=length/turn;
        double distance=530+h*.41;
        double tipDepth=radius*(1-Math.Cos(turn));
        double fit=(distance-tipDepth)/distance;
        Point3D Project(double x,double y)
        {
            double theta=Math.Max(0,y-start*h)/radius;
            double z=radius*(1-Math.Cos(theta));
            if(theta>0)y=start*h+radius*Math.Sin(theta);
            double perspective=distance/(distance-z);
            return new(w*.5+(x-w*.5)*perspective*fit,h*.59+(y-h*.59)*perspective,z);
        }
        double height=0;
        for(int i=0;i<=72;i++)height=Math.Max(height,Project(w*.5,h*i/72).Y);
        double top=(h-height)*.5;
        Point Position(Point a)
        {
            var b=Project(a.X,a.Y);
            return new(b.X,top+b.Y);
        }

        var shell=ProjectedOutline(w,h,r,(x,y)=>Position(new Point(x,y)));
        double shadow=Smooth(0,.16,k);
        d.Alpha(1-shadow);d.Shadow(0,0,w,h,r);d.Pop();
        d.Alpha(shadow);CastSilhouette(d,shell,5);
        d.DrawEllipse(Glow("#50112A50"),null,new(w*.5,h-top+4),w*.55,13*k);
        d.Pop();
        var ink=new DrawingGroup();
        using(var art=ink.Open())
        {
            art.PushTransform(new ScaleTransform(300/w,1));
            art.Clip(0,0,w,h,r);
            Surface(art,skin,w,h,time,Smooth(.672,.865,t));
            double body=Smooth(.766,.898,t);
            EmergingText(art,s,skin,p,f,hover,time,0,body);
            // Sample the illumination in material space so the bands of
            // reflected light travel with the normal of the bending page.
            var light=new LinearGradientBrush{StartPoint=new(0,start),EndPoint=new(0,1)};
            for(int i=0;i<=40;i++)
            {
                double u=i/40d,a=turn*u;
                double shade=.32*Math.Pow(Math.Sin(a),2)+.276*Smooth(2.27,2.816,a);
                double sheen=.68*Math.Exp(-Math.Pow((a-2.22)/.36,2));
                double mix=sheen-shade;
                byte alpha=(byte)(255*Math.Abs(mix)*(skin==1?1:.64));
                light.GradientStops.Add(new(mix>0?System.Windows.Media.Color.FromArgb(alpha,255,255,255):
                    System.Windows.Media.Color.FromArgb(alpha,29,62,100),u));
            }
            art.Box(0,0,w,h,0,light);
            Border(art,skin,w,h,r);
            art.Pop();art.Pop();
        }
        const int columns=14,rows=56;
        var mesh=new MeshGeometry3D();
        for(int j=0;j<=rows;j++)
        for(int i=0;i<=columns;i++)
        {
            double u=i/(double)columns,v=j/(double)rows;
            var a=Project(u*w,v*h);
            int n=mesh.Positions.Count;
            mesh.Positions.Add(new(a.X-w*.5,h*.5-top-a.Y,a.Z));
            mesh.TextureCoordinates.Add(new(u,v));
            if(i>0&&j>0)FaceQuad(mesh,n-columns-2,n-1,n-columns-1,n);
        }
        TexturedMesh(d,ink,h,mesh,new Rect(-3,-3,w+6,h+6));
        Point logo=Position(f.Logo);
        double title=Smooth(.318,.458,t)*Smooth(159,197,w*fit);
        d.At(logo.X-30,logo.Y-29);
        Heading(d,skin,w*fit,hover,title,Smooth(.752,.855,t));
        d.Pop();
        double show=Smooth(.313,.441,t)*(1-Smooth(.75,.842,t));
        StatusWord(d,f,skin,p,false,show,Position(f.Badge(false,RestingBadge(skin,false))));
        StatusWord(d,f,skin,p,true,show,Position(f.Badge(true,RestingBadge(skin,true))));
        UprightPins(d,s,skin,p,f,Position);
    }
}
