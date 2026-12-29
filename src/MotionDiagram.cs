// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using static ALsTaskPulse.Skin;

namespace ALsTaskPulse;

// A lightweight diagram on each tile. Only the indicated tile plays a
// single pass. The panel on the right uses the full production renderer.
internal sealed class MotionDiagram:FrameworkElement
{
    private static readonly DependencyProperty PhaseProperty=DependencyProperty.Register("Phase",typeof(double),
        typeof(MotionDiagram),new FrameworkPropertyMetadata(1d,FrameworkPropertyMetadataOptions.AffectsRender));
    private readonly MotionPreset mode;
    private readonly Brush ink,fill;
    internal MotionDiagram(MotionPreset mode)
    {
        this.mode=mode;
        Width=112;Height=74;IsHitTestVisible=false;
        HorizontalAlignment=HorizontalAlignment.Center;
        (string start,string end)=mode switch
        {
            MotionPreset.Silk=>("#59B7FF","#305BEB"),
            MotionPreset.Jelly=>("#FF9C60","#ED4E68"),
            MotionPreset.Ripple=>("#49DABC","#068B99"),
            MotionPreset.Pixel=>("#B78CFF","#7340DA"),
            MotionPreset.ArcLift=>("#70C7F0","#1D70B6"),
            MotionPreset.GlidePlane=>("#A69CFF","#5549CA"),
            MotionPreset.PulseBanner=>("#684DFA","#10B4CF"),
            MotionPreset.QuarterTurn=>("#4B94FF","#4A48D9"),
            _=>("#57BFF2","#5451D4")
        };
        ink=ColorOf(end);
        fill=Motion.Freeze(new LinearGradientBrush(ColorOf(start).Color,ColorOf(end).Color,52));
    }
    internal void Play(double rate)
    {
        if(!Motion.Enabled)return;
        BeginAnimation(PhaseProperty,Motion.Tween(0,1,620*Motion.Rate/rate));
    }
    protected override void OnRender(DrawingContext dc)
    {
        double p=(double)GetValue(PhaseProperty);
        void Box(double x,double y,double w,double h,double radius,double alpha=1)
        {
            dc.PushOpacity(alpha);
            dc.DrawRoundedRectangle(fill,null,new Rect(x,y,w,h),radius,radius);
            dc.Pop();
        }
        void Row(double x,double y,double length)
        {
            dc.DrawEllipse(Brushes.White,null,new(x,y),2.5,2.5);
            dc.DrawRoundedRectangle(Brushes.White,null,new(x+6,y-1.5,length,3),1.5,1.5);
        }
        switch(mode)
        {
            case MotionPreset.Silk:
                for(int i=0;i<3;i++)
                {
                    double f=p*(i+1)/3;
                    Box(12+29*f,22-12*f,16+42*f,30+24*f,7+4*f,i==2?1:.15+i*.14);
                }
                dc.PushOpacity(p);Row(51,25,28);Row(51,37,21);Row(51,49,25);dc.Pop();break;
            case MotionPreset.Jelly:
                for(int i=0;i<8;i++)
                    dc.DrawEllipse(ink,null,new(13+i*6,47-26*Math.Sin(i*Math.PI/8)),1.5,1.5);
                double bounce=Math.Sin(p*3*Math.PI)*(1-p);
                double cx=15+58*p,cy=39-22*Math.Abs(bounce);
                dc.PushOpacity(.16);dc.DrawEllipse(ink,null,new(cx,65),23,3);dc.Pop();
                dc.PushTransform(new ScaleTransform(1-.2*bounce,1+.22*bounce,cx,cy));
                dc.DrawEllipse(fill,null,new(cx,cy),23,23);
                dc.DrawEllipse(Brushes.White,null,new(cx-8,cy-9),4.3,3.3);
                dc.DrawEllipse(Brushes.White,null,new(cx-1,cy-13),1.8,1.8);dc.Pop();break;
            case MotionPreset.Ripple:
                for(int i=0;i<3;i++)
                {
                    double f=RevealMotion.Smooth(.16*i,.64+.16*i,p),x=13+i*11;
                    Box(x,9+20*i,64*f,16,6,1-i*.19);
                    dc.PushOpacity(f);Row(x+10,17+20*i,32);dc.Pop();
                }
                break;
            case MotionPreset.Pixel:
                dc.PushTransform(new TranslateTransform(18,8));
                dc.PushClip(PixelTiles.Build(78,58,9.7,.15+.49*p,false));
                Box(0,0,78,58,7);
                dc.Pop();
                for(int i=0;i<4;i++)Box(2+i*6,8+(i%3)*16,5+i,5+i,1,.19+i*.13);
                dc.Pop();break;
            case MotionPreset.ArcLift:
                double right=38+54*p;
                var arc=new StreamGeometry();
                using(var g=arc.Open())
                {
                    g.BeginFigure(new(20,10),true,true);
                    g.LineTo(new(right-8,10),true,true);
                    g.QuadraticBezierTo(new(right,10),new(right,18),true,true);
                    g.BezierTo(new(right,38),new(46,41),new(42,56),true,true);
                    g.QuadraticBezierTo(new(40,64),new(31,64),true,true);
                    g.LineTo(new(20,64),true,true);
                    g.QuadraticBezierTo(new(12,64),new(12,56),true,true);
                    g.LineTo(new(12,18),true,true);
                    g.QuadraticBezierTo(new(12,10),new(20,10),true,true);
                }
                dc.DrawGeometry(fill,null,arc);
                dc.PushOpacity(p);Row(24,23,36*p);Row(24,34,16*p);dc.Pop();
                break;
            case MotionPreset.GlidePlane:
                dc.PushTransform(new SkewTransform(0,-17+10*p,56,37));
                Box(25,18,64,46,8,.22);
                Box(21,13,64,46,8,.52);
                Box(17,8,64,46,8);
                for(int i=0;i<3;i++)Row(28,20+11*i,(34-5*i)*p);
                dc.Pop();break;
            case MotionPreset.PulseBanner:
                double span=18+27*p;
                Box(56-span,16,2*span,42,11);
                DockTransition.PulseStroke(dc,new(56-span,16,2*span,42),.5,1,Brushes.White,2.3);
                break;
            case MotionPreset.QuarterTurn:
                double turn=RevealMotion.Smooth(0,.66,p);
                double open=RevealMotion.Smooth(.6,1,p);
                double longSide=42+38*turn,shortSide=16+7*turn+29*open;
                if(p==1)
                {
                    dc.PushTransform(new RotateTransform(32,56,37));
                    Box(17,26,78,22,9,.18);
                    dc.Pop();
                }
                dc.PushTransform(new RotateTransform(90*(1-turn),56,37));
                Box(56-longSide*.5,37-shortSide*.5,longSide,shortSide,8);
                Row(67-longSide*.5,37-13*open,Math.Max(8,longSide-43));
                dc.PushOpacity(open);Row(27,38,38);Row(27,50,24);dc.Pop();
                dc.Pop();break;
            case MotionPreset.Funnel:
                double l=85-70*p,h=12+18*p;
                var page=new StreamGeometry();
                using(var ctx=page.Open())
                {
                    ctx.BeginFigure(new(l,37-h),true,true);
                    ctx.BezierTo(new(l+28,37-h),new(60,26),new(92,26),true,false);
                    ctx.LineTo(new(92,48),true,false);
                    ctx.BezierTo(new(60,48),new(l+28,37+h),new(l,37+h),true,false);
                }
                dc.DrawGeometry(fill,null,page);
                Box(95,23,6,28,3,.62);
                dc.PushOpacity(p);
                for(int i=0;i<3;i++)
                    dc.DrawRoundedRectangle(Brushes.White,null,new Rect(l+8,26+10*i,(21-4*i)*p,3),1.5,1.5);
                dc.Pop();break;
        }
    }
}
