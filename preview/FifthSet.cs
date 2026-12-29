// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // Each treatment samples the same page at the current animation time.
    // Keep its native layout even while the page turns, twists or peels.
    private static void DrawFifthSet(DrawingContext d,Pose s,int skin,Rect r,double cx,double cy,
        bool left,int hover,double time)
    {
        double t=Math.Clamp(s.X.Value,0,1);
        double h=s.FullHeight,radius=Palette.All[skin].Radius;
        if(t>=.975)
        {
            d.At(cx-150,cy-h/2);
            SheetFace(d,s,skin,left,hover,time);
            d.Pop();
            return;
        }

        double appear=Smooth(.018,s.Mode==Catalog.Trace?.215:.172,t);
        if(appear<1)
        {
            d.At(cx+(left?-159:117),cy-42);
            d.Alpha(1-appear);
            d.PushTransform(new ScaleTransform(1-.1*appear,1-.15*appear,21,42));
            d.Shadow(0,0,42,84,15);
            d.Clip(0,0,42,84,15);
            Handle(d,s,skin,42,84,time,1-Smooth(0,.95,appear));
            d.Pop();
            Border(d,skin,42,84,15);
            d.Pop();d.Pop();d.Pop();
        }
        if(appear<=0)return;
        var page=new DrawingGroup();
        using(var face=page.Open())
        {
            face.Clip(0,0,300,h,radius);
            Page(face,s,skin,left,hover,time);
            face.Pop();
            Border(face,skin,300,h,radius);
        }
        d.Alpha(appear);
        d.At(cx-150,cy-h/2);
        switch(s.Mode)
        {
            case Catalog.Louvers:
                Venetian(d,page,h,t,left,skin);
                break;
            case Catalog.Trace:
                LightOutline(d,page,h,t,left,skin);
                break;
            case Catalog.Vortex:
                d.At(r.X-cx+150+r.Width/2,h/2);
                Whirlpool(d,page,r.Width,r.Height,h,t,left,skin);
                d.Pop();
                break;
            case Catalog.Curl:
                TurnCorner(d,page,300,h,t,left,skin,false);
                break;
        }
        d.Pop();d.Pop();
    }

    // The coordinates already include perspective. Use an orthographic camera
    // to keep the mesh, the shadow and the original 300 DIP face registered.
    private static void TexturedMesh(DrawingContext d,Drawing face,double h,MeshGeometry3D mesh,Rect target)
    {
        mesh.Freeze();
        var brush=new DrawingBrush(face)
        {
            ViewboxUnits=BrushMappingMode.Absolute,
            Viewbox=new Rect(0,0,300,h),Stretch=Stretch.Fill
        };
        var mat=new DiffuseMaterial(brush);
        var group=new Model3DGroup();
        group.Children.Add(new AmbientLight(Colors.White));
        group.Children.Add(new GeometryModel3D(mesh,mat){BackMaterial=mat});
        var scene=new Viewport3DVisual
        {
            Camera=new OrthographicCamera(new(0,0,700),new(0,0,-1),new(0,1,0),target.Width),
            Viewport=new Rect(0,0,target.Width,target.Height)
        };
        scene.Children.Add(new ModelVisual3D{Content=group});
        var render=new VisualBrush(scene)
        {
            ViewboxUnits=BrushMappingMode.Absolute,Viewbox=new Rect(target.Size),Stretch=Stretch.Fill
        };
        d.DrawRectangle(render,null,target);
    }
    private static void FaceQuad(MeshGeometry3D mesh,int topLeft,int bottomLeft,int topRight,int bottomRight)
    {
        var ix=mesh.TriangleIndices;
        ix.Add(topLeft);ix.Add(bottomLeft);ix.Add(topRight);
        ix.Add(topRight);ix.Add(bottomLeft);ix.Add(bottomRight);
    }

    // Q · Each leaf has its own hinge, foreshortening and leading edge.
    // The later leaves start edge-on, with only the thin painted bevel showing.
    private static void Venetian(DrawingContext d,Drawing page,double h,double t,bool left,int skin)
    {
        const int count=8;
        const double pitch=300d/count;
        var mesh=new MeshGeometry3D();
        var ink=new DrawingGroup();
        double merge=Smooth(.655,.939,t);
        d.Alpha(merge);
        d.Shadow(0,0,300,h,Palette.All[skin].Radius);
        d.Pop();
        using(var shade=ink.Open())
        {
            shade.DrawDrawing(page);
            for(int i=0;i<count;i++)
            {
                double order=(left?i:count-1-i)/(double)(count-1);
                double phase=t-.514*order;
                double lift=Smooth(-.085,.252,phase);
                if(lift<.002)continue;
                double roll=Smooth(.035,.445,phase);
                double angle=(1-roll)*1.525;
                var (sn,cs)=Math.SinCos(angle);
                double x=(i+.5)*pitch;
                double half=(pitch/2)*cs;
                double height=(.13+.87*lift)*h;
                double skew=sn*pitch*.5/480*(left?1:-1);
                double a=height/(1+skew),b=height/(1-skew);
                double x1=x-half/(1+skew),x2=x+half/(1-skew);
                if(roll<1)
                {
                    double w=x2-x1;
                    double bevel=sn*2.3;
                    d.Alpha((1-merge)*lift);
                    d.Shadow(x1,h*.5-height*.5,w,height,Math.Min(4,w*.5),5);
                    d.Pop();
                    d.Alpha(sn*lift);
                    d.Box(left?x1-bevel:x2-.15,(h-height)*.5,bevel+.18,height,bevel/2,
                        Tint(Palette.All[skin].Action,Palette.All[skin].Done,90));
                    d.Pop();
                    shade.Alpha(sn*.78);
                    shade.Box(i*pitch,0,pitch,h,0,Tint("#622B448B","#99FFFFFF",left?0:180));
                    shade.Pop();
                }
                int k=mesh.Positions.Count;
                void Column(double px,double extent,double u)
                {
                    mesh.Positions.Add(new(px-150,extent/2,0));
                    mesh.Positions.Add(new(px-150,-extent/2,0));
                    mesh.TextureCoordinates.Add(new(u,0));
                    mesh.TextureCoordinates.Add(new(u,1));
                }
                Column(x1,a,i/(double)count);
                Column(x2,b,(i+1d)/count);
                FaceQuad(mesh,k,k+1,k+2,k+3);
            }
        }
        if(mesh.Positions.Count>0)TexturedMesh(d,ink,h,mesh,new Rect(-2,-14,304,h+28));
    }

    // R · Measure distance along the two halves of a rounded rectangle. The
    // two pen tips keep their speed through the bends and meet at the far edge.
    private static void LightOutline(DrawingContext d,Drawing page,double h,double t,bool left,int skin)
    {
        var pal=Palette.All[skin];
        double r=pal.Radius;
        double lead=Smooth(.023,.73,t),solid=Smooth(.42,.91,t);
        double half=h*.5-r,across=300-2*r,corner=r*Math.PI/2;
        double length=2*(half+corner)+across;
        Point Along(double u,int side)
        {
            double s=Math.Clamp(u,0,length);
            double x,y;
            if(s<=half){x=0;y=s;}
            else if(s<=half+corner)
            {
                double a=(s-half)/r;
                x=r*(1-Math.Cos(a));y=half+r*Math.Sin(a);
            }
            else if(s<=half+corner+across){x=r+s-half-corner;y=h*.5;}
            else if(s<=half+2*corner+across)
            {
                double a=(s-half-corner-across)/r;
                x=300-r+r*Math.Sin(a);y=half+r*Math.Cos(a);
            }
            else{x=300;y=length-s;}
            return new Point(left?x:300-x,h*.5+side*y);
        }
        d.Alpha(solid);d.Shadow(0,0,300,h,r);d.Pop();
        d.Alpha(.38*Smooth(.08,.38,t)*(1-solid));
        d.Box(0,0,300,h,r,pal.Key,"#D0FFFFFF",1.2);
        d.Pop();
        double front=470*Smooth(.194,.895,t)-10;
        var mask=new LinearGradientBrush(Colors.Black,Colors.Transparent,0)
        {
            MappingMode=BrushMappingMode.Absolute,
            StartPoint=new(left?front-146:446-front,0),EndPoint=new(left?front:300-front,0)
        };
        d.PushOpacityMask(mask);d.DrawDrawing(page);d.Pop();
        string blue=skin==1?"#3757FF":pal.Action;
        string mint=skin==1?"#08ADBF":pal.Done;
        double head=lead*length;
        foreach(int side in new[]{-1,1})
        {
            string c=side<0?blue:mint;
            var wire=new StreamGeometry();
            using(var path=wire.Open())
            {
                path.BeginFigure(Along(0,side),false,false);
                for(int i=1;i<=96;i++)path.LineTo(Along(head*i/96,side),true,true);
            }
            d.Alpha(1-Smooth(.69,.92,t));
            d.Alpha(.12);d.DrawGeometry(null,Edge(c,7),wire);d.Pop();
            d.Alpha(.78);d.DrawGeometry(null,Edge(c,1.7),wire);d.Pop();
            d.DrawGeometry(null,Edge("#DFFFFFFF",.76),wire);
            for(int j=0;j<22;j++)
            {
                double k=1-j/22d;
                var a=Along(head-j*4,side);
                var b=Along(head-(j+1)*4,side);
                d.Alpha(k*k);
                d.Line(a.X,a.Y,b.X,b.Y,c,1.8+1.7*k);
                d.Pop();
            }
            var tip=Along(head,side);
            d.DrawEllipse(Glow(side<0?"#AB858CFF":"#AC72F7F2"),null,tip,16,16);
            d.Dot(tip.X,tip.Y,4.8,"#FFFFFF",c,1.5);
            d.Line(tip.X-7,tip.Y,tip.X+7,tip.Y,"#FAFFFFFF",1.2);
            d.Line(tip.X,tip.Y-7,tip.X,tip.Y+7,"#FAFFFFFF",1.2);
            d.Pop();
        }
    }

    // S · Twist by radius rather than rotating the whole page. The centre
    // turns faster than the perimeter. Equal radii stay together so the
    // material keeps its ordering when the user reverses the gesture.
    private static void Whirlpool(DrawingContext d,Drawing page,double w,double h,double fullHeight,
        double t,bool left,int skin)
    {
        double hand=left?-1:1;
        double spin=3.12*(1-Smooth(.10,.94,t));
        double tilt=Math.Min(Math.PI/4,spin*(.255+1.15*Math.Exp(-2.68)));
        double fit=1/(Math.Cos(tilt)+Math.Sin(tilt));
        double swirl=Math.Sin(Math.PI*Smooth(.02,.948,t));
        double landing=Smooth(.754,.95,t);
        var pal=Palette.All[skin];
        Point Warp(double u,double v)
        {
            double a=2*u-1,b=2*v-1;
            double theta=hand*spin*(.255+1.15*Math.Exp(-2.68*(a*a+b*b)));
            var (sn,cs)=Math.SinCos(theta);
            return new((a*cs-b*sn)*w*.5*fit,(a*sn+b*cs)*h*.5*fit);
        }
        d.Alpha(landing);d.Shadow(-w/2,-h/2,w,h,pal.Radius);d.Pop();
        var mesh=new MeshGeometry3D();
        const int cols=36,rows=48;
        for(int i=0;i<=rows;i++)
        for(int j=0;j<=cols;j++)
        {
            double u=(double)j/cols,v=(double)i/rows;
            var xy=Warp(u,v);
            mesh.Positions.Add(new(xy.X,-xy.Y,0));
            mesh.TextureCoordinates.Add(new(u,v));
            if(j>0&&i>0)
            {
                int end=i*(cols+1)+j;
                FaceQuad(mesh,end-cols-2,end-1,end-cols-1,end);
            }
        }

        // Project the rounded silhouette as well as the task surface.
        var outline=new StreamGeometry();
        using(var g=outline.Open())
        {
            double radius=pal.Radius;
            for(int i=0;i<4;i++)
            {
                double cx=i is 0 or 1?300-radius:radius;
                double cy=i is 1 or 2?fullHeight-radius:radius;
                double angle=(i-1)*Math.PI/2;
                for(int j=0;j<=8;j++)
                {
                    double a=angle+j*Math.PI/16;
                    var p=Warp((cx+radius*Math.Cos(a))/300,(cy+radius*Math.Sin(a))/fullHeight);
                    if(i==0&&j==0)g.BeginFigure(p,true,true);
                    else g.LineTo(p,true,true);
                }
                int next=(i+1)%4;
                double endX=(next is 0 or 1?300-radius:radius)-cx;
                double endY=(next is 1 or 2?fullHeight-radius:radius)-cy;
                for(int j=1;j<28;j++)
                {
                    double x=cx+radius*Math.Cos(i*Math.PI/2)+endX*j/28;
                    double y=cy+radius*Math.Sin(i*Math.PI/2)+endY*j/28;
                    g.LineTo(Warp(x/300,y/fullHeight),true,true);
                }
            }
        }
        d.Alpha(1-landing);
        d.At(0,4);
        foreach(int n in new[]{18,12,7,3})
            d.DrawGeometry(null,Edge("#0C263863",n),outline);
        d.Pop();d.Pop();
        var texture=new DrawingGroup();
        using(var face=texture.Open())
        {
            face.DrawDrawing(page);
            face.Clip(0,0,300,fullHeight,pal.Radius);
            face.Alpha(swirl);
            face.DrawEllipse(Glow(skin is 2 or 4?"#9913122B":"#6B7590D4"),null,new(150,fullHeight/2),136,fullHeight*.43);
            face.Pop();face.Pop();
        }
        TexturedMesh(d,texture,fullHeight,mesh,new Rect(-w/2-3,-h/2-3,w+6,h+6));

        // Two short, tapered arcs carry the direction of rotation past the corners.
        d.Alpha(swirl*swirl);
        for(int i=0;i<2;i++)
        {
            string color=i==0?pal.Action:skin==1?"#139EBF":pal.Done;
            Point Tip(double q)
            {
                double a=Math.PI*i+hand*(spin*.91+q*1.86-.94);
                return new(Math.Cos(a)*(w*.46+5+q*4),Math.Sin(a)*(h*.46+5+q*4));
            }
            for(int j=0;j<32;j++)
            {
                var a=Tip(j/32d);var b=Tip((j+1)/32d);
                d.Alpha(.78*Math.Pow(1-j/32d,1.6));
                d.Line(a.X,a.Y,b.X,b.Y,color,2.7-j*.069);
                d.Pop();
            }
            var p=Tip(0);
            d.DrawEllipse(Glow("#83FFFFFF"),null,p,10,10);
            d.Dot(p.X,p.Y,3.5,color,"#E9FFFFFF",1.1);
        }
        d.Pop();
    }

    // T · The advancing diagonal is the fold axis. Reflect the back of the
    // sheet about that axis, then cast its shadow onto the exposed front.
    private static void TurnCorner(DrawingContext d,Drawing page,double w,double h,double t,bool left,int skin,bool row)
    {
        var pal=Palette.All[skin];
        double r=row?6:pal.Radius;
        double nx=(left?1:-1)*.84,ny=Math.Sqrt(1-nx*nx);
        double ox=left?0:w;
        double length=w*Math.Abs(nx)+h*ny;
        double u=Smooth(.02,.952,t);
        double cut=length*(1-Math.Pow(1-u,row?1.2:1.62));
        if(cut<=.01)return;
        if(cut>=length-.1)
        {
            if(!row)d.Shadow(0,0,w,h,r);
            d.DrawDrawing(page);return;
        }
        Point Plane(double a,double b=0)=>new(ox+nx*a-ny*b,ny*a+nx*b);
        double reach=w+h+40;
        var front=new StreamGeometry();
        using(var g=front.Open())
        {
            g.BeginFigure(Plane(-30,-reach),true,true);
            g.LineTo(Plane(cut,-reach),true,false);
            g.LineTo(Plane(cut,reach),true,false);
            g.LineTo(Plane(-30,reach),true,false);
        }
        var reflect=new MatrixTransform(1-2*nx*nx,-2*nx*ny,-2*nx*ny,1-2*ny*ny,
            2*(cut+ox*nx)*nx,2*(cut+ox*nx)*ny);
        var back=new RectangleGeometry(new Rect(0,0,w,h),r,r,reflect);
        double radius=Math.Min(row?12:39,Math.Min(cut,length-cut)*.62);
        d.PushClip(front);
        if(!row)d.Shadow(0,0,w,h,r);
        d.DrawDrawing(page);
        d.Clip(0,0,w,h,r);
        for(int i=5;i>=1;i--)
        {
            double shift=i*radius*.085;
            d.At(-nx*shift,-ny*shift+shift*.38);
            d.DrawGeometry(Fill("#0E17203B"),null,back);
            d.Pop();
        }
        string[] paper=skin switch
        {
            2=>["#203D38","#356058","#83BEB0","#376E66","#143831"],
            3=>["#EADCCA","#F7F0E7","#FFFFFF","#E2D1BC","#BAA68C"],
            4=>["#53408A","#8061BD","#DCD5FF","#9A7ACE","#493278"],
            _=>["#C2D6F6","#E3EEFF","#FFFFFF","#BED6FA","#839FCE"]
        };
        var sheen=new LinearGradientBrush
        {
            MappingMode=BrushMappingMode.Absolute,StartPoint=Plane(cut-3.5*radius),EndPoint=Plane(cut)
        };
        double[] stops=[0,.59,.851,.965,1];
        for(int j=0;j<stops.Length;j++)sheen.GradientStops.Add(new(Ink.Color(paper[j]),stops[j]));
        d.DrawGeometry(sheen,Edge("#ADFFFFFF",.9),back);
        if(!row)
        {
            d.PushClip(back);
            d.PushTransform(reflect);
            d.Alpha(.26*Smooth(62,112,length-cut));
            double x=left?w-60:22;
            d.Box(x,h-60,38,38,11,pal.Action);
            d.At(x+9,h-51);d.DrawGeometry(null,Edge("#FFFFFF",2.2),Pulse);d.Pop();
            d.Pop();d.Pop();d.Pop();
        }
        var begin=Plane(cut-.9,-reach);
        var end=Plane(cut-.9,reach);
        d.Line(begin.X,begin.Y,end.X,end.Y,"#C0FFFFFF",1.35);
        d.Pop();d.Pop();
    }

    private static void FifthRow(DrawingContext d,Pose s,int skin,Palette pal,int id,int slot,bool hover,
        double time,double top,double visible,bool left)
    {
        if(visible<=.1)return;
        double q=Math.Clamp(visible/54,0,1);
        if(q>.99995)
        {
            d.At(0,94+top);Row(d,skin,pal,id,slot,hover,time,0);d.Pop();
            return;
        }
        var art=new DrawingGroup();
        using(var face=art.Open())
        {
            face.At(-10,0);Row(face,skin,pal,id,slot,hover,time,0);face.Pop();
        }
        double y=94+Math.Max(0,top);
        d.Clip(10,y,280,visible);
        d.At(10,y+(visible-54)*.5);
        switch(s.Mode)
        {
            case Catalog.Louvers:
                for(int i=0;i<8;i++)
                {
                    double turn=Smooth(.05+.065*i,.51+.065*i,q);
                    if(turn<=0)continue;
                    double x=35*(left?i:7-i);
                    d.PushTransform(new ScaleTransform(Math.Sin(turn*Math.PI/2),1,x+17.5,27));
                    d.Clip(x,0,35,54);
                    d.DrawDrawing(art);
                    d.Pop();d.Pop();
                }
                break;
            case Catalog.Trace:
                double width=280*Smooth(.01,.96,q),front=left?width:280-width;
                d.Clip(left?0:front,0,width,54);
                d.DrawDrawing(art);
                d.Pop();
                d.Alpha(Math.Sin(q*Math.PI));
                d.Line(front,17,front,37,pal.Action,1.65);
                d.Dot(front,27,3,"#FFFFFF",pal.Action,1);
                d.Pop();
                break;
            case Catalog.Vortex:
                d.Alpha(Smooth(.19,.78,q));
                d.PushTransform(new RotateTransform((left?-1:1)*19*(1-q)*(top<0?-1:1),140,27));
                d.PushTransform(new ScaleTransform(.5+.5*q,.58+.42*q,140,27));
                d.DrawDrawing(art);
                d.Pop();d.Pop();d.Pop();
                break;
            case Catalog.Curl:
                TurnCorner(d,art,280,54,q,left,skin,true);
                break;
        }
        d.Pop();d.Pop();
    }
}
