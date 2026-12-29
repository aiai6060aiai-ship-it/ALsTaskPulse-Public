// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace ALsTaskPulse;

// Sample the mounted WPF controls, including the running icon and the current
// scroll position. No window capture, second list, or bitmap of a previous task.
internal sealed partial class DockTransition(Skin palette,Views.DrawerView drawer,Border badge,Visual mark)
{
    private readonly Skin skin=palette;
    private static VisualBrush Source(Visual view)=>new(view)
    {
        AutoLayoutContent=false,ViewboxUnits=BrushMappingMode.Absolute,Stretch=Stretch.Fill
    };
    private readonly VisualBrush rows=Source(drawer.Root),digits=Source(badge),logo=LogoSource(mark);
    // A wing or a cloud may move beyond the nominal 30-unit square.
    // Sample a padded source without changing its scale on the projection.
    private static VisualBrush LogoSource(Visual mark)
    {
        var source=Source(mark);
        source.Viewbox=new Rect(-4,-4,38,38);
        return source;
    }
    private void DrawLogo(DrawingContext dc,double x,double y,double side)
    {
        double half=side*19/30;
        dc.DrawRectangle(logo,null,new Rect(x-half,y-half,2*half,2*half));
    }
    private readonly LinearGradientBrush fade=new(Colors.Black,Colors.Transparent,0){MappingMode=BrushMappingMode.Absolute};
    private static readonly Brush Anchor=Skin.ColorOf("#01000000");
    private CurvedPage? sheet;

    public Rect Draw(DrawingContext dc,MotionPreset mode,Rect small,Rect large,double t,bool left,bool badgeLogo,double viewportHeight)
    {
        if(mode.Continuous())return DrawContinuous(dc,mode,small,large,t,left,badgeLogo,viewportHeight);
        bool pixel=mode==MotionPreset.Pixel;
        double alpha=pixel?RevealMotion.Smooth(.026,.16,t):RevealMotion.Smooth(.03,.235,t);
        if(alpha<1)
        {
            dc.PushOpacity(1-alpha);
            Skin.DrawHalo(dc,small,15,skin);
            skin.DrawShell(dc,new(small,15,15));
            digits.Viewbox=new Rect(small.Size);
            dc.DrawRectangle(digits,null,small);
            if(badgeLogo)DrawLogo(dc,small.X+small.Width/2,small.Y+skin.BadgeMarkY,skin.BadgeMarkSize);
            dc.Pop();
        }
        // On a layered HWND the OS hit-tests alpha before WPF. Keep the common
        // hover point alive even while there are holes between the first tiles.
        dc.DrawEllipse(Anchor,null,new Point(small.X+small.Width/2,small.Y+small.Height/2),8,10);
        rows.Viewbox=new Rect(large.Size);
        dc.PushOpacity(alpha);
        double x=RevealMotion.Smooth(.015,.763,t);
        double f=pixel?RevealMotion.Smooth(.026,.39,t):Profile(t,0);
        double width=small.Width+(large.Width-small.Width)*(pixel?RevealMotion.Smooth(.01,.89,t):x);
        double edge=left?small.Left+(large.Left-small.Left)*x:small.Right+(large.Right-small.Right)*x;
        var outline=new Rect(left?edge:edge-width,small.Y+(large.Y-small.Y)*f,width,small.Height+(large.Height-small.Height)*f);
        if(pixel)
        {
            dc.PushTransform(new TranslateTransform(large.Left,large.Top));
            DrawPixels(dc,new Rect(large.Size),t,left);
            dc.Pop();
        }
        else
        {
            sheet??=new();
            sheet.Draw(dc,this,small,large,edge,width,t,left,skin.Radius);
        }
        dc.Pop();
        return outline;
    }

    private void Content(DrawingContext dc,Rect page)
    {
        dc.DrawRectangle(rows,null,page);
        DrawLogo(dc,skin.HeaderMarkX,skin.HeaderMarkY,skin.HeaderMarkSize);
    }
    private void DrawPixels(DrawingContext dc,Rect page,double t,bool left)
    {
        double r=skin.Radius;
        var round=new RectangleGeometry(page,r,r);
        dc.PushOpacity(RevealMotion.Smooth(.56,.895,t));
        Skin.DrawHalo(dc,page,r,skin);
        dc.Pop();
        dc.PushClip(round);
        var tiles=PixelTiles.Build(page.Width,page.Height,20,t,left,dc,skin);
        dc.PushClip(tiles);
        skin.DrawShell(dc,round);
        double front=page.Width*(t-.29)/.455;
        fade.StartPoint=new(left?front-93:page.Width+93-front,0);
        fade.EndPoint=new(left?front:page.Width-front,0);
        dc.PushOpacityMask(fade);
        Content(dc,page);
        dc.Pop();dc.Pop();dc.Pop();
    }

    private static double Profile(double t,double fromOuter)=>RevealMotion.Smooth(.045,.94,1.86*t-.81*fromOuter);

    // A fixed camera and a 40-strip live texture. Each column interpolates its
    // top and bottom independently, including when the taskbar or top of the
    // monitor prevents the handle and the expanded panel sharing a centre.
    private sealed class CurvedPage
    {
        private const int Divisions=40;
        private const double Eye=600,Half=320;
        private readonly MeshGeometry3D mesh=new();
        private readonly DrawingGroup face=new();
        private readonly DrawingBrush texture;
        private readonly Viewport3DVisual viewport;
        private readonly VisualBrush projection;
        private static readonly Color Light=Skin.ColorOf("#42FFFFFF").Color,Shade=Skin.ColorOf("#50233455").Color;
        private static readonly Brush ToLeft=Motion.Freeze(new LinearGradientBrush(Light,Shade,180)),
            ToRight=Motion.Freeze(new LinearGradientBrush(Light,Shade,0));
        private static readonly Pen[] Shadow=new[]{19,14,10,6,3}.Select(w=>
            Motion.Freeze(new Pen(Skin.ColorOf("#07122249"),w){LineJoin=PenLineJoin.Round})).ToArray();

        public CurvedPage()
        {
            var uv=new PointCollection();
            var indices=new Int32Collection();
            for(int i=0;i<=Divisions;i++)
            {
                double u=i/(double)Divisions;
                uv.Add(new(u,0));uv.Add(new(u,1));
                if(i==0)continue;
                int k=i*2;
                indices.Add(k-2);indices.Add(k-1);indices.Add(k);
                indices.Add(k);indices.Add(k-1);indices.Add(k+1);
            }
            mesh.TextureCoordinates=Motion.Freeze(uv);
            mesh.TriangleIndices=Motion.Freeze(indices);
            texture=new(face){ViewboxUnits=BrushMappingMode.Absolute,Stretch=Stretch.Fill};
            var model=new Model3DGroup();
            model.Children.Add(new AmbientLight(Colors.White));
            model.Children.Add(new GeometryModel3D(mesh,new DiffuseMaterial(texture)));
            viewport=new Viewport3DVisual
            {
                Camera=new PerspectiveCamera(new(0,0,Eye),new(0,0,-1),new(0,1,0),360/Math.PI*Math.Atan(Half/Eye))
            };
            viewport.Children.Add(new ModelVisual3D{Content=model});
            projection=Source(viewport);
        }
        public void Draw(DrawingContext dc,DockTransition dock,Rect small,Rect large,double edge,double width,
            double t,bool left,double radius)
        {
            double w=large.Width,h=large.Height,mid=large.Top+h/2;
            double bend=Math.Sin(Math.PI*RevealMotion.Smooth(0,.946,t));
            var page=new Rect(large.Size);
            var round=new RectangleGeometry(page,radius,radius);
            using(var ink=face.Open())
            {
                dock.skin.DrawShell(ink,round);
                ink.PushClip(round);
                dock.Content(ink,page);
                ink.PushOpacity(bend);
                ink.DrawRectangle(left?ToLeft:ToRight,null,page);
                ink.Pop();ink.Pop();
            }
            texture.Viewbox=page;
            Point3D Vertex(double u,double v)
            {
                double distance=left?u:1-u;
                double a=Profile(t,1-distance);
                double y=small.Top+v*small.Height;
                y+=(large.Top+v*h-y)*a;
                return new((left?1:-1)*distance*width,mid-y,-36*bend*Math.Sin(distance*Math.PI));
            }
            Point Screen(double x,double y)
            {
                var p=Vertex(x/w,y/h);
                double k=Eye/(Eye-p.Z);
                return new(edge+p.X*k,mid-p.Y*k);
            }
            var vertices=new Point3DCollection(2*(Divisions+1));
            for(int i=0;i<=Divisions;i++)
            {
                double u=i/(double)Divisions;
                vertices.Add(Vertex(u,0));vertices.Add(Vertex(u,1));
            }
            mesh.Positions=Motion.Freeze(vertices);
            viewport.Viewport=new Rect(0,0,Half*2,h+8);
            double start=left?0:-width;
            projection.Viewbox=new Rect(Half+start-2,2,width+4,h+4);
            var shape=new StreamGeometry();
            using(var g=shape.Open())
            {
                double r=radius;
                g.BeginFigure(Screen(r,0),true,true);
                for(int i=1;i<=Divisions;i++)g.LineTo(Screen(r+(w-2*r)*i/Divisions,0),true,false);
                g.QuadraticBezierTo(Screen(w,0),Screen(w,r),true,true);
                g.LineTo(Screen(w,h-r),true,true);
                g.QuadraticBezierTo(Screen(w,h),Screen(w-r,h),true,true);
                for(int i=Divisions-1;i>=0;i--)g.LineTo(Screen(r+(w-2*r)*i/Divisions,h),true,false);
                g.QuadraticBezierTo(Screen(0,h),Screen(0,h-r),true,true);
                g.LineTo(Screen(0,r),true,true);
                g.QuadraticBezierTo(Screen(0,0),Screen(r,0),true,true);
            }
            dc.PushTransform(new TranslateTransform(0,3));
            foreach(var pen in Shadow)dc.DrawGeometry(null,pen,shape);
            dc.Pop();
            dc.DrawRectangle(projection,null,new Rect(edge+start-2,large.Top-2,width+4,h+4));
        }
    }
}
