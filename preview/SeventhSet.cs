// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // Share a single live page drawing across the clipped and textured effects.
    private static void DrawLayeredPanel(DrawingContext d,Pose s,int skin,Rect bounds,double cx,double cy,
        bool left,int hover,double time)
    {
        double t=Math.Clamp(s.X.Value,0,1),h=s.FullHeight;
        var p=Palette.All[skin];
        if(t>=.963)
        {
            d.At(cx-150,cy-h/2);
            SheetFace(d,s,skin,left,hover,time);
            d.Pop();
            return;
        }
        double opening=Smooth(.018,s.Mode==Catalog.InkBloom?.245:.17,t);
        if(opening<1)
        {
            d.At(cx+(left?-159:117),cy-42);
            d.Alpha(1-opening);
            d.PushTransform(new ScaleTransform(1-.12*opening,1-.14*opening,21,42));
            d.Shadow(0,0,42,84,15);
            d.Clip(0,0,42,84,15);
            Handle(d,s,skin,42,84,time,1-Smooth(.14,.92,opening));
            d.Pop();
            Border(d,skin,42,84,15);
            d.Pop();d.Pop();d.Pop();
        }
        if(opening<=0)return;
        var page=new DrawingGroup();
        using(var face=page.Open())
        {
            face.Clip(0,0,300,h,p.Radius);
            Page(face,s,skin,left,hover,time);
            face.Pop();
            Border(face,skin,300,h,p.Radius);
        }
        double w=bounds.Width,height=bounds.Height;
        d.Alpha(opening);
        if(s.Mode is Catalog.InkBloom or Catalog.Fan or Catalog.Circuit or Catalog.Envelope or >=Catalog.Printer)d.At(cx-150,cy-h/2);
        else d.At(bounds.X,bounds.Y);
        switch(s.Mode)
        {
            case Catalog.Satin:
                SatinSheet(d,page,w,height,h,t,left,p.Radius);
                break;
            case Catalog.InkBloom:
                Watercolor(d,page,p,skin,h,t,left,false);
                break;
            case Catalog.Iris:
                IrisPanel(d,page,p,skin,w,height,h,t,left);
                break;
            case Catalog.Cube:
                TurnBlock(d,page,s,p,skin,w,height,h,t,left);
                break;
            case Catalog.Fan:
                LandscapeFan(d,page,p,skin,h,t,left);
                break;
            case Catalog.Tide:
                RisingWater(d,page,p,skin,w,height,h,t,left,false);
                break;
            case Catalog.Circuit:
                Switchboard(d,page,s,p,skin,h,t,left);
                break;
            case Catalog.Envelope:
                Letter(d,page,p,skin,h,t,left,false);
                break;
            case Catalog.Printer:
                ReceiptPrinter(d,page,p,skin,h,t,left);
                break;
            case Catalog.Stardust:
                StarStream(d,page,p,skin,h,t,left,false);
                break;
            case Catalog.Vine:
                LeafCanopy(d,page,p,skin,h,t,left,false);
                break;
            case Catalog.Flipboard:
                DepartureBoard(d,page,p,skin,s,h,t,left);
                break;
        }
        d.Pop();d.Pop();
    }

    // Y · A travelling wave with a fixed edge and increasing amplitude at
    // the free edge. The surface normal also drives the satin highlights.
    private static void SatinSheet(DrawingContext d,Drawing page,double w,double h,double sourceHeight,
        double t,bool left,double radius)
    {
        bool row=radius==0;
        int columns=row?24:48,rows=row?4:20;
        double strength=Math.Sin(Math.PI*Smooth(.015,.953,t));
        double phase=(row?5.2:8.6)*(1-t)-1.35;
        double cycles=row?5.1:7.65;
        double wave=Math.Min(h*.084,row?5.7:32)*strength;
        double lift=Math.Min(w*.105,24)*strength;
        double Phase(double distance,double v)=>cycles*distance+phase+.92*(v-.5);
        Point3D Vertex(double u,double v)
        {
            double distance=left?u:1-u;
            double a=Phase(distance,v);
            double weight=distance*(1.64-.64*distance);
            double depth=lift*weight*Math.Cos(a);
            double y=(v-.5)*h*(1-.189*strength)
                +wave*weight*(Math.Sin(a)+.12*Math.Sin(a*2+.4));
            double x=w*(u-.5)+(left?1:-1)*strength*weight*
                (Math.Min(w*.023,6)*Math.Sin(2*a+.66)+Math.Min(w*.051,11)*(.5-v));
            double scale=760/(760-depth);
            return new Point3D(x*scale,-y*scale,depth);
        }
        var mesh=new MeshGeometry3D();
        for(int j=0;j<=rows;j++)
        for(int i=0;i<=columns;i++)
        {
            double u=i/(double)columns,v=j/(double)rows;
            mesh.Positions.Add(Vertex(u,v));
            mesh.TextureCoordinates.Add(new(u,v));
            if(i==0||j==0)continue;
            int n=j*(columns+1)+i;
            FaceQuad(mesh,n-columns-2,n-1,n-columns-1,n);
        }
        if(!row)
        {
            Point Project(double x,double y)
            {
                var v=Vertex(x/300,y/sourceHeight);
                return new(w*.5+v.X,h*.5-v.Y);
            }
            var shadow=new StreamGeometry();
            using(var g=shadow.Open())
            {
                double r=radius;
                g.BeginFigure(Project(r,0),true,true);
                for(int i=1;i<=columns;i++)g.LineTo(Project(r+(300-2*r)*i/columns,0),true,true);
                g.QuadraticBezierTo(Project(300,0),Project(300,r),true,true);
                for(int j=1;j<=rows;j++)g.LineTo(Project(300,r+(sourceHeight-2*r)*j/rows),true,true);
                g.QuadraticBezierTo(Project(300,sourceHeight),Project(300-r,sourceHeight),true,true);
                for(int i=columns-1;i>=0;i--)g.LineTo(Project(r+(300-2*r)*i/columns,sourceHeight),true,true);
                g.QuadraticBezierTo(Project(0,sourceHeight),Project(0,sourceHeight-r),true,true);
                for(int j=rows-1;j>=0;j--)g.LineTo(Project(0,r+(sourceHeight-2*r)*j/rows),true,true);
                g.QuadraticBezierTo(Project(0,0),Project(r,0),true,true);
            }
            d.At(0,3+5*strength);
            d.DrawGeometry(Fill("#15162142"),Edge("#09192750",16),shadow);
            d.DrawGeometry(null,Edge("#0F192750",8),shadow);
            d.Pop();
        }
        var silk=new DrawingGroup();
        using(var g=silk.Open())
        {
            g.DrawDrawing(page);
            if(!row)
            {
                var shade=new LinearGradientBrush
                {
                    StartPoint=left?new Point(0,.439):new Point(1,.439),
                    EndPoint=left?new Point(1,.561):new Point(0,.561)
                };
                for(int i=0;i<=64;i++)
                {
                    double q=i/64d;
                    double slope=Math.Sin(Phase(q, .5));
                    double body=strength*Smooth(0,.29,q);
                    double shine=Math.Pow(Math.Max(0,Math.Cos(Phase(q,.5)-.98)),9);
                    Color value=slope<0?
                        System.Windows.Media.Color.FromArgb((byte)(body*(-slope)*61),26,54,116):
                        System.Windows.Media.Color.FromArgb((byte)(body*(slope*45+shine*74)),255,255,255);
                    shade.GradientStops.Add(new(value,q));
                }
                g.Clip(0,0,300,sourceHeight,radius);
                g.Box(0,0,300,sourceHeight,0,shade);
                g.Pop();
            }
        }
        TexturedMesh(d,silk,sourceHeight,mesh,new Rect(-16,-10,w+32,h+20));
    }

    // Z · Each layer of pigment advances through the same irregular fibres.
    // The angles and satellite droplets stay fixed on a change of direction.
    private static void Watercolor(DrawingContext d,Drawing page,Palette p,int skin,double h,double t,bool left,bool row)
    {
        double radius=row?8:p.Radius;
        double x=left?10:290,cy=h*.5,sign=left?1:-1;
        double growth=Smooth(.047,.94,t);
        double reach=Math.Sqrt(290*290+h*h*.25);
        double size=(row?4:8)+(reach*1.38+20)*growth;
        double edge=Smooth(.01,.19,t)*(1-Smooth(.69,.928,t));
        double stretch=row?.255:1.19;
        string[] tones=skin switch
        {
            2=>["#184A40","#267A70","#27B494","#B5FCDD"],
            3=>["#E8CCB4","#C98C6B","#9D4737","#602A2B"],
            4=>["#D0C3FF","#948EF9","#6642BA","#E8C8FF"],
            _=>["#A0D9FF","#679AEA","#4959CA","#234381"]
        };
        double Paper(double a)
        {
            return .96+.091*Math.Sin(5*a+.7)+.064*Math.Cos(9*a-.8)
                +.052*Math.Sin(17*a+1.9)+.029*Math.Cos(31*a-.48)
                +.014*Math.Sin(76*a+.26)+.009*Math.Cos(117*a);
        }
        Point Ray(double angle,double distance)=>new(x+sign*Math.Cos(angle)*distance,
            cy+stretch*Math.Sin(angle)*distance);
        Geometry Bloom(double margin)
        {
            var path=new StreamGeometry();
            int n=row?124:334;
            using(var g=path.Open())
            {
                for(int i=0;i<n;i++)
                {
                    double a=2*Math.PI*i/n;
                    double seep=1+.17*Math.Cos(13*a+margin*.036)+.14*Math.Sin(6*a-.47);
                    double r=Math.Max(.2,size*Paper(a)+margin*seep);
                    var point=Ray(a,r);
                    if(i==0)g.BeginFigure(point,true,true);
                    else g.LineTo(point,true,true);
                }
            }
            path.Freeze();return path;
        }
        if(!row)
        {
            d.Alpha(Smooth(.52,.875,t));
            d.Shadow(0,0,300,h,radius);d.Pop();
        }
        if(edge>0)
        {
            double extra=row?0:9;
            d.Clip(-extra,-extra,300+extra*2,h+extra*2,radius);
            int n=row?28:94;
            for(int j=0;j<n;j++)
            {
                double a=-1.48+2.96*((j*47+9)%101)/100;
                double distance=(j*31+13)%89/89d;
                double spread=(row?24:69)*distance+8;
                var c=Ray(a,size*Paper(a)+spread);
                double dot=(row?.62:1)*(.78+Math.Pow((j*43)%71/71d,3)*7.5);
                double opacity=.35+.65*Math.Pow(Math.Sin(j*3.17+1.92),2);
                d.Alpha(edge*opacity);
                d.Dot(c.X,c.Y,dot,tones[j%4]);
                if(j%4==0)d.Dot(c.X-sign*dot*1.83,c.Y-1.3*dot,dot*.34,tones[2]);
                d.Pop();
            }
            d.Pop();
        }
        d.Clip(0,0,300,h,radius);
        var surface=Bloom(0);
        if(edge>0)
        {
            if(row)d.PushClip(new CombinedGeometry(GeometryCombineMode.Exclude,
                new RectangleGeometry(new Rect(0,0,300,h)),surface));
            double spread=row?.63:1;
            for(int i=0;i<4;i++)
            {
                d.Alpha(edge*(.32+.16*i));
                d.DrawGeometry(Fill(tones[i]),null,Bloom((32-9*i)*spread));
                d.Pop();
            }
            if(row)d.Pop();
        }
        if(!row)
        {
            d.Alpha(edge*.62);
            d.DrawGeometry(null,Edge("#C0FFFFFF",1.65),surface);
            d.Pop();
        }
        d.PushClip(surface);
        d.DrawDrawing(page);
        d.Alpha(edge*.16);
        d.DrawGeometry(null,Edge(tones[2],row?8:18),surface);
        d.Pop();d.Pop();d.Pop();
    }

    // AA · Eight leaves share the exact same curved boundaries. Their inner
    // vertices follow an expanding octagon, letting the page show through.
    private static void IrisPanel(DrawingContext d,Drawing page,Palette p,int skin,double w,double h,
        double full,double t,bool left)
    {
        double circle=Math.Min(w,h)/2;
        double square=Smooth(.525,.875,t);
        double r=circle+(p.Radius-circle)*square;
        double travel=Smooth(.278,.953,t);
        double hand=left?-1:1;
        double reach=Math.Sqrt(w*w+h*h)*.5;
        double hole=.1+(reach*1.14+6)*travel;
        double turn=hand*(1.18*travel+.52*t);
        string[] metal=skin switch
        {
            2=>["#0A1A22","#204246","#447C78","#92F2DB"],
            3=>["#271D22","#64483F","#AB8064","#FFE0B2"],
            4=>["#190F3F","#403774","#827CCA","#D7CAFF"],
            _=>["#0F1D3E","#293E6D","#657EB4","#B8E7FF"]
        };
        d.Shadow(0,0,w,h,r);
        d.Clip(0,0,w,h,r);
        d.At((w-300)/2,(h-full)/2);d.DrawDrawing(page);d.Pop();
        d.At(w/2,h/2);
        Point Radial(double a,double length)=>new(Math.Cos(a)*length,Math.Sin(a)*length);
        double Angle(int i)=>turn+hand*i*Math.PI/4;
        Point Tip(int i)=>Radial(Angle(i),hole);
        Point Outer(int i)=>Tip(i)+(Vector)Radial(Angle(i)+hand*.85,reach*3);
        Point Control(int i)=>Tip(i)+(Vector)Radial(Angle(i)+hand*1.26,reach*1.32);
        for(int i=0;i<8;i++)
        {
            var blade=new StreamGeometry();
            using(var g=blade.Open())
            {
                g.BeginFigure(Tip(i),true,true);
                g.LineTo(Tip(i+1),true,true);
                g.QuadraticBezierTo(Control(i+1),Outer(i+1),true,true);
                g.LineTo(Outer(i),true,true);
                g.QuadraticBezierTo(Control(i),Tip(i),true,true);
            }
            var normal=Angle(i)+hand*.32;
            var finish=new LinearGradientBrush
            {
                MappingMode=BrushMappingMode.Absolute,
                StartPoint=Radial(normal,hole*.65),
                EndPoint=Radial(normal,hole*.65+circle*1.26)
            };
            finish.GradientStops.Add(new(Ink.Color(metal[2]),0));
            finish.GradientStops.Add(new(Ink.Color(metal[1]),.43));
            finish.GradientStops.Add(new(Ink.Color(metal[0]),1));
            d.DrawGeometry(finish,Edge(metal[0],1.2),blade);
            d.PushClip(blade);
            var bevel=new StreamGeometry();
            using(var g=bevel.Open())
            {
                g.BeginFigure(Tip(i),false,false);
                g.QuadraticBezierTo(Control(i),Outer(i),true,true);
            }
            d.DrawGeometry(null,Edge("#48232D49",12),bevel);
            d.DrawGeometry(null,Edge("#CFF4F9FF",2.1),bevel);
            d.Pop();
            var a=Tip(i);var b=Tip(i+1);
            d.Line(a.X,a.Y,b.X,b.Y,metal[3],1.45);
        }
        double ring=1-Smooth(.504,.731,t);
        if(ring>0)
        {
            d.Alpha(ring);
            d.PushTransform(new ScaleTransform(circle/150,circle/150));
            void Ring(double radius,string color,double size)=>
                d.DrawEllipse(null,Edge(color,size),new Point(),radius,radius);
            Ring(139,metal[0],22);
            Ring(147,metal[2],3.2);
            Ring(148.6,"#B3FFFFFF",1);
            Ring(128.5,metal[3],1.5);
            Ring(126,"#B31A264B",3);
            for(int j=0;j<64;j++)
            {
                double a=turn+j*Math.PI/32;
                var outer=Radial(a,143);
                var inner=Radial(a,j%8==0?132:138);
                d.Line(outer.X,outer.Y,inner.X,inner.Y,j%8==0?metal[3]:"#97A8BDD5",j%8==0?2.3:1.25);
            }
            var index=Radial(turn-Math.PI/2,137.5);
            d.Dot(index.X,index.Y,4,metal[3],"#FFFFFF",1);
            d.Pop();d.Pop();
        }
        d.Pop();d.Pop();
        d.Alpha(square);Border(d,skin,w,h,r);d.Pop();
    }

    private static Geometry SoftHull(Point[] polygon,double radius)
    {
        Point Along(Point a,Point b)
        {
            var delta=b-a;
            return a+delta*Math.Min(.5,radius/Math.Max(.001,delta.Length));
        }
        var shape=new StreamGeometry();
        using(var g=shape.Open())
        {
            int count=polygon.Length;
            g.BeginFigure(Along(polygon[0],polygon[^1]),true,true);
            for(int i=0;i<count;i++)
            {
                var a=polygon[i];var b=polygon[(i+1)%count];
                g.QuadraticBezierTo(a,Along(a,b),true,true);
                g.LineTo(Along(b,a),true,true);
            }
        }
        shape.Freeze();
        return shape;
    }

    // AB · Build a single atlas for the task face, status side and top plate.
    // A shared projection keeps the three faces attached in both directions.
    private static void TurnBlock(DrawingContext d,Drawing page,Pose s,Palette p,int skin,double w,double h,
        double full,double t,bool left)
    {
        const double depth=152;
        double turn=Smooth(.065,.924,t);
        double yaw=(1-turn)*1.485;
        double pitch=.315*Math.Sin(Math.PI*Smooth(.006,.934,t));
        double hand=left?-1:1;
        var (sn,cs)=Math.SinCos(yaw);
        var (sp,cp)=Math.SinCos(pitch);
        Point Project(double x,double y,double z)
        {
            double a=x-150,b=y-full/2,c=depth/2-z;
            double u=a*cs-hand*c*sn,v=hand*a*sn+c*cs;
            double k=1050/(1050-(-b*sp+v*cp)*sn*sp);
            return new(u*k,(b*cp+v*sp)*k);
        }
        double inner=left?0:300,outer=300-inner;
        Point[] raw=[Project(outer,0,0),Project(outer,0,depth),Project(inner,0,depth),
            Project(inner,full,depth),Project(inner,full,0),Project(outer,full,0)];
        double x0=raw.Min(v=>v.X),y0=raw.Min(v=>v.Y);
        double sx=w/(raw.Max(v=>v.X)-x0),sy=h/(raw.Max(v=>v.Y)-y0);
        Point Fit(Point a)=>new((a.X-x0)*sx,(a.Y-y0)*sy);
        Point Map(double x,double y,double z)=>Fit(Project(x,y,z));
        var outline=SoftHull(raw.Select(Fit).ToArray(),7+(p.Radius-7)*turn);
        double flat=Smooth(.795,.93,t);
        double lighting=1-flat;
        if(flat>0)
        {
            d.Alpha(flat);
            d.Shadow(0,0,w,h,p.Radius);
            d.DrawDrawing(page);d.Pop();
        }
        if(lighting<.001)return;
        var atlas=new DrawingGroup();
        using(var g=atlas.Open())
        {
            g.PushTransform(new ScaleTransform(300/(300+depth),full/(full+depth)));
            g.Box(0,0,300,depth,0,Tint(p.Line,p.Key,90));
            g.Box(85,depth/2-8,130,16,8,"#35586C9B","#90FFFFFF",2);
            g.Box(91,depth/2-5,118,9,4.5,"#A6273C61");
            for(int i=0;i<3;i++)g.Dot(242+i*15,depth/2,4.5,p.Action);
            g.At(0,depth);
            g.Box(0,0,300,full,0,p.Key);
            g.DrawDrawing(page);
            g.Alpha(.46*sn);
            g.Box(0,0,300,full,0,Tint("#00FFFFFF","#77496AAB",left?0:180));
            g.Pop();
            g.At(300,0);
            string[] colors=skin switch
            {
                2=>["#055450","#123132","#0E2229"],
                3=>["#A84F3A","#843E2C","#53241A"],
                4=>["#8A5ADD","#5643A8","#2E2D66"],
                _=>["#4C8AFF","#385CD7","#202D81"]
            };
            var sideInk=new LinearGradientBrush(Ink.Color(colors[0]),Ink.Color(colors[2]),78);
            sideInk.GradientStops.Add(new(Ink.Color(colors[1]),.48));
            g.Box(0,0,depth,full,0,sideInk);
            g.Box(9,10,depth-18,full-20,18,"#18FFFFFF","#61FFFFFF",1.65);
            g.At(depth/2,full/2);
            double k=Math.Min(1,full/320);
            g.PushTransform(new ScaleTransform(k,k));
            g.Box(-36,-144,72,72,21,"#ECFFFFFF","#FFFFFF",2);
            Mark(g,skin,-29,-137,58);
            g.Text("进行中",0,-37,18,"#D6FFFFFF",600,.5);
            g.Text(s.Target.Count.ToString(),0,5,46,"#FFFFFF",700,.5,Mono);
            g.Line(-47,44,47,44,"#57FFFFFF",1.6);
            g.Text("未读",0,73,18,"#DAFFFFFF",600,.5);
            g.Text("1",0,112,36,"#AFF9EA",700,.5,Mono);
            g.Pop();g.Pop();
            g.Box(0,0,depth,full,0,Tint("#44072251","#00FFFFFF",left?180:0));
            g.Pop();g.Pop();g.Pop();
        }
        var mesh=new MeshGeometry3D();
        void Face(int nx,int ny,Rect source,Func<double,double,Point> surface)
        {
            for(int j=0;j<=ny;j++)
            for(int i=0;i<=nx;i++)
            {
                double u=(double)i/nx,v=(double)j/ny;
                var pt=surface(u,v);
                int n=mesh.Positions.Count;
                mesh.Positions.Add(new(pt.X-w/2,h/2-pt.Y,0));
                mesh.TextureCoordinates.Add(new((source.X+u*source.Width)/(300+depth),
                    (source.Y+v*source.Height)/(full+depth)));
                if(i>0&&j>0)FaceQuad(mesh,n-nx-2,n-1,n-nx-1,n);
            }
        }
        Face(16,8,new Rect(0,0,300,depth),(u,v)=>Map(300*u,0,depth*(1-v)));
        Face(16,20,new Rect(0,depth,300,full),(u,v)=>Map(300*u,full*v,0));
        Face(8,20,new Rect(300,depth,depth,full),(u,v)=>Map(inner,full*v,depth*(left?1-u:u)));
        d.Alpha(lighting);
        d.At(0,4);
        d.DrawGeometry(Fill("#28172144"),Edge("#10132858",14),outline);
        d.DrawGeometry(null,Edge("#14132858",6),outline);
        d.Pop();
        d.PushClip(outline);
        TexturedMesh(d,atlas,full,mesh,new Rect(-2,-2,w+4,h+4));
        var top=Map(inner,0,0);var bottom=Map(inner,full,0);var corner=Fit(raw[0]);
        d.Line(top.X,top.Y,bottom.X,bottom.Y,"#D0FFFFFF",1.5);
        d.Line(top.X,top.Y,corner.X,corner.Y,"#A4FFFFFF",1.4);
        d.DrawGeometry(null,Edge("#C8FFFFFF",2),outline);
        d.Pop();d.Pop();
    }

    private static void DrawClippedRow(DrawingContext d,Pose s,int skin,Palette p,int id,int slot,bool hover,
        double time,double top,double visible,bool left)
    {
        if(visible<=.1)return;
        double q=Math.Clamp(visible/54,0,1);
        if(q>=.9999)
        {
            d.At(0,94+top);
            Row(d,skin,p,id,slot,hover,time,0);
            d.Pop();
            return;
        }
        var art=new DrawingGroup();
        using(var g=art.Open())Row(g,skin,p,id,slot,hover,time,0);
        double y=94+Math.Max(0,top);
        d.Clip(10,y,280,visible);
        d.At(0,y+(visible-54)*.5);
        switch(s.Mode)
        {
            case Catalog.Satin:
                d.Alpha(Smooth(.18,.78,q));
                SatinSheet(d,art,300,54,54,q,left,0);
                d.Pop();
                break;
            case Catalog.InkBloom:
                Watercolor(d,art,p,skin,54,q,left,true);
                break;
            case Catalog.Iris:
                double radius=164*Smooth(.04,.952,q);
                var aperture=new StreamGeometry();
                using(var g=aperture.Open())
                {
                    for(int j=0;j<8;j++)
                    {
                        double a=(left?-1:1)*q*1.72+j*Math.PI/4;
                        Point tip=new(150+radius*Math.Cos(a),27+radius*Math.Sin(a));
                        if(j==0)g.BeginFigure(tip,true,true);
                        else g.LineTo(tip,true,true);
                    }
                }
                d.PushClip(aperture);d.DrawDrawing(art);d.Pop();
                d.Alpha(.64*Math.Sin(q*Math.PI));
                d.DrawGeometry(null,Edge(p.Action,1.6),aperture);
                d.Pop();
                break;
            case Catalog.Cube:
                double turn=Smooth(.02,.971,q);
                double side=140*(1-Math.Sin(turn*Math.PI/2));
                double scale=1-side/280;
                double dx=left?10+side:10;
                d.Alpha(Smooth(.025,.38,q));
                if(side>.2)
                {
                    double x=left?10:290-side;
                    d.Box(x,1,side,52,6,Tint(p.Action,p.Done,left?0:180));
                    d.Clip(x,1,side,52);
                    d.Alpha(Smooth(20,64,side));
                    d.Text((slot+1).ToString("00"),x+side/2,27,16,"#FFFFFF",650,.5,Mono);
                    d.Pop();d.Pop();
                }
                d.PushTransform(new MatrixTransform(scale,0,0,1,dx-10*scale,0));
                d.DrawDrawing(art);
                d.Pop();d.Pop();
                break;
            case Catalog.Fan:
                FanRow(d,art,p,q,left);
                break;
            case Catalog.Tide:
                RisingWater(d,art,p,skin,300,54,54,q,left,true);
                break;
            case Catalog.Circuit:
                SignalRow(d,art,skin,q,left);
                break;
            case Catalog.Envelope:
                Letter(d,art,p,skin,54,q,left,true);
                break;
            case Catalog.Printer:
                PrintRow(d,art,p,q);
                break;
            case Catalog.Stardust:
                StarStream(d,art,p,skin,54,q,left,true);
                break;
            case Catalog.Vine:
                LeafCanopy(d,art,p,skin,54,q,left,true);
                break;
            case Catalog.Flipboard:
                FlipRow(d,art,skin,slot,q);
                break;
        }
        d.Pop();d.Pop();
    }
}
