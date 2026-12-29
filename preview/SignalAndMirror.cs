// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // CM. Each run of bars is associated with a visible task. Its final
    // phase, spacing and amplitude match the live glyph in Row().
    private static void RowSignal(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H,z=f.Zoom;
        d.Shadow(0,0,w,h,f.Radius);d.Clip(0,0,w,h,f.Radius);
        Surface(d,skin,w,h,time,Smooth(.65,.867,t));
        double body=Smooth(.745,.879,t);
        double a=Smooth(.257,.391,t)*(1-body);
        if(a>0)
        {
            int rows=Math.Clamp((int)Math.Round(s.Lines.Value),1,6);
            int n=skin==2?5:4;
            double sy=(f.DoneTop-58)/(f.NativeHeight-159);
            double r=Smooth(.336,.468,t);
            d.Alpha(a);
            for(int i=0;i<rows;i++)
            {
                int id=Math.Clamp((int)Math.Round(s.Count.Value)-1-i,0,5);
                double settle=Smooth(.435+i*.013,.714+i*.013,t);
                double cy=58+(63+i*54)*sy;
                double cx=(skin==2?26:skin==4?32:33)*z;
                double split=Smooth(.397,.581,t)*Math.Sin(Math.PI*settle);
                double y=Blend(58+(h-58)*.48,cy,settle)+split*(i-(rows-1)*.5)*9;
                double x0=Blend(w*.5,cx,settle);
                double count=n*rows;
                double pitch=Math.Min(18,(w-92)/Math.Max(1,count-1));
                if(skin==1)
                {
                    d.Alpha(Smooth(.64,.99,settle));
                    d.Box(x0-16*z,y-16*sy,32*z,32*sy,16*z,p.Key);
                    d.Pop();
                }
                if(skin is 3 or 4)d.Alpha(1-Smooth(.74,1,settle));
                for(int j=0;j<n;j++)
                {
                    double u=(i*n+j)/(count-1);
                    double x=Blend(w*.5+pitch*(i*n+j-.5*(count-1)),cx+(j-(n-1)*.5)*4*z,settle);
                    double spread=3+5.6*Math.Pow(Math.Sin(j*.82+id*.43+time*4),2);
                    double rise=5+25*Math.Pow(Math.Sin(Math.PI*u),.76)*
                        (.34+.66*Math.Pow(Math.Sin(3.47*Math.PI*u+.38-r*.93),2));
                    double amp=Blend(rise,spread*sy,settle);
                    double width=Blend(4.8,skin==2?1.7:2.4,Math.Round(settle*24)/24);
                    d.Alpha(Blend(.49+.51*Math.Sin(Math.PI*u),1,settle));
                    d.Line(x,y-amp,x,y+amp,p.Action,width);
                    d.Pop();
                }
                if(skin is 3 or 4)d.Pop();
            }
            d.Pop();
        }
        StudioLabels(d,f,skin,p,Smooth(.677,.756,t),body);
        EmergingText(d,s,skin,p,f,hover,time,Smooth(.306,.424,t),body);
        SeventeenthPins(d,s,skin,p,f);
        d.Pop();Border(d,skin,w,h,f.Radius);
    }

    private static void MirrorFace(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double t=f.T,w=f.W,h=f.H;
        d.Clip(0,0,w,h,f.Radius);
        Surface(d,skin,w,h,time,Smooth(.56,.841,t));
        double glow=Smooth(.129,.381,t)*(1-Smooth(.449,.762,t));
        if(glow>0)
        {
            d.Alpha(glow);
            double u=1.41-1.82*Smooth(.168,.793,t);
            d.Box(0,0,w,h,0,Alloy(new(u-.313,0),new(u+.205,.461),
                (0,"#00FFFFFF"),(.41,skin==1?"#ACFFFFFF":"#30FFFFFF"),(1,"#00FFFFFF")));
            d.Line(19,59,w-19,59,p.Line);
            d.Pop();
        }
        double body=Smooth(.718,.899,t);
        StudioLabels(d,f,skin,p,Smooth(.283,.384,t),body);
        EmergingText(d,s,skin,p,f,hover,time,Smooth(.283,.405,t),body);
        SeventeenthPins(d,s,skin,p,f);
        d.Pop();Border(d,skin,w,h,f.Radius);
    }

    // CN. A glass card rises over a plane. The same drawing supplies the
    // direct and reflected views, so both keep the current numbers and time.
    private static void MirrorPanel(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double w=f.W,h=f.H,t=f.T;
        double k=Smooth(.029,.393,t)*(1-Smooth(.414,.779,t));
        if(k<.001)
        {
            d.Shadow(0,0,w,h,f.Radius);
            MirrorFace(d,s,skin,p,f,hover,time);
            return;
        }
        double tilt=.518*k;
        var (sn,cs)=Math.SinCos(tilt);
        double gap=13*k,offset=51*k;
        Point3D Project(double x,double y,bool reflected)
        {
            double distance=h-y;
            double z=-distance*sn,scale=525/(525-z);
            double above=distance*cs+gap;
            double ordinate=reflected?-above:above;
            return new(w*.5+(x-w*.5)*scale,h+gap-54-(ordinate-54)*scale,z);
        }
        Point Map(double x,double y)
        {
            var a=Project(x,y,false);return new(a.X,a.Y);
        }
        var shape=ProjectedOutline(w,h,f.Radius,Map);
        var front=new DrawingGroup();
        using(var g=front.Open())
        {
            g.PushTransform(new ScaleTransform(300/w,1));
            MirrorFace(g,s,skin,p,f,hover,time);
            g.Pop();
        }
        void Plane(bool reflected)
        {
            const int columns=8,rows=16;
            var mesh=new MeshGeometry3D();
            double top=reflected?h+gap*2:0;
            for(int j=0;j<=rows;j++)
            for(int i=0;i<=columns;i++)
            {
                double u=i/(double)columns,v=j/(double)rows;
                var a=Project(u*w,v*h,reflected);
                int n=mesh.Positions.Count;
                mesh.Positions.Add(new(a.X-w*.5,top+h*.5-a.Y,a.Z));
                mesh.TextureCoordinates.Add(new(u,v));
                if(i>0&&j>0)FaceQuad(mesh,n-columns-2,n-1,n-columns-1,n);
            }
            TexturedMesh(d,front,h,mesh,new Rect(-3,top-3,w+6,h+6));
        }
        d.At(0,-offset);
        double lift=Smooth(.001,.387,k);
        if(lift<1){d.Alpha(1-lift);d.Shadow(0,0,w,h,f.Radius);d.Pop();}
        d.Alpha(lift);CastSilhouette(d,shape,5);
        d.DrawEllipse(Glow("#72122A4F"),null,new(w*.5,h+gap*1.6),w*.61,16);
        d.Pop();
        double floor=h+2*gap,depth=Math.Clamp(194+offset+h*.5-floor,2,h);
        d.Alpha(k*.64*Smooth(5,86,depth));
        var mask=Alloy(new(0,floor),new(0,floor+depth),
            (0,"#F8FFFFFF"),(.384,"#6EFFFFFF"),(.869,"#00FFFFFF"),(1,"#00FFFFFF")).Clone();
        mask.MappingMode=BrushMappingMode.Absolute;
        d.PushOpacityMask(mask);
        Plane(true);
        d.Pop();d.Pop();
        d.Alpha(k);
        d.At(0,2.9*k);d.DrawGeometry(Fill("#B986A2C9"),Edge("#94F1F7FF",1.1),shape);
        d.Pop();d.Pop();
        Plane(false);
        d.Pop();
    }
}
