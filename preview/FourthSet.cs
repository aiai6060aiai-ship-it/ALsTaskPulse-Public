// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    private static void DrawFourthSet(DrawingContext d,Pose s,int skin,Rect r,double cx,double cy,
        bool left,int hover,double now)
    {
        double p=Math.Clamp(s.Y.Value,0,1);
        if(p>=.98)
        {
            d.At(cx-150,cy-s.FullHeight/2);
            SheetFace(d,s,skin,left,hover,now);
            d.Pop();
            return;
        }
        double appear=s.Mode switch
        {
            Catalog.Hinge=>Smooth(.042,.26,p),
            Catalog.Split=>Smooth(.023,.165,p),
            Catalog.Pixel=>Smooth(.026,.16,p),
            _=>Smooth(.03,.235,p)
        };
        if(appear<1)
        {
            d.Alpha(1-appear);
            d.At(cx+(left?-159:117),cy-42);
            d.Shadow(0,0,42,84,15);
            d.Clip(0,0,42,84,15);
            Handle(d,s,skin,42,84,now,1-Smooth(.0,.44,appear));
            d.Pop();
            Border(d,skin,42,84,15);
            d.Pop();d.Pop();
        }
        if(appear<=0)return;
        d.Alpha(appear);
        switch(s.Mode)
        {
            case Catalog.Hinge:
            case Catalog.Funnel:
                d.At(left?r.Left:r.Right,cy);
                ProjectPage(d,s,skin,r.Width,r.Height,left,hover,now);
                d.Pop();
                break;
            case Catalog.Split:
                d.At(r.Left,cy);
                SplitPage(d,s,skin,r.Width,r.Height,left,hover,now);
                d.Pop();
                break;
            case Catalog.Pixel:
                d.At(cx-150,cy-s.FullHeight/2);
                PixelPage(d,s,skin,left,hover,now);
                d.Pop();
                break;
        }
        d.Pop();
    }

    // M and P share the same live vector texture. The camera sits on the dock
    // axis. The far edge of M moves in depth, while the two edges of P follow
    // different opening curves along a continuously tessellated surface.
    private static void ProjectPage(DrawingContext d,Pose s,int skin,double width,double height,bool left,int hover,double time)
    {
        bool door=s.Mode==Catalog.Hinge;
        int divisions=door?1:40;
        double angle=door?s.HingeAngle:0;
        var (sn,cs)=Math.SinCos(angle);
        double stretch=door?sn:Math.Sin(Math.PI*Smooth(0,.946,s.Y.Value));
        double radius=Palette.All[skin].Radius;
        var surface=new DrawingGroup();
        using(var face=surface.Open())
        {
            face.Clip(0,0,300,s.FullHeight,radius);
            Page(face,s,skin,left,hover,time);
            face.Alpha(stretch);
            face.Box(0,0,300,s.FullHeight,0,Tint("#42FFFFFF","#50233455",left==door?0:180));
            face.Pop();face.Pop();
            Border(face,skin,300,s.FullHeight,radius);
        }
        var tex=new DrawingBrush(surface)
        {
            ViewboxUnits=BrushMappingMode.Absolute,
            Viewbox=new Rect(0,0,300,s.FullHeight),
            Stretch=Stretch.Fill
        };
        var mesh=new MeshGeometry3D();
        Point3D Vertex(double u,double v)
        {
            double dist=left?u:1-u;
            double z=door?-300*sn*dist:-36*stretch*Math.Sin(dist*Math.PI);
            double x=(left?1:-1)*dist*(door?300*cs:width);
            double half=door?height*.5:42+(s.FullHeight*.5-42)*s.FunnelProfile(1-dist);
            return new(x,half*(1-2*v),z);
        }
        Point Screen(double x,double y)
        {
            var vertex=Vertex(x/300,y/s.FullHeight);
            double perspective=600/(600-vertex.Z);
            return new(vertex.X*perspective,-vertex.Y*perspective);
        }
        for(int i=0;i<=divisions;i++)
        {
            double u=i/(double)divisions;
            mesh.Positions.Add(Vertex(u,0));
            mesh.Positions.Add(Vertex(u,1));
            mesh.TextureCoordinates.Add(new(u,0));
            mesh.TextureCoordinates.Add(new(u,1));
            if(i==0)continue;
            int k=2*i;
            mesh.TriangleIndices.Add(k-2);mesh.TriangleIndices.Add(k-1);mesh.TriangleIndices.Add(k);
            mesh.TriangleIndices.Add(k);mesh.TriangleIndices.Add(k-1);mesh.TriangleIndices.Add(k+1);
        }
        mesh.Freeze();
        var material=new DiffuseMaterial(tex);
        var group=new Model3DGroup();
        group.Children.Add(new AmbientLight(Colors.White));
        group.Children.Add(new GeometryModel3D(mesh,material));
        var viewport=new Viewport3DVisual
        {
            Viewport=new Rect(0,0,640,608),
            Camera=new PerspectiveCamera(new(0,0,600),new(0,0,-1),new(0,1,0),360/Math.PI*Math.Atan(320d/600))
        };
        viewport.Children.Add(new ModelVisual3D{Content=group});
        double x0=left?0:-width;
        var projection=new VisualBrush(viewport)
        {
            ViewboxUnits=BrushMappingMode.Absolute,
            Viewbox=new Rect(320+x0-2,304-height*.5-2,width+4,height+4),
            Stretch=Stretch.Fill
        };
        // Cast the shadow behind the actual contour, including the narrow throat.
        var shadow=new StreamGeometry();
        using(var g=shadow.Open())
        {
            double h=s.FullHeight,r=radius;
            g.BeginFigure(Screen(r,0),true,true);
            for(int i=1;i<=divisions;i++)g.LineTo(Screen(r+(300-2*r)*i/divisions,0),true,false);
            g.QuadraticBezierTo(Screen(300,0),Screen(300,r),true,true);
            g.LineTo(Screen(300,h-r),true,true);
            g.QuadraticBezierTo(Screen(300,h),Screen(300-r,h),true,true);
            for(int i=divisions-1;i>=0;i--)g.LineTo(Screen(r+(300-2*r)*i/divisions,h),true,false);
            g.QuadraticBezierTo(Screen(0,h),Screen(0,h-r),true,true);
            g.LineTo(Screen(0,r),true,true);
            g.QuadraticBezierTo(Screen(0,0),Screen(r,0),true,true);
        }
        d.At(0,4);
        foreach(var size in new[]{19,14,10,6,3})
            d.DrawGeometry(null,Edge("#07122249",size),shadow);
        d.Pop();
        d.DrawRectangle(projection,null,new(x0-2,-height*.5-2,width+4,height+4));
    }

    private static void SplitPage(DrawingContext d,Pose s,int skin,double width,double height,bool left,int hover,double time)
    {
        double t=Math.Clamp(s.Y.Value,0,1);
        double join=s.SplitJoin;
        double grow=s.HeightProgress;
        double gap=s.SplitGap;
        double split=94+s.LiveHeight+s.FoldHeight+6.5;
        double upper=(height-gap)*(.5+(split/s.FullHeight-.5)*grow);
        double lower=height-gap-upper;
        var p=Palette.All[skin];
        double radius=22+(p.Radius-22)*grow;
        var page=new DrawingGroup();
        using(var face=page.Open())Page(face,s,skin,left,hover,time);
        if(join>0)
        {
            d.Alpha(join);
            d.At(0,-height*.5);
            d.Shadow(0,0,300,s.FullHeight,p.Radius);
            d.Clip(0,0,300,s.FullHeight,p.Radius);
            Surface(d,skin,300,s.FullHeight,time);
            d.Pop();
            Border(d,skin,300,s.FullHeight,p.Radius);
            d.Pop();d.Pop();
        }
        void Section(bool done,double y,double h)
        {
            double reveal=Smooth(.656,.783,t);
            double corners=Math.Min(radius,h*.5);
            d.At(0,y);
            d.Alpha(1-join);
            d.Shadow(0,0,width,h,corners,9);
            d.Pop();
            d.Clip(0,done?-join*corners:0,width,h+join*corners,corners);
            d.Clip(0,0,width,h);
            if(reveal<1)
            {
                string tint=skin switch
                {
                    2=>done?"#14313A":"#1B352D",4=>done?"#2D3463":"#493475",
                    3=>done?"#EDF3E7":"#FFF3E5",_=>done?"#EBFAF5":"#EEF4FF"
                };
                d.Box(0,0,width,h,0,tint);
                d.Alpha(1-Smooth(.622,.674,t));
                double labels=Smooth(98,158,width);
                string ink=done?p.Done:p.Action;
                double mx=width*.5;
                d.Alpha(labels);
                d.Dot(mx-55,h*.5,14,done?p.Accent:p.Key);
                if(done)d.Icon("\uE73E",mx-55,h*.5,15,ink);
                else for(int j=0;j<4;j++)
                {
                    double amp=3+4*Math.Pow(Math.Sin(j*.79+time*4),2);
                    d.Line(mx-61+j*4,h*.5-amp,mx-61+j*4,h*.5+amp,ink,2.1);
                }
                d.Text(done?"已完成 · 未读":"进行中",mx-31,h*.5,done?12.8:14.2,p.Ink,650);
                d.Pop();
                d.Text(done?"1":s.Target.Count.ToString(),mx+54*labels,h*.5,16.8,ink,680,.5,Mono);
                d.Pop();
            }
            if(reveal>0)
            {
                d.Alpha(reveal);
                double section=done?s.FullHeight-split:split;
                double scale=Math.Min(width/300,h/section);
                d.At((width-300*scale)*.5,(h-section*scale)*.5);
                d.PushTransform(new ScaleTransform(scale,scale));
                d.At(0,done?-split:0);
                d.DrawDrawing(page);
                d.Pop();d.Pop();d.Pop();d.Pop();
            }
            d.Pop();d.Pop();
            d.Alpha(1-join);
            Border(d,skin,width,h,corners);
            d.Pop();d.Pop();
        }
        Section(true,height*.5-lower,lower);
        Section(false,-height*.5,upper);
    }

    private static void PixelPage(DrawingContext d,Pose s,int skin,bool left,int hover,double time)
    {
        double t=Math.Clamp(s.Y.Value,0,1);
        double height=s.FullHeight;
        double radius=Palette.All[skin].Radius;
        d.Alpha(Smooth(.56,.895,t));
        d.Shadow(0,0,300,height,radius);
        d.Pop();
        d.Clip(0,0,300,height,radius);
        var mask=PixelGrid(d,0,300,height,20,t,left,skin);
        d.PushClip(mask);
        Surface(d,skin,300,height,time);
        double front=300*(t-.29)/.455;
        d.PushOpacityMask(new LinearGradientBrush(Colors.Black,Colors.Transparent,0){
            MappingMode=BrushMappingMode.Absolute,
            StartPoint=new(left?front-93:393-front,0),
            EndPoint=new(left?front:300-front,0)
        });
        Page(d,s,skin,left,hover,time);
        d.Pop();d.Pop();d.Pop();
        d.Alpha(Smooth(.68,.94,t));
        Border(d,skin,300,height,radius);
        d.Pop();
    }

    // Coordinates determine the reveal order so a reversal retraces the same
    // tiles. The growing squares meet before the last light edge disappears.
    private static Geometry PixelGrid(DrawingContext d,double start,double width,double height,double unit,
        double t,bool left,int skin)
    {
        var mask=new GeometryGroup{FillRule=FillRule.Nonzero};
        int nx=(int)Math.Ceiling(width/unit),ny=(int)Math.Ceiling(height/unit);
        double dx=width/nx,dy=height/ny;
        var pal=Palette.All[skin];
        for(int i=0;i<nx;i++)
        for(int j=0;j<ny;j++)
        {
            int seed=(i*37+j*91+i*j*19+i*i*7+j*j*11)%103;
            double noise=seed/102d;
            double distance=i/(double)Math.Max(1,nx-1);
            double vertical=Math.Abs((j+.5)/ny-.5)*2;
            double threshold=.08+.455*distance+.137*vertical+.219*noise;
            double a=Smooth(threshold-.135,threshold+.072,t);
            if(a<.001)continue;
            double x=start+dx*((left?i:nx-i-1)+.5),y=dy*(j+.5);
            double q=Smooth(.23,1,a);
            if(a<1)
            {
                string shade=(seed%5) switch
                {
                    0=>pal.Action,1=>skin==1?"#53B7EB":pal.Done,
                    2=>skin==1?"#8B8AFA":pal.Sub,_=>skin==1?"#90BCFE":pal.Key
                };
                double size=.86*Math.Min(dx,dy)*Math.Sqrt(a);
                d.Alpha(.82*Smooth(.015,.38,a));
                d.Box(x-size*.5,y-size*.5,size,size,Math.Min(3,size*.24),shade);
                d.Pop();
            }
            if(q<=.001)continue;
            double w=(dx+.9)*q,h=(dy+.9)*q;
            mask.Children.Add(new RectangleGeometry(new(x-w/2,y-h/2,w,h),3*(1-q),3*(1-q)));
        }
        mask.Freeze();
        return mask;
    }

    private static void FourthRow(DrawingContext d,Pose s,int skin,Palette p,int id,int slot,bool hover,double time,
        double top,double visible,bool left)
    {
        if(visible<.2)return;
        double y=94+Math.Max(0,top);
        double q=Math.Clamp(visible/54,0,1);
        if(q>.99995)
        {
            d.At(0,94+top);
            Row(d,skin,p,id,slot,hover,time,0);
            d.Pop();
            return;
        }
        d.Clip(10,y,280,visible);
        d.At(0,y+(visible-54)*.5);
        double alpha=Smooth(.22,.91,q);
        double anchor=left?10:290;
        switch(s.Mode)
        {
            case Catalog.Hinge:
                d.PushTransform(new ScaleTransform(Math.Sin(q*Math.PI*.5),1,anchor,27));
                break;
            case Catalog.Split:
                d.Alpha((1-q)*.21);
                d.Box(10,1,280,52,16,p.Action);
                d.Pop();
                d.At(0,(top<0?-1:1)*14*(1-q));
                break;
            case Catalog.Pixel:
                d.PushClip(PixelGrid(d,10,280,54,10,q,left,skin));
                alpha=1;
                break;
            default:
                d.PushTransform(new ScaleTransform(.72+.28*q,.62+.38*q,anchor,27));
                break;
        }
        d.Alpha(alpha);
        Row(d,skin,p,id,slot,hover,time,0);
        d.Pop();d.Pop();d.Pop();d.Pop();
    }
}
