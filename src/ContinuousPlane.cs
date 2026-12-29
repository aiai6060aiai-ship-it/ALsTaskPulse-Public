// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using static ALsTaskPulse.RevealMotion;

namespace ALsTaskPulse;

internal sealed partial class DockTransition
{
    private Plane? plane;
    private static readonly Brush Bevel=Motion.Freeze(new LinearGradientBrush(
        Skin.ColorOf("#CFDCF1").Color,Skin.ColorOf("#7F94B2").Color,74));
    private void DrawPlane(DrawingContext dc,Stroke f,RectangleGeometry surface)
    {
        double w=f.W,h=f.H,k=f.Lift;
        var (sy,cy)=Math.SinCos(-f.Hand*k*.559);
        var (sp,cp)=Math.SinCos(-.243*k);
        var (sr,cr)=Math.SinCos(f.Hand*.136*k);
        // Increase camera distance for a full monitor of tasks so the
        // upper corners always stay clear of the camera.
        double eye=Math.Max(545,h*1.24);
        Point3D Rotate(double u,double v)
        {
            double x=u-w*.5,y=v-h*.5;
            double across=x*cy,away=-x*sy;
            double vertical=y*cp-away*sp,depth=y*sp+away*cp;
            return new(across*cr-vertical*sr,across*sr+vertical*cr,depth);
        }
        Point Project(Point3D a)
        {
            double z=eye/(eye-a.Z);
            return new(a.X*z,a.Y*z);
        }
        Point3D[] corners=[Rotate(0,0),Rotate(w,0),Rotate(w,h),Rotate(0,h)];
        var bounds=Rect.Empty;
        foreach(var corner in corners)bounds.Union(Project(corner));
        double scale=Math.Min(1,Math.Min(w/bounds.Width,h/bounds.Height));
        double dx=-scale*(bounds.X+bounds.Width*.5)-f.Hand*(w-scale*bounds.Width)*.28;
        double dy=-scale*(bounds.Y+bounds.Height*.5);
        Point Map(double x,double y)
        {
            var p=Project(Rotate(x,y));
            return new(w*.5+dx+p.X*scale,h*.5+dy+p.Y*scale);
        }
        var outline=ProfilePath(w,h,f.Radius,Map);
        double lift=Smooth(.004,.185,k);
        Cast(dc,f,outline,lift);
        dc.PushOpacity(lift);
        dc.PushTransform(new TranslateTransform(-f.Hand*2.4*k,3.64*k));
        dc.DrawGeometry(Bevel,null,outline);
        dc.Pop();dc.Pop();
        plane??=new();
        using(var face=plane.Face.Open())
        {
            face.PushClip(surface);
            DrawFace(face,f,surface);
            face.Pop();
        }
        // Translate in screen space after perspective division. The four
        // vertices, outline and upright marks share the exact same camera.
        var points=new Point3DCollection(4);
        foreach(var p in corners)
        {
            double a=1-p.Z/eye;
            points.Add(new(scale*p.X+dx*a,-scale*p.Y-dy*a,p.Z));
        }
        plane.Draw(dc,surface.Rect,eye,points);
        dc.PushOpacity(lift);
        dc.DrawGeometry(null,new Pen(skin.FrameBrush,1.1),outline);
        dc.Pop();
        dc.PushClip(outline);
        DrawPins(dc,f,Map);
        dc.Pop();
    }

    // A rigid rectangle needs two triangles. Retain its WPF material and
    // camera for the whole gesture, also when the pointer reverses.
    private sealed class Plane
    {
        public readonly DrawingGroup Face=new();
        private readonly DrawingBrush texture;
        private readonly MeshGeometry3D mesh=new()
        {
            TriangleIndices=Motion.Freeze(new Int32Collection{0,3,1,1,3,2}),
            TextureCoordinates=Motion.Freeze(new PointCollection{new(0,0),new(1,0),new(1,1),new(0,1)})
        };
        private readonly PerspectiveCamera camera=new();
        private readonly Viewport3DVisual scene=new();
        private readonly VisualBrush output;
        public Plane()
        {
            texture=new(Face){ViewboxUnits=BrushMappingMode.Absolute,Stretch=System.Windows.Media.Stretch.Fill};
            var group=new Model3DGroup();
            group.Children.Add(new AmbientLight(Colors.White));
            group.Children.Add(new GeometryModel3D(mesh,new DiffuseMaterial(texture)));
            scene.Camera=camera;
            scene.Children.Add(new ModelVisual3D{Content=group});
            output=Source(scene);
        }
        public void Draw(DrawingContext dc,Rect rect,double eye,Point3DCollection vertices)
        {
            mesh.Positions=Motion.Freeze(vertices);
            texture.Viewbox=rect;
            const double margin=3;
            var view=new Rect(0,0,rect.Width+2*margin,rect.Height+2*margin);
            camera.Position=new(0,0,eye);
            camera.FieldOfView=360/Math.PI*Math.Atan(view.Width*.5/eye);
            scene.Viewport=view;output.Viewbox=view;
            view.Offset(-margin,-margin);
            dc.DrawRectangle(output,null,view);
        }
    }
}
