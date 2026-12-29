// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // Both the interactive player and the two GIFs use the same live task art.
    private static void DrawSixthSet(DrawingContext d,Pose s,int skin,Rect bounds,double cx,double cy,
        bool left,int hover,double time)
    {
        double t=Math.Clamp(s.X.Value,0,1),h=s.FullHeight;
        double x=cx-150,y=cy-h/2;
        if(t>=.964)
        {
            d.At(x,y);SheetFace(d,s,skin,left,hover,time);d.Pop();
            return;
        }
        double start=Smooth(.023,s.Mode==Catalog.Orbit?.225:.166,t);
        if(start<1)
        {
            d.At(cx+(left?-159:117),cy-42);
            d.Alpha(1-start);
            d.PushTransform(new ScaleTransform(1-.09*start,1-.18*start,21,42));
            d.Shadow(0,0,42,84,15);
            d.Clip(0,0,42,84,15);
            Handle(d,s,skin,42,84,time,1-Smooth(.12,.95,start));
            d.Pop();
            Border(d,skin,42,84,15);
            d.Pop();d.Pop();d.Pop();
        }
        if(start<=0)return;
        var p=Palette.All[skin];
        var page=new DrawingGroup();
        using(var g=page.Open())
        {
            g.Clip(0,0,300,h,p.Radius);
            Page(g,s,skin,left,hover,time);
            g.Pop();
            Border(g,skin,300,h,p.Radius);
        }
        d.Alpha(start);
        switch(s.Mode)
        {
            case Catalog.Zip:
                d.At(bounds.X,bounds.Y);
                ZippedPanel(d,page,p,bounds.Width,bounds.Height,h,t,left);
                break;
            case Catalog.Lens:
                d.At(bounds.X,bounds.Y);
                GlassPanel(d,page,skin,bounds.Width,bounds.Height,h,t,left);
                break;
            case Catalog.Orbit:
                d.At(x,y);
                OrbitalPanel(d,page,s,skin,t,left);
                break;
            default:
                d.At(x,y);
                PuzzlePanel(d,page,p,h,t,left);
                break;
        }
        d.Pop();d.Pop();
    }

    // U · The two webs share the same path behind the runner. In front of it
    // they diverge, with the teeth tangent to the moving edges of the fabric.
    private static void ZippedPanel(DrawingContext d,Drawing page,Palette p,double w,double h,double full,
        double t,bool left)
    {
        const int segments=40;
        double travel=Smooth(.135,.88,t);
        double slide=.036+.92*travel;
        double split=.5+4.5/full;
        double joint=h*split;
        double span=Math.Min(99,h*.265)*Smooth(.018,.35,t)*(1-Smooth(.34,.865,t));
        double detail=Smooth(.06,.242,t)*(1-Smooth(.776,.94,t));
        double closed=Smooth(.635,.933,t);
        double GapAt(double q)
        {
            double v=Math.Clamp((q-slide)/Math.Max(.01,1-slide),0,1);
            return span*v*v*(1.84-.84*v);
        }
        double X(double q)=>(left?q:1-q)*w;
        d.Alpha(closed);d.Shadow(0,0,w,h,p.Radius);d.Pop();
        var mesh=new MeshGeometry3D();
        foreach(int side in new[]{-1,1})
        {
            var shape=new StreamGeometry();
            using(var path=shape.Open())
            {
                double a=side<0?0:h;
                path.BeginFigure(new Point(0,a),true,true);
                path.LineTo(new(w,a),true,false);
                for(int i=segments;i>=0;i--)
                {
                    double u=i/(double)segments;
                    path.LineTo(new(u*w,joint+side*GapAt(left?u:1-u)),true,true);
                }
            }
            d.Alpha(1-closed);
            d.At(0,3);
            d.DrawGeometry(Fill("#17162B55"),Edge("#0C192853",9),shape);
            d.DrawGeometry(null,Edge("#0C192853",4),shape);
            d.Pop();d.Pop();
            for(int i=0;i<=segments;i++)
            {
                double u=i/(double)segments;
                double opening=GapAt(left?u:1-u);
                int n=mesh.Positions.Count;
                double top=side<0?0:joint+opening;
                double bottom=side<0?joint-opening:h;
                mesh.Positions.Add(new((u-.5)*w,h/2-top,0));
                mesh.Positions.Add(new((u-.5)*w,h/2-bottom,0));
                mesh.TextureCoordinates.Add(new(u,side<0?0:split));
                mesh.TextureCoordinates.Add(new(u,side<0?split:1));
                if(i>0)FaceQuad(mesh,n-2,n-1,n,n+1);
            }
        }
        TexturedMesh(d,page,full,mesh,new Rect(-1,-1,w+2,h+2));
        if(detail<.001)return;
        d.Alpha(detail);
        d.Clip(0,0,w,h,Math.Min(15,p.Radius));
        foreach(int side in new[]{-1,1})
        {
            Point Rim(double q)=>new(X(q),joint+side*(GapAt(q)+3.8));
            var rail=new StreamGeometry();
            using(var path=rail.Open())
            {
                double origin=Math.Max(0,slide-48/w);
                path.BeginFigure(Rim(origin),false,false);
                for(int i=1;i<=48;i++)path.LineTo(Rim(origin+(1-origin)*i/48),true,true);
            }
            d.Alpha(.62);
            d.DrawGeometry(null,Edge("#6B253E7C",9),rail);
            d.DrawGeometry(null,Edge("#E4F4FF",5.4),rail);
            d.DrawGeometry(null,Edge("#7798DE",1.45),rail);
            d.Pop();
            for(double a=side<0?2:5.5;a<w;a+=7)
            {
                double q=a/w,alpha=Smooth(-55,-11,a-slide*w);
                if(alpha<=0)continue;
                var start=Rim(Math.Max(0,q-.008));var end=Rim(Math.Min(1,q+.008));
                double angle=Math.Atan2(end.Y-start.Y,end.X-start.X)*180/Math.PI;
                if(!left)angle-=180;
                d.At(X(q),joint+side*(GapAt(q)+1.95));
                d.PushTransform(new RotateTransform(angle));
                d.Alpha(alpha);
                d.Box(-1.48,-2.95,2.96,5.9,1,"#7195D4","#485F9C",.45);
                d.Box(-1.15,-2.5,2.3,3.9,.8,Tint("#FFFFFF","#ACC7FB",25));
                d.Pop();d.Pop();d.Pop();
            }
        }
        d.Pop();
        d.At(X(slide),joint);
        d.PushTransform(new ScaleTransform((left?1:-1)*Math.Min(w/100,1),Math.Min(w/100,1)));
        d.Shadow(-10,-10,21,20,6,5);
        d.Box(-11,-11,23,22,7,Tint("#FFFFFF","#AEC3EE",65),"#7792BF",1);
        d.Box(-7,-7,15,14,4,p.Action,"#FAFFFFFF");
        d.PushTransform(new RotateTransform(-24+12*travel));
        d.Box(-33,-3.5,34,11,5.5,"#5F2A3B66");
        d.Box(-34,-5,34,11,5.5,Tint("#F4F9FF","#ABC6F6",80),"#7A93C0",.9);
        d.Box(-29,-2.1,17,5,2.5,"#829FD1","#F3FFFFFF",1);
        d.Pop();
        d.Dot(0,0,3.4,"#FFFFFF","#B1C8F6",1);
        d.Pop();d.Pop();d.Pop();
    }

    // V · The sampling grid stays on the glass. Radial displacement in the
    // texture coordinates magnifies the centre without breaking the rim.
    private static void GlassPanel(DrawingContext d,Drawing page,int skin,double w,double h,double full,
        double t,bool left)
    {
        var p=Palette.All[skin];
        double flat=Smooth(.522,.935,t);
        double power=(1-flat)*Smooth(.04,.252,t);
        double radius=p.Radius+(Math.Min(w,h)/2-p.Radius)*(1-flat);
        double cx=w/2,cy=h/2;
        double originX=left?0:300-w,originY=(full-h)/2;
        d.Shadow(0,0,w,h,radius);
        var mesh=new MeshGeometry3D();
        const int nx=32,ny=40;
        for(int j=0;j<=ny;j++)
        for(int i=0;i<=nx;i++)
        {
            double u=(double)i/nx,v=(double)j/ny,x=2*u-1,y=2*v-1;
            double r2=x*x+y*y;
            double k=1-.39*power*Math.Pow(Math.Max(0,1-r2),1.35);
            double xSample=originX+cx*(1+x*k),ySample=originY+cy*(1+y*k);
            mesh.Positions.Add(new(x*cx,-y*cy,0));
            mesh.TextureCoordinates.Add(new(xSample/300,ySample/full));
            if(i>0&&j>0)
            {
                int n=j*(nx+1)+i;
                FaceQuad(mesh,n-nx-2,n-1,n-nx-1,n);
            }
        }
        d.Clip(0,0,w,h,radius);
        TexturedMesh(d,page,full,mesh,new Rect(-1,-1,w+2,h+2));
        d.Alpha(1-flat);
        var refraction=new RadialGradientBrush
        {
            Center=new Point(.5,.5),GradientOrigin=new Point(.5,.5),RadiusX=.51,RadiusY=.51
        };
        refraction.GradientStops.Add(new(Colors.Transparent,.53));
        refraction.GradientStops.Add(new(Ink.Color("#1C9DCAFF"),.74));
        refraction.GradientStops.Add(new(Ink.Color("#535A80C5"),.86));
        refraction.GradientStops.Add(new(Ink.Color("#927CE4FF"),.941));
        refraction.GradientStops.Add(new(Ink.Color("#EEFFFFFF"),1));
        d.Box(0,0,w,h,0,refraction);
        d.DrawEllipse(Glow("#A5A9F3FF"),null,new(w*.83,h*.74),.35*w,.28*h);
        d.DrawEllipse(Glow("#8CBB9FFF"),null,new(w*.2,h*.84),.34*w,.25*h);
        d.Box(2.4,2.4,w-4.8,h-4.8,radius-2.4,(Brush?)null,"#D5FFFFFF",2.5);
        d.Box(6,6,w-12,h-12,Math.Max(1,radius-6),(Brush?)null,"#65719AE4",1.1);
        void Reflex(double start,double length,double scale,string color,double thickness)
        {
            var ray=new StreamGeometry();
            using(var g=ray.Open())
            {
                Point At(double a)=>new(cx+cx*scale*Math.Cos(a),cy+cy*scale*Math.Sin(a));
                g.BeginFigure(At(start),false,false);
                for(int i=1;i<=28;i++)g.LineTo(At(start+length*i/28),true,true);
            }
            d.DrawGeometry(null,Edge(color,thickness),ray);
        }
        double shift=.42*(t-.5);
        Reflex(3.55+shift,.87,.859,"#93FFFFFF",6.5);
        Reflex(3.56+shift,.56,.873,"#FAFFFFFF",2.8);
        Reflex(4.53+shift,.19,.86,"#CAFFFFFF",3.3);
        Reflex(.47+shift,.88,.925,"#DAFFFFFF",2.5);
        d.Pop();d.Pop();
        d.Alpha(flat);Border(d,skin,w,h,radius);d.Pop();
    }

    // W · The travelling objects are cut from the live page, including the
    // status glyph, time-dependent wave bars and the separate unread mark.
    private static void OrbitalPanel(DrawingContext d,Drawing page,Pose s,int skin,double t,bool left)
    {
        double h=s.FullHeight;
        var p=Palette.All[skin];
        double body=Smooth(.17,.785,t);
        double iconX=skin switch{1=>33,2=>26,3=>29,_=>32};
        var stops=new List<Point>{new(30,29)};
        for(int i=0;i<6&&i*54+27<=s.LiveHeight;i++)stops.Add(new(iconX,121+i*54));
        stops.Add(new(iconX,h-36));
        var field=new GeometryGroup{FillRule=FillRule.EvenOdd};
        field.Children.Add(new RectangleGeometry(new Rect(0,0,300,h),p.Radius,p.Radius));
        for(int i=0;i<stops.Count;i++)
        {
            double radius=i==0?21.5:18;
            field.Children.Add(new EllipseGeometry(stops[i],radius,radius));
        }
        d.Alpha(body);
        d.Shadow(0,0,300,h,p.Radius);
        d.Pop();
        d.Clip(0,0,300,h,p.Radius);
        d.Alpha(.19*Smooth(.04,.26,t)+.81*body);
        Surface(d,skin,300,h,0);
        d.Pop();
        d.Pop();
        d.PushClip(field);
        d.Alpha(Smooth(.32,.79,t));
        d.DrawDrawing(page);
        d.Pop();d.Pop();
        d.Alpha((1-body)*Smooth(.04,.28,t));
        Border(d,skin,300,h,p.Radius);
        d.Pop();

        for(int i=0;i<stops.Count;i++)
        {
            Point goal=stops[i];
            double order=i/(stops.Count-1d);
            double launch=.017+.249*order;
            double flight=Smooth(launch,launch+.645,t);
            bool done=i==stops.Count-1;
            double bend=(goal.Y-h/2)/(h/2);
            double startY=h/2+22*bend;
            var start=new Point(left?14:286,startY);
            var one=new Point(left?220:244,Math.Clamp(startY+bend*h*.68,6,h-6));
            var two=new Point(left?278:104,Math.Clamp(goal.Y+bend*46,8,h-8));
            Point PathAt(double k)
            {
                double a=1-k,a3=a*a*a,b=3*a*a*k,c=3*a*k*k,k3=k*k*k;
                return new(a3*start.X+b*one.X+c*two.X+k3*goal.X,
                    a3*start.Y+b*one.Y+c*two.Y+k3*goal.Y);
            }
            var point=PathAt(flight);
            string color=done?p.Done:skin==1?i%2==0?"#446BEB":"#6272EE":p.Action;
            double tail=Smooth(.01,.25,flight)*(1-Smooth(.69,1,flight));
            if(tail>.001)
            {
                var line=new StreamGeometry();
                using(var g=line.Open())
                {
                    g.BeginFigure(start,false,false);
                    g.BezierTo(one,two,goal,true,true);
                }
                d.Alpha(.23*tail);
                d.DrawGeometry(null,Edge(color,1.1),line);
                d.Pop();
                double length=Math.Min(.43,flight);
                for(int j=0;j<24;j++)
                {
                    double u=j/24d;
                    var a=PathAt(flight-length*u);
                    var b=PathAt(flight-length*(j+1)/24);
                    d.Alpha(.74*tail*(1-u)*(1-u));
                    d.Line(a.X,a.Y,b.X,b.Y,color,4.35-3.5*u);
                    d.Pop();
                }
                d.Alpha(tail);
                for(int j=1;j<=3;j++)
                {
                    var dot=PathAt(flight-length*(.31+j*.195));
                    d.Dot(dot.X,dot.Y,3.15-j*.52,"#FFFFFF",color,1);
                }
                d.Pop();
            }
            if(flight<=0)continue;
            double settle=Smooth(.76,.999,flight);
            d.Alpha(Smooth(.001,.075,flight));
            d.At(point.X,point.Y);
            double size=.64+.36*Smooth(0,.24,flight)+.12*Math.Sin(Math.PI*flight);
            d.PushTransform(new ScaleTransform(size,size));
            double rim=i==0?21.5:18;
            if(settle<1)
            {
                d.Alpha(1-settle);
                d.DrawEllipse(Glow(done?"#6558DDB7":"#6A718AF4"),null,new(0,4),34,34);
                d.Dot(0,0,rim+2,"#DFFFFFFF",color,1.35);
                d.Pop();
            }
            d.PushClip(new EllipseGeometry(new Point(0,0),rim,rim));
            d.At(-goal.X,-goal.Y);
            d.DrawDrawing(page);
            d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
        }
        // Remove the cutouts completely before handing back to the flat page.
        if(t>.911)
        {
            d.Alpha(Smooth(.911,.96,t));d.DrawDrawing(page);d.Pop();
        }
    }

    // X · Neighbours traverse the same cubic edge in opposite directions.
    // The tab direction is defined in page space so that every socket fits.
    private static void PuzzleJoint(StreamGeometryContext path,Point a,Point b,int side)
    {
        if(side==0){path.LineTo(b,true,false);return;}
        Vector along=b-a;
        double size=Math.Min(20.5,along.Length*.158);
        var center=a+along*.5;
        along.Normalize();
        Vector normal=Math.Abs(along.X)>.5?new(0,side):new(side,0);
        Point At(double x,double y)=>center+along*(size*x)+normal*(size*y);
        path.LineTo(At(-1.16,0),true,true);
        path.BezierTo(At(-.34,0),At(-.36,.16),At(-.62,.59),true,true);
        path.BezierTo(At(-1.28,1.74),At(1.28,1.74),At(.62,.59),true,true);
        path.BezierTo(At(.36,.16),At(.34,0),At(1.16,0),true,true);
        path.LineTo(b,true,true);
    }
    private static Geometry TileShape(int col,int row,double h,Geometry page)
    {
        double x=col*150,y=row*h/3;
        Point a=new(x,y),b=new(x+150,y),c=new(x+150,(row+1)*h/3),e=new(x,(row+1)*h/3);
        int vertical=row==1?-1:1;
        int horizontal=(row+col)%2==0?1:-1;
        var tile=new StreamGeometry();
        using(var g=tile.Open())
        {
            g.BeginFigure(a,true,true);
            PuzzleJoint(g,a,b,row==0?0:-horizontal);
            PuzzleJoint(g,b,c,col==0?vertical:0);
            PuzzleJoint(g,c,e,row==2?0:horizontal);
            PuzzleJoint(g,e,a,col==1?vertical:0);
        }
        return Geometry.Combine(tile,page,GeometryCombineMode.Intersect,null);
    }
    private static void PuzzlePanel(DrawingContext d,Drawing page,Palette p,double h,double t,bool left)
    {
        var round=new RectangleGeometry(new Rect(0,0,300,h),p.Radius,p.Radius);
        double merged=Smooth(.784,.959,t);
        d.Alpha(merged);
        d.Shadow(0,0,300,h,p.Radius);
        d.DrawDrawing(page);
        d.Pop();
        for(int i=0;i<6;i++)
        {
            int row=i switch{0 or 3=>1,1 or 5=>0,_=>2};
            int col=left==(i<3)?0:1;
            double arrival=Smooth(.012+.033*i,.398+.044*i,t);
            if(arrival<.002)continue;
            double landing=Smooth(.466+.04*i,.726+.045*i,t);
            double free=1-landing;
            double x=col*150+75,y=(row+.5)*h/3;
            double scale=.205+.602*arrival+.193*landing;
            double angle=((row+col)%2==0?1:-1)*(16*(1-arrival)+3.5*free);
            double edge=left?21:279;
            double px=edge+(x-edge)*arrival+(col==0?-3:3)*free;
            double py=h/2+(y-h/2)*arrival+(row-1)*free*3;
            var shape=TileShape(col,row,h,round);
            d.Alpha(Smooth(.003,.23,arrival));
            d.At(px,py);
            d.PushTransform(new RotateTransform(angle));
            d.PushTransform(new ScaleTransform(scale,scale));
            d.At(-x,-y);
            if(free>0)
            {
                d.Alpha(free);
                d.At(0,6);
                d.DrawGeometry(Fill("#19122753"),Edge("#0F172B5B",11),shape);
                d.DrawGeometry(null,Edge("#15172856",5),shape);
                d.Pop();
                d.At(0,3);
                d.DrawGeometry(Fill("#899FC3"),null,shape);
                d.Pop();d.Pop();
            }
            d.PushClip(shape);
            d.DrawDrawing(page);
            if(free>0)
            {
                d.Alpha(free);
                d.DrawGeometry(Tint("#3EFFFFFF","#0A4561A8",55),Edge("#EFFFFFFF",2.25),shape);
                d.Pop();
            }
            d.Pop();
            d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
        }
    }

    private static void SixthRow(DrawingContext d,Pose s,int skin,Palette p,int id,int slot,bool hover,
        double time,double top,double visible,bool left)
    {
        if(visible<.12)return;
        double q=Math.Clamp(visible/54,0,1);
        if(q>=.9999)
        {
            d.At(0,94+top);
            Row(d,skin,p,id,slot,hover,time,0);
            d.Pop();
            return;
        }
        var art=new DrawingGroup();
        using(var g=art.Open())
        {
            g.At(-10,0);Row(g,skin,p,id,slot,hover,time,0);g.Pop();
        }
        double y=94+Math.Max(0,top);
        double fraction=Smooth(.025,.937,q);
        double front=left?280*fraction:280*(1-fraction);
        double pulse=Math.Sin(q*Math.PI);
        d.Clip(10,y,280,visible);
        d.At(10,y+(visible-54)/2);
        switch(s.Mode)
        {
            case Catalog.Zip:
                d.Clip(left?0:front,0,280*fraction,54);
                d.DrawDrawing(art);
                d.Pop();
                d.Alpha(pulse);
                for(int i=0;i<18;i++)
                {
                    double x=front+(left?1:-1)*i*4;
                    d.Box(x,25+(i%2==0?-2:2),2.8,4,1,p.Action);
                }
                d.Box(front-6,21,12,12,4,p.Action,"#FFFFFF");
                d.Dot(front,27,2.1,"#FFFFFF");
                d.Pop();
                break;
            case Catalog.Lens:
                d.Clip(left?0:front,0,280*fraction,54);
                d.DrawDrawing(art);d.Pop();
                d.Alpha(pulse);
                d.PushClip(new EllipseGeometry(new Point(front,27),24,24));
                d.Dot(front,27,24,p.Key);
                d.PushTransform(new ScaleTransform(1.37,1.37,front,27));
                d.DrawDrawing(art);
                d.Pop();d.Pop();
                d.Dot(front,27,23.5,"#1D6FC3FF","#F9FFFFFF",1.6);
                d.Dot(front-10,16,3.5,"#DFFFFFFF");
                d.Pop();
                break;
            case Catalog.Orbit:
                double tx=skin switch{1=>23,2=>16,3=>19,_=>22};
                double sx=left?11:269;
                double px=sx+(tx-sx)*fraction+(left?99:0)*pulse;
                double py=27+(top<0?-11:11)*pulse;
                d.Alpha(Smooth(.4,.91,q));
                d.Clip(tx+18,0,280,54);
                d.DrawDrawing(art);d.Pop();d.Pop();
                d.Alpha(pulse);
                d.DrawEllipse(Glow("#807DA4FF"),null,new(px,py),25,24);
                d.Dot(px,py,17,p.Key,p.Action,1);
                d.Pop();
                d.Alpha(Smooth(.01,.25,q));
                d.PushClip(new EllipseGeometry(new Point(px,py),18,18));
                d.At(px-tx,py-27);
                d.DrawDrawing(art);
                d.Pop();d.Pop();d.Pop();
                break;
            case Catalog.Puzzle:
                foreach(int side in new[]{-1,1})
                {
                    double outer=side<0?0:280;
                    var piece=new StreamGeometry();
                    using(var g=piece.Open())
                    {
                        g.BeginFigure(new(outer,0),true,true);
                        g.LineTo(new(147,0),true,false);
                        PuzzleJoint(g,new(147,0),new(147,54),left?1:-1);
                        g.LineTo(new(outer,54),true,false);
                    }
                    double gap=1-Smooth(.12,.98,q);
                    d.Alpha(Smooth(.06,.57,q));
                    d.At(side*43*gap,0);
                    d.PushTransform(new RotateTransform(side*6*gap,147,27));
                    d.PushClip(piece);
                    d.DrawDrawing(art);
                    d.Alpha(pulse);
                    d.DrawGeometry(Fill("#185F98F5"),Edge("#878FA9CF",1.4),piece);
                    d.Pop();d.Pop();d.Pop();d.Pop();d.Pop();
                }
                break;
        }
        d.Pop();d.Pop();
    }
}
