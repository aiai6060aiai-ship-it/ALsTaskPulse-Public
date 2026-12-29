// SPDX-License-Identifier: MPL-2.0
using static PulsePreview.Pose;

namespace PulsePreview;

internal static partial class PanelArt
{
    private static void DrawSecondSet(DrawingContext d,Pose s,int skin,Rect r,double cx,double cy,
        bool left,int hover,double time)
    {
        double w=r.Width,h=r.Height;
        double x=Math.Clamp(s.X.Value,0,1);
        var pal=Palette.All[skin];
        double radius=15+(pal.Radius-15)*Math.Clamp(s.WidthProgress,0,1);
        if(s.Mode==Catalog.Drop)
        {
            Tether(d,skin,s,r,cx,cy,left);
            double stretch=Math.Abs(s.ListMotion);
            radius=15+(Math.Min(w,h)*.5-15)*Smooth(0,.66,s.Pull);
            radius+=(pal.Radius+stretch*17-radius)*Smooth(0,.92,s.Spread);
        }

        d.At(r.Left,r.Top);
        d.Shadow(0,0,w,h,radius);
        if(s.Mode==Catalog.Pleat && x>.001 && s.HeightProgress<1)
        {
            FoldPage(d,s,skin,w,h,radius,left,hover,time);
            d.Pop();
            return;
        }
        d.Clip(0,0,w,h,radius);
        switch(s.Mode)
        {
            case Catalog.Slide:
                // A rigid page travels behind the edge. No scaling of the typography.
                double shown=Smooth(.12,.33,x);
                if(shown<1)Handle(d,s,skin,w,h,time,1-Smooth(.005,.115,x));
                double mask=Math.Min(50,2*(300-w));
                if(shown==1&&mask>.05)Surface(d,skin,w,h,time);
                if(shown>0)
                {
                    if(mask>.05)
                    {
                        var start=new Point(left?mask:w-mask,0);
                        var end=new Point(left?0:w,0);
                        d.PushOpacityMask(new LinearGradientBrush(Colors.Black,Colors.Transparent,0){
                            MappingMode=BrushMappingMode.Absolute,StartPoint=start,EndPoint=end});
                    }
                    d.Alpha(shown);
                    d.At(left?w-300:0,0);
                    Page(d,s,skin,left,hover,time);
                    d.Pop();d.Pop();
                    if(mask>.05)d.Pop();
                    double shade=1-Smooth(.72,1,x);
                    d.Alpha(shown*shade);
                    d.Box(left?0:w-22,0,22,h,0,Tint("#00141B40","#43141B40",left?180:0));
                    d.Pop();
                }
                break;
            case Catalog.Scroll:
                double raised=Smooth(0,.25,x);
                Surface(d,skin,w,h,time);
                Heading(d,skin,w,hover,Smooth(162,235,w),Smooth(263,297,w));
                double size=24+6*raised;
                Mark(d,skin,21+9*raised-size/2,19+10*raised-size/2,size);
                Counter(d,pal,skin,s.Target.Count,w,1-Smooth(0,.09,x));
                if(h>62&&x>.26)
                {
                    d.Alpha(Smooth(260,300,w));
                    d.Clip(0,58,w,h-58);
                    DrawContent(d,skin,pal,s,hover,time,left);
                    d.Pop();d.Pop();
                }
                Roll(d,skin,0,w,h,Smooth(.12,.36,x)*(1-Smooth(.74,.975,x)),20);
                break;
            case Catalog.Drop:
                double spread=s.Spread;
                double body=Smooth(.77,.989,spread);
                Surface(d,skin,w,h,time);
                if(body>0)
                {
                    d.Alpha(body);
                    d.At((w-300)*.5,9*(1-body));
                    DrawContent(d,skin,pal,s,hover,time,left);
                    d.Pop();d.Pop();
                }
                double dock=Smooth(.1,.81,spread);
                double logo=24+18*s.Pull-12*dock;
                double mx=w*.5+(30-w*.5)*dock;
                double my=(19+(h*.5-19)*Smooth(0,.7,s.Pull))*(1-dock)+29*dock;
                Heading(d,skin,w,hover,Smooth(.78,.98,spread),Smooth(.8,.99,spread));
                Mark(d,skin,mx-logo/2,my-logo/2,logo);
                Counter(d,pal,skin,s.Target.Count,w,1-Smooth(0,.16,s.Pull));
                break;
            default:
                if(x<.5)Handle(d,s,skin,w,h,time,1);
                else Page(d,s,skin,left,hover,time);
                break;
        }
        d.Pop();
        Border(d,skin,w,h,radius);
        d.Pop();
    }

    private static void Handle(DrawingContext d,Pose s,int skin,double w,double h,double time,double opacity)
    {
        Surface(d,skin,w,h,time);
        d.Alpha(opacity);
        d.At((w-42)*.5,(h-84)*.5);
        Mark(d,skin,9,7,24);
        Counter(d,Palette.All[skin],skin,s.Target.Count,42,1);
        d.Pop();d.Pop();
    }

    private static void Page(DrawingContext d,Pose s,int skin,bool left,int hover,double time)
    {
        Surface(d,skin,300,s.FullHeight,time);
        DrawContent(d,skin,Palette.All[skin],s,hover,time,left);
        Heading(d,skin,300,hover,1,1);
        Mark(d,skin,15,14,30);
    }

    // A narrow curved lip is visible only while material is passing over the roll.
    private static void Roll(DrawingContext d,int skin,double x,double width,double bottom,double opacity,double depth)
    {
        if(opacity<.002)return;
        double y=bottom-depth;
        var paper=skin switch{1=>"#E8F2FF",2=>"#243934",3=>"#F7EEDC",_=>"#544087"};
        d.Alpha(opacity);
        d.Box(x,y-depth*.55,width,depth*.7,0,Tint("#000F1837","#500F1837"));
        d.Box(x,y,width,depth,depth*.37,paper);
        d.Box(x,y,width,depth*.65,depth*.26,Tint("#00FFFFFF","#A6FFFFFF"));
        d.Box(x,y+.47*depth,width,.53*depth,depth*.22,Tint("#00FFFFFF","#543B466C"));
        d.Line(x+depth*.32,y+.36*depth,x+width-depth*.32,y+.36*depth,"#AFFFFFFF",.9);
        d.Pop();
    }

    private static void FoldPage(DrawingContext d,Pose s,int skin,double w,double h,double radius,bool left,int hover,double time)
    {
        double turn=Smooth(.015,.43,s.X.Value);
        double ink=Smooth(.29,.72,s.X.Value)*Smooth(.09,.32,s.Y.Value);
        if(turn<1)
        {
            d.Clip(0,0,w,h,radius);
            Handle(d,s,skin,w,h,time,1-turn);
            d.Pop();
            Border(d,skin,w,h,radius);
        }
        if(turn<=0)return;
        // Draw the page once and project the same artwork on every hinged leaf.
        var page=new DrawingGroup();
        using(var face=page.Open())
        {
            face.Clip(0,0,w,s.FullHeight,radius);
            Surface(face,skin,w,s.FullHeight,time);
            if(ink>0)
            {
                face.Alpha(ink);
                face.At((w-300)*.5,0);
                DrawContent(face,skin,Palette.All[skin],s,hover,time,left);
                Heading(face,skin,300,hover,1,1);
                Mark(face,skin,15,14,30);
                face.Pop();face.Pop();
            }
            face.Pop();
            Border(face,skin,w,s.FullHeight,radius);
        }
        d.Alpha(turn);
        Fold(d,page,0,w,s.FullHeight,h,6,left,radius);
        d.Pop();
    }

    // Each adjacent pair has the same hinge depth. Orthographic foreshortening
    // is cos(angle), the view across a fold is proportional to sin(angle).
    private static void Fold(DrawingContext d,Drawing page,double start,double width,double height,double projected,
        int bands,bool left,double radius)
    {
        double cos=Math.Clamp(projected/height,.001,1);
        double sin=Math.Sqrt(1-cos*cos);
        double stride=height/bands;
        double tilt=(left?-1:1)*Math.Min(14,stride*.22)*sin;
        for(int i=0;i<bands;i++)
        {
            double y=i*stride;
            double shift=i%2==0?0:tilt;
            double slope=(i%2==0?tilt:-tilt)/stride;
            d.PushTransform(new MatrixTransform(1,0,slope,cos,shift-slope*y,0));
            // Overlap by half a display pixel to avoid transparent seams at the hinges.
            double bleed=.55/cos;
            d.Clip(start,y-(i==0?0:bleed),width,stride+(i==0?0:bleed));
            d.DrawDrawing(page);
            if(radius>0)d.Clip(start,0,width,height,radius);
            d.Alpha(sin);
            var shade=i%2==0?Tint("#16334975","#9C142850"):Tint("#AAFFFFFF","#00FFFFFF");
            d.Box(start,y,width,stride,0,shade);
            if(i>0)d.Line(start,y,start+width,y,i%2==0?"#B1FFFFFF":"#8E202E55",.85/cos);
            d.Pop();
            if(radius>0)d.Pop();
            d.Pop();d.Pop();
        }
    }

    // The tether is tangent to the rounded end cap. Its waist thins under
    // tension, then disappears behind the growing sheet as it catches up.
    private static void Tether(DrawingContext d,int skin,Pose s,Rect r,double cx,double cy,bool left)
    {
        double amount=Smooth(.01,.32,s.Pull)*(1-Smooth(.38,.84,s.Spread));
        if(amount<.001)return;
        double dx=cx+(left?-138:138)-r.Left-r.Width*.5;
        double dy=cy-r.Top-r.Height*.5;
        double length=Math.Sqrt(dx*dx+dy*dy);
        double tail=18-7*s.Spread;
        double start=Math.Min(32,r.Width*.29);
        if(length<start+tail*.7)return;
        double waist=length*.60,bend=(length-start)*.18;
        double neck=4.8+10*(1-s.Pull)+14*s.Spread;
        var path=new StreamGeometry();
        using(var c=path.Open())
        {
            c.BeginFigure(new(start,-30),true,true);
            c.BezierTo(new(start+bend,-neck),new(waist-bend,-neck),new(waist,-neck),true,true);
            c.BezierTo(new(waist+bend,-neck),new(length-bend,-tail),new(length,-tail),true,true);
            c.ArcTo(new(length,tail),new(tail,tail),0,false,SweepDirection.Clockwise,true,true);
            c.BezierTo(new(length-bend,tail),new(waist+bend,neck),new(waist,neck),true,true);
            c.BezierTo(new(waist-bend,neck),new(start+bend,neck),new(start,30),true,true);
        }
        var color=skin switch{1=>"#CBDEFF",2=>"#18463C",3=>"#EADBC1",_=>"#7352AD"};
        var rim=skin is 2 or 4?"#7387CBD3":"#ECFFFFFF";
        d.Alpha(amount);
        d.At(r.Left+r.Width*.5,r.Top+r.Height*.5);
        d.PushTransform(new RotateTransform(Math.Atan2(dy,dx)*180/Math.PI));
        d.At(0,3);
        d.DrawGeometry(Fill("#231B2C60"),Edge("#101A284D",5),path);
        d.Pop();
        d.DrawGeometry(Tint(color,skin is 2 or 4?"#27465D":"#FAFCFF",55),Edge(rim,1.3),path);
        d.Dot(length,0,tail*.42,Palette.All[skin].Action);
        d.Dot(length-2,-2,tail*.14,"#A6FFFFFF");
        d.Pop();d.Pop();d.Pop();
    }
}
