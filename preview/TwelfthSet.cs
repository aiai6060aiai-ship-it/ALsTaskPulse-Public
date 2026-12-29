// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media.Media3D;
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    // AS–AV · One deforming surface. The glass, its shadow and the three
    // reference points use the same reversible opening coordinate.
    private static double Form(Glide f)=>f.Mode switch
    {
        Catalog.Prism=>Smooth(.013,.414,f.T)*(1-Smooth(.438,.848,f.T)),
        Catalog.Crescent=>Smooth(.031,.437,f.T)*(1-Smooth(.476,.886,f.T)),
        Catalog.Switchback=>Smooth(.075,.408,f.T)*(1-Smooth(.489,.817,f.T)),
        _=>Smooth(.003,.392,f.T)*(1-Smooth(.454,.93,f.T))
    };

    private static Point TwelfthPin(Glide f,int index,double home)
    {
        double t=f.T,w=f.W,h=f.H,k=Form(f);
        var start=new Point(21,index switch{0=>19,1=>43,_=>66.5});
        var rest=index==0?new Point(30,29):new Point(home*f.Zoom,index==1?f.LiveY:f.DoneY);
        Point moving;
        double settle;
        switch(f.Mode)
        {
            case Catalog.Prism:
            {
                double spread=Math.Min(w*.15,44);
                double x=w*.5+(index==0?0:index==1?-spread:spread);
                double y=h*(index==0?.291:.594);
                moving=new(Blend(21,x,Smooth(0,.273,t)),Blend(start.Y,y,Smooth(.112,.398,t)));
                settle=Smooth(.477,.824,t);
                break;
            }
            case Catalog.Crescent:
            {
                Point basePoint=start+(rest-start)*Smooth(.008,.706,t);
                double u=index==1?.79:.503;
                var mid=new Point((f.Left?1-u:u)*w,h*(index switch{0=>.157,1=>.5,_=>.843}));
                return basePoint+(mid-basePoint)*k;
            }
            case Catalog.Switchback:
            {
                double lane=h/(3+1.03*k);
                double u=index switch{0=>.17,1=>.5,_=>.83};
                double x=21+(w-42)*(f.Left?1-u:u);
                double y=index switch{0=>lane*.5,1=>h*.5,_=>h-lane*.5};
                moving=new(x,Blend(start.Y,y,Smooth(.014,.28,t)));
                settle=index switch{0=>Smooth(.49,.823,t),1=>Smooth(.723,.919,t),_=>Smooth(.557,.843,t)};
                break;
            }
            default:
            {
                double u=index switch{0=>.148,1=>.5,_=>.852};
                moving=new(21+(w-42)*u,Blend(start.Y,h*.5,Smooth(.157,.388,t)));
                settle=Smooth(.484,.818,t);
                break;
            }
        }
        return moving+(rest-moving)*settle;
    }

    private static void DrawTwelfth(DrawingContext d,Pose s,int skin,Palette p,Glide f,int hover,double time)
    {
        double k=Form(f);
        if(f.Mode==Catalog.Elevation&&s.ElevationTilt>.00001)
        {
            RaisedScreen(d,s,skin,p,f,hover,time);
            return;
        }
        double w=f.W,h=f.H;
        Geometry shape=f.Mode switch
        {
            Catalog.Prism=>GemOutline(f,k),
            Catalog.Crescent=>MoonOutline(f,k),
            Catalog.Switchback=>ReturnOutline(f,k),
            _=>new RectangleGeometry(new(0,0,w,h),f.Radius,f.Radius)
        };
        double relief=Smooth(0,.195,k);
        if(relief<1)
        {
            d.Alpha(1-relief);d.Shadow(0,0,w,h,f.Radius);d.Pop();
        }
        if(relief>0)
        {
            d.Alpha(relief);
            CastSilhouette(d,shape,4+5*k);
            d.At(-f.Hand*1.3*k,3.7*k);
            var side=f.Mode switch
            {
                Catalog.Prism=>Tint("#A9C7F5","#635EAF",60),
                Catalog.Crescent=>Tint("#EEE7DB","#897D78",83),
                _=>Tint("#ACDAD7","#245369",62)
            };
            d.DrawGeometry(side,Edge("#CCFFFFFF",1.16),shape);
            d.Pop();d.Pop();
        }
        d.PushClip(shape);
        Surface(d,skin,w,h,time);
        if(k>0)
        {
            d.Alpha(k*(skin==1?1:skin==3?.72:.58));
            switch(f.Mode)
            {
                case Catalog.Prism:GemFinish(d,f,k);break;
                case Catalog.Crescent:MoonFinish(d,f,k);break;
                case Catalog.Switchback:ReturnFinish(d,f,k);break;
            }
            d.DrawGeometry(null,Edge("#44F7FFFF",6),shape);
            d.DrawGeometry(null,Edge("#C9FFFFFF",2.45),shape);
            d.Pop();
        }
        DrawLandmarks(d,s,skin,p,f,hover,time,false);
        d.Pop();
        if(relief>0)
        {
            d.Alpha(relief);d.DrawGeometry(null,Edge("#E2FFFFFF",1),shape);d.Pop();
        }
        if(relief<1)
        {
            d.Alpha(1-relief);Border(d,skin,w,h,f.Radius);d.Pop();
        }
        UprightPins(d,s,skin,p,f,static pt=>pt);
    }

    // AS · Extend each corner into a facet. At either endpoint the two
    // control distances give the ordinary quarter-circle corner again.
    private static Point[] GemCorners(Glide f,double k)
    {
        double w=f.W,h=f.H;
        double dx=Blend(f.Radius,w*.439,k),dy=Blend(f.Radius,h*.449,k);
        double x=f.Hand*k*w*.034,y=-k*h*.033;
        return [new(dx+x,0),new(w-dx+x,0),new(w,dy+y),new(w,h-dy+y),
            new(w-dx-x,h),new(dx-x,h),new(0,h-dy-y),new(0,dy-y)];
    }
    private static Geometry GemOutline(Glide f,double k)
    {
        var corners=GemCorners(f,k);
        Point[] ends=[new(f.W,0),new(f.W,f.H),new(0,f.H),new(0,0)];
        double tension=Blend(.55228475,.106,k);
        var path=new StreamGeometry();
        using(var g=path.Open())
        {
            g.BeginFigure(corners[0],true,true);
            for(int i=0;i<4;i++)
            {
                Point a=corners[2*i+1],b=corners[(2*i+2)%8];
                g.LineTo(a,true,true);
                g.BezierTo(a+(ends[i]-a)*tension,b+(ends[i]-b)*tension,b,true,true);
            }
        }
        path.Freeze();
        return path;
    }
    private static void GemFinish(DrawingContext d,Glide f,double k)
    {
        var outer=GemCorners(f,k);
        double w=f.W,h=f.H;
        Point center=new(w*(.5+.064*f.Hand*Math.Sin(6.28*f.T)),h*(.48+.037*Math.Cos(7*f.T)));
        var inner=outer.Select(q=>center+(q-center)*(.54+.092*k)).ToArray();
        string[] facets=["#E3F7FF","#9AABF3","#6A86D9","#D4BFFC","#8AA1EB","#75BFDB","#C6FFFF","#DEE0FF"];
        d.Box(0,0,w,h,0,Tint("#CCD8FF","#627AC6",f.Left?35:145));
        void Cut(Point a,Point b,Point c,Brush face)
        {
            var triangle=new StreamGeometry();
            using(var g=triangle.Open())
            {
                g.BeginFigure(a,true,true);g.LineTo(b,true,true);g.LineTo(c,true,true);
            }
            d.DrawGeometry(face,Edge("#72FFFFFF",.84),triangle);
        }
        for(int i=0;i<8;i++)
        {
            int j=(i+1)%8;
            var edge=outer[j]-outer[i];
            double normal=Math.Atan2(edge.X,-edge.Y);
            double glare=Math.Pow(Math.Max(0,Math.Cos(normal-7.26*f.T*f.Hand)),6);
            var shade=Tint(facets[i],facets[j],i*45);
            Cut(outer[i],outer[j],inner[i],shade);
            Cut(outer[j],inner[j],inner[i],Tint(facets[(i+3)%8],"#F0FBFF",90+i*45));
            d.Alpha(.89*glare);
            Cut(outer[i],outer[j],inner[i],Brushes.White);d.Pop();
        }
        var table=new StreamGeometry();
        using(var g=table.Open())
        {
            g.BeginFigure(inner[0],true,true);
            for(int i=1;i<inner.Length;i++)g.LineTo(inner[i],true,true);
        }
        d.DrawGeometry(Tint("#ECFAFF","#B8C4FA",33),Edge("#E5FFFFFF",1.6),table);
        d.DrawEllipse(Glow("#E0FFFFFF"),null,new(w*(.18+.66*f.T),h*.29),w*.35,h*.31);
    }

    // AT · The two ends leave the dock at the same speed. The outer edge
    // goes from four circular corners to a single long elliptical arc.
    private static Geometry MoonOutline(Glide f,double k)
    {
        double w=f.W,h=f.H;
        double r=Blend(f.Radius,Math.Min(27,h*.116),k);
        double rx=Blend(r,w-r*1.15,k),ry=Blend(r,h*.5,k);
        double depth=.604*w*k,tx=.56*r*k,ty=r*(1+.923*k);
        double bow=(h*.5-ty)*.585;
        const double b=.55228475;
        Point P(double x,double y)=>new(f.Left?w-x:x,y);
        var outline=new StreamGeometry();
        using(var g=outline.Open())
        {
            g.BeginFigure(P(r,0),true,true);
            void Arc(double x1,double y1,double x2,double y2,double x3,double y3)=>
                g.BezierTo(P(x1,y1),P(x2,y2),P(x3,y3),true,true);
            g.LineTo(P(w-rx,0),true,true);
            Arc(w-rx+b*rx,0,w,ry*(1-b),w,ry);
            g.LineTo(P(w,h-ry),true,true);
            Arc(w,h-ry*(1-b),w-rx+b*rx,h,w-rx,h);
            g.LineTo(P(r,h),true,true);
            double cap=r*(1-b+.7*k);
            Arc(r*(1-b),h,-.17*r*k,h-cap,tx,h-ty);
            Arc(tx+depth*.418,h-ty-bow*(1-.56*k),depth,h*.5+bow,depth,h*.5);
            Arc(depth,h*.5-bow,tx+depth*.418,ty+bow*(1-.56*k),tx,ty);
            Arc(-.17*r*k,cap,r*(1-b),0,r,0);
        }
        outline.Freeze();
        return outline;
    }
    private static void MoonFinish(DrawingContext d,Glide f,double k)
    {
        double w=f.W,h=f.H;
        Point Arc(double a,double radius)=>new(f.Left?w-w*(.122+radius*Math.Cos(a)):
            w*(.122+radius*Math.Cos(a)),h*(.5+.453*Math.Sin(a)));
        var pearl=new LinearGradientBrush{StartPoint=new(0,0),EndPoint=new(.173,1)};
        foreach(var (at,color) in new (double,string)[]{
            (0,"#D8C7B9"),(.148,"#FFFFFF"),(.307,"#E2E5F2"),(.462,"#B8B6CE"),
            (.659,"#F5E7DE"),(.815,"#FBFAFF"),(.947,"#C0BDCD"),(1,"#E8D8CB")})
            pearl.GradientStops.Add(new(Ink.Color(color),at));
        d.Box(0,0,w,h,0,pearl);
        d.Alpha(k);
        for(int i=0;i<2;i++)
        {
            double rad=i==0?.794:.677;
            var path=new StreamGeometry();
            using(var g=path.Open())
            {
                g.BeginFigure(Arc(-1.47,rad),false,false);
                for(int j=1;j<=72;j++)g.LineTo(Arc(-1.47+2.94*j/72,rad),true,true);
            }
            d.DrawGeometry(null,Edge(i==0?"#80FFFFFF":"#52A08B85",i==0?2.1:1.1),path);
        }
        double theta=-1.44+2.88*Smooth(.143,.759,f.T);
        d.DrawEllipse(Glow("#F7FFFFFF"),null,Arc(theta,.744),w*.375,h*.255);
        d.DrawEllipse(Glow("#C2FFE4C5"),null,Arc(-theta,.788),w*.22,h*.157);
        d.Pop();
    }

    // AU · Use two opposed, rounded slots in one continuous band. Their
    // mouths and their end caps both contract to zero as the sheet fills.
    private readonly record struct Tracks(double Lane,double Gap,double Run,double Big,double Small);
    private static Tracks TrackShape(Glide f,double k)
    {
        double lane=f.H/(3+1.03*k),gap=lane*.515*k;
        double big=Math.Min(lane+gap/2,f.W*.465);
        double run=k*(f.W-big);
        return new(lane,gap,run,big,Math.Min(lane*.5,f.W*.245));
    }
    private static Geometry ReturnOutline(Glide f,double k)
    {
        double w=f.W,h=f.H;
        var (lane,gap,run,big,small)=TrackShape(f,k);
        double outer=Blend(f.Radius,big,k),end=Blend(f.Radius,small,k);
        double inBend=k*big,lip=k*small,slot=2*lane+gap;
        const double b=.55228475;
        var outline=new StreamGeometry();
        using(var g=outline.Open())
        {
            for(int j=0;j<2;j++)
            {
                Point P(double x,double y)
                {
                    if(j==1){x=w-x;y=h-y;}
                    return new(f.Left?w-x:x,y);
                }
                void Line(double x,double y)=>g.LineTo(P(x,y),true,true);
                void Arc(double x1,double y1,double x2,double y2,double x3,double y3)=>
                    g.BezierTo(P(x1,y1),P(x2,y2),P(x3,y3),true,true);
                if(j==0)g.BeginFigure(P(end,0),true,true);
                Line(w-outer,0);
                Arc(w-outer*(1-b),0,w,outer*(1-b),w,outer);
                Line(w,slot-inBend);
                Arc(w,slot-inBend*(1-b),w-inBend*(1-b),slot,w-inBend,slot);
                double x=w-run,half=gap*.5;
                Line(x,slot);
                Arc(x-b*half,slot,x-half,slot+(1-b)*half,x-half,slot+half);
                Arc(x-half,slot+(1+b)*half,x-b*half,h-lane,x,h-lane);
                Line(w-lip,h-lane);
                Arc(w-lip*(1-b),h-lane,w,h-lane+lip*(1-b),w,h-lane+lip);
                Line(w,h-end);
                Arc(w,h-end*(1-b),w-end*(1-b),h,w-end,h);
            }
        }
        outline.Freeze();
        return outline;
    }
    private static void ReturnFinish(DrawingContext d,Glide f,double k)
    {
        double w=f.W,h=f.H;
        var (lane,gap,run,_,_)=TrackShape(f,k);
        var anodized=new LinearGradientBrush{StartPoint=new(.08,0),EndPoint=new(0,1)};
        foreach(var (at,tone) in new (double,string)[]{
            (0,"#CAFCF8"),(.174,"#80C9CC"),(.32,"#386F89"),(.415,"#9AD6D6"),
            (.604,"#DAF5EF"),(.715,"#679CAB"),(.901,"#71BDC7"),(1,"#D7F8FC")})
            anodized.GradientStops.Add(new(Ink.Color(tone),at));
        d.Box(0,0,w,h,0,anodized);
        d.Alpha(k);
        for(int i=0;i<2;i++)
        {
            bool left=i==1?f.Left:!f.Left;
            double x=left?run:w-run,y=i==0?lane+gap*.5:h-lane-gap*.5;
            d.DrawEllipse(Glow("#94174464"),null,new(x,y),lane*1.15,lane);
            double radius=lane*.5+gap*.5;
            double angle=Math.PI*Smooth(.104+.135*i,.584+.135*i,f.T)-Math.PI*.5;
            var beam=new Point(x+(left?1:-1)*radius*Math.Cos(angle),y+radius*Math.Sin(angle));
            d.DrawEllipse(Glow("#F7FFFFFF"),null,beam,lane*.84,lane*.84);
        }
        d.Pop();
    }

    // AV · Pitch a rigid plate in front of a fixed camera. Normalise by
    // the near edge so the far edge recedes without crossing the dock.
    private static void RaisedScreen(DrawingContext d,Pose s,int skin,Palette p,Glide screen,int hover,double time)
    {
        const int columns=14,rows=34;
        var f=screen with {H=s.ElevationHeight};
        double w=f.W,h=f.H,r=f.Radius,t=f.T;
        var (sn,cs)=Math.SinCos(s.ElevationTilt);
        double depth=h*.5*sn/Pose.ElevationDistance;
        double y0=h*.5*cs/(1+depth);
        Point Project(double x,double y)
        {
            double vertical=y-h*.5;
            double perspective=1/(1-vertical*sn/Pose.ElevationDistance);
            return new(w*.5+(x-w*.5)*(1-depth)*perspective,y0+vertical*cs*perspective);
        }
        var shape=ProjectedOutline(w,h,r,Project);
        double seated=1-Smooth(.005,.31,sn);
        if(seated>0)
        {
            d.Alpha(seated);
            d.Shadow(0,0,w,screen.H,r);
            d.Pop();
        }
        double thickness=Math.Min(9,w*.042)*sn;
        d.Alpha(1-seated);
        CastSilhouette(d,shape,5+6*sn);
        d.DrawEllipse(Glow("#65213460"),null,new(w*.5,screen.H+9*sn),w*.547,22*sn+2);
        d.At(0,thickness);
        var frame=new LinearGradientBrush{StartPoint=new(0,.5),EndPoint=new(1,.5)};
        foreach(var (at,color) in new (double,string)[]{
            (0,"#202D48"),(.041,"#B4CCE7"),(.093,"#586C8A"),(.19,"#1E2F4C"),
            (.61,"#657DA1"),(.874,"#334663"),(.953,"#BACBDF"),(1,"#24344C")})
            frame.GradientStops.Add(new(Ink.Color(color),at));
        d.DrawGeometry(frame,Edge("#6C253F66",1.26),shape);
        d.Pop();
        d.At(0,thickness*.3);
        d.DrawGeometry(frame,Edge("#99EFFAFF",1.1),shape);
        d.Pop();d.Pop();

        var face=new DrawingGroup();
        using(var g=face.Open())
        {
            g.PushTransform(new ScaleTransform(300/w,1));
            g.Clip(0,0,w,h,r);
            Surface(g,skin,w,h,time);
            double glaze=sn*(1-Smooth(.471,.795,t));
            g.Alpha(glaze);
            var enamel=new LinearGradientBrush{StartPoint=new(.195,0),EndPoint=new(.746,1)};
            foreach(var (u,color) in new (double,string)[]{
                (0,"#A0BFE6"),(.262,"#415E89"),(.536,"#142444"),
                (.77,"#1B315B"),(.919,"#497CA5"),(1,"#92E0F6")})
                enamel.GradientStops.Add(new(Ink.Color(color),u));
            g.Box(0,0,w,h,0,enamel);
            g.Box(4,4,w-8,h-8,Math.Max(1,r-4),(Brush?)null,"#77DBEDFF",1.55);
            double x=f.Left?1.4*t-.33:1.10-1.4*t;
            var softbox=new LinearGradientBrush
            {
                StartPoint=new(x-.43,.1),EndPoint=new(x+.21,.498)
            };
            softbox.GradientStops.Add(new(Ink.Color("#00EBFFFF"),0));
            softbox.GradientStops.Add(new(Ink.Color("#45D4EEFF"),.377));
            softbox.GradientStops.Add(new(Ink.Color("#C9E7F6FF"),.493));
            softbox.GradientStops.Add(new(Ink.Color("#24E7EFFF"),.532));
            softbox.GradientStops.Add(new(Ink.Color("#00FFFFFF"),1));
            g.Box(0,0,w,h,0,softbox);
            g.Pop();
            DrawLandmarks(g,s,skin,p,f,hover,time,false);
            g.Pop();
            Border(g,skin,w,h,r);
            g.Pop();
        }
        var mesh=new MeshGeometry3D();
        for(int j=0;j<=rows;j++)
        for(int i=0;i<=columns;i++)
        {
            double u=i/(double)columns,v=j/(double)rows;
            var pt=Project(w*u,h*v);
            int n=mesh.Positions.Count;
            mesh.Positions.Add(new(pt.X-w*.5,screen.H*.5-pt.Y,(v-.5)*h*sn));
            mesh.TextureCoordinates.Add(new(u,v));
            if(i>0&&j>0)FaceQuad(mesh,n-columns-2,n-1,n-columns-1,n);
        }
        TexturedMesh(d,face,h,mesh,new Rect(-3,-3,w+6,screen.H+6));
        d.Alpha(sn);d.DrawGeometry(null,Edge("#E9F5FFFF",1.42),shape);d.Pop();
        UprightPins(d,s,skin,p,f,pt=>Project(pt.X,pt.Y));
    }

    // Small gestures retain the material motion of the outer surface.
    private static void TwelfthRow(DrawingContext d,int skin,Palette p,int id,int slot,
        bool hover,double time,int mode,double q,double hand,bool fromTop)
    {
        double drift=1-q,sign=fromTop?-1:1;
        void Content()=>Row(d,skin,p,id,slot,hover,time,0);
        switch(mode)
        {
            case Catalog.Prism:
            {
                double x=123*drift,y=23*drift;
                var mask=SoftHull([new(10+x,0),new(290-x,0),new(290,y),new(290,54-y),
                    new(290-x,54),new(10+x,54),new(10,54-y),new(10,y)],3);
                d.PushClip(mask);
                d.PushTransform(new ScaleTransform(1-.185*drift,1-.16*drift,150,27));
                Content();d.Pop();d.Pop();
                break;
            }
            case Catalog.Crescent:
            {
                double arc=drift*1.33;
                d.At(-hand*42*Math.Sin(arc),sign*15*(1-Math.Cos(arc)));
                d.PushTransform(new RotateTransform(hand*sign*4.4*drift,150,27));
                Content();d.Pop();d.Pop();
                break;
            }
            case Catalog.Switchback:
            {
                double direction=slot%2==0?hand:-hand;
                d.At(84*drift*direction,0);
                d.PushTransform(new ScaleTransform(1-.144*drift,1,direction>0?10:290,27));
                Content();d.Pop();d.Pop();
                break;
            }
            default:
            {
                double scale=Math.Cos(1.235*drift);
                d.PushTransform(new ScaleTransform(1-.14*drift,scale,150,27));
                d.Alpha(Math.Sin(Math.PI*q)*.46);
                d.Box(15,2,270,50,11,Tint(p.Key,p.Accent),p.Line);d.Pop();
                Content();d.Pop();
                break;
            }
        }
    }
}
