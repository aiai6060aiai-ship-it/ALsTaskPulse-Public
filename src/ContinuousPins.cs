// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static ALsTaskPulse.RevealMotion;

namespace ALsTaskPulse;

internal sealed partial class DockTransition
{
    private readonly record struct Pin(FrameworkElement Source,FormattedText Value,FormattedText Title,Brush Fill);
    private Pin[]? pins;
    private static readonly Brush LiveInk=Skin.ColorOf("#245BE2"),FinishedInk=Skin.ColorOf("#087961"),
        LiveFill=Skin.ColorOf("#DFEBFF"),FinishedFill=Skin.ColorOf("#D5F7EF");
    private static readonly Typeface LabelFace=new(Skin.Font,FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal);
    private Pin[] PreparePins(bool hasMark)
    {
        if(badge.Child is not StackPanel content)return [];
        double dpi=VisualTreeHelper.GetDpi(badge).PixelsPerDip;
        FormattedText Caption(string text,Brush ink)=>new(text,CultureInfo.CurrentUICulture,
            FlowDirection.LeftToRight,LabelFace,12,ink,dpi);
        return content.Children.OfType<FrameworkElement>().Where(e=>e is TextBlock or Border {Child:TextBlock}).Select((source,i)=>
        {
            bool done=!hasMark||i>0;
            bool failed=source is Border;
            var label=(TextBlock)(source is Border b?b.Child:source);
            var color=skin.Kind==SkinKind.Jade||skin.Kind==SkinKind.Carbon?skin.Text:Skin.ColorOf("#172B48");
            return new Pin(source,Caption(label.Text,failed?Brushes.White:done?FinishedInk:LiveInk),
                Caption(failed?"任务结果":done?"已完成 · 未读":"进行中",color),failed?Skin.FailureBadge:done?FinishedFill:LiveFill);
        }).ToArray();
    }
    private void DrawPins(DrawingContext dc,Stroke f,Func<double,double,Point>? project)
    {
        double t=f.T,w=f.W,h=f.H;
        bool banner=f.Mode==MotionPreset.PulseBanner,arc=f.Mode==MotionPreset.ArcLift;
        Point Map(Point p)=>project==null?p:project(p.X,p.Y);
        bool turn=f.Mode==MotionPreset.QuarterTurn;
        Point Start(double y)=>turn?new(y,h*.5):new(w*.5,h*.5+y-f.Handle.Height*.5);
        Point center=Start(f.HasMark?skin.BadgeMarkY:f.Handle.Height*.5);
        double side=Mix(skin.BadgeMarkSize,skin.HeaderMarkSize,Smooth(.009,.517,t));
        Point home=new(skin.HeaderMarkX,skin.HeaderMarkY);
        double appear=f.HasMark?1:Smooth(.073,.297,t);
        if(turn&&!f.HasMark)appear=Smooth(65,127,w);
        Rect pulse=Rect.Empty;
        if(banner)
        {
            double k=f.Lift;
            double size=Mix(side,Math.Max(18,w-20),k);
            double tall=Mix(side,Math.Clamp(h-62,18,99),k);
            // Large illustrated crests return to their own title-bar slot.
            double x=Mix((w-size)*.5,home.X-side*.5,Smooth(.429,.784,t));
            double y=Mix(center.Y-side*.5,10,Smooth(.004,.364,t))+
                (home.Y-side*.5-10)*Smooth(.457,.771,t);
            pulse=new(x,y,size,tall);
            dc.PushOpacity(appear);
            Banner(dc,pulse,t,k);
            dc.Pop();
        }
        else
        {
            double a=arc?Smooth(.021,.345,t):turn?Smooth(.004,.409,t):Smooth(.021,.456,t);
            Point position=Between(center,home,a);
            if(turn)
            {
                position.Y=Mix(h*.5,home.Y,Smooth(.274,.512,t));
                side=Math.Min(side,h-2);
            }
            var at=Map(position);
            dc.PushOpacity(appear);
            DrawLogo(dc,at.X,at.Y,side);
            dc.Pop();
        }
        pins??=PreparePins(f.HasMark);
        Point? first=null;
        double pair=banner?Smooth(193,241,w)*(1-Smooth(.47,.59,t)):0;
        if(pair>0&&pins.Length==2)
        {
            dc.PushOpacity(pair);
            dc.DrawLine(new Pen(skin.Edge,1),new(.454*w,h-35),new(.454*w,h-20));
            dc.Pop();
        }
        for(int i=0;i<pins.Length;i++)
        {
            bool done=!f.HasMark||i>0;
            var pin=pins[i];
            var source=pin.Source;
            if(source.ActualHeight<=0||source.ActualWidth<=0)continue;
            var from=source.TranslatePoint(new Point(source.ActualWidth*.5,source.ActualHeight*.5),badge);
            var seed=Start(from.Y);
            var counter=drawer.Counter(done);
            Point seat=counter is {ActualHeight:>0,ActualWidth:>0}?
                counter.TranslatePoint(new Point(counter.ActualWidth*.5,counter.ActualHeight*.5),drawer.Root):
                new Point(done?112:73,done&&pins.Length>1?f.Page.Height-77:skin.BodyTop+14.5);
            double targetY=skin.BodyTop+(seat.Y-skin.BodyTop)*(h-skin.BodyTop)/(f.Page.Height-skin.BodyTop);
            Point target=new(seat.X*w/Views.Width,Math.Clamp(targetY,16,Math.Max(16,h-13)));
            Point p;
            double fadeOut;
            if(turn)
            {
                // Carry the measured badge glyphs on the bar's long axis.
                // Separate them vertically before moving across the title.
                double fraction=pins.Length==1?.924:done?.922:.812;
                double x=seed.X+fraction*(w-f.Handle.Height);
                double y=Mix(h*.5,30,Smooth(.274,.512,t));
                bool lower=done&&pins.Length>1;
                double across=lower?Smooth(.607,.817,t):Smooth(.536,.743,t);
                double down=lower?Smooth(.557,.755,t):Smooth(.484,.669,t);
                p=new(Mix(x,target.X,across),Mix(y,Math.Max(y,target.Y),down));
                fadeOut=Smooth(lower?.817:.743,.89,t);
            }
            else if(arc)
            {
                double a=Smooth(.021,.345,t);
                double y=Mix(seed.Y,done&&pins.Length>1?Math.Max(.714*h,target.Y):target.Y,a);
                double inset=f.Inset(y);
                double x=done&&pins.Length>1?w*.5-f.Hand*inset*.5:target.X;
                var position=new Point(Mix(seed.X,x,a),y);
                p=Between(position,target,Smooth(.471,.813,t));
                inset=f.Inset(p.Y);
                p.X=f.Left?Math.Min(p.X,w-inset-18):Math.Max(p.X,inset+18);
                fadeOut=Smooth(done?.813:.621,done?.912:.755,t);
            }
            else if(banner)
            {
                double across=Smooth(.019,.306,t);
                double end=pins.Length==1?(done?.666:.59):done?.871:.318;
                p=new(Mix(seed.X,w*end,across),Mix(seed.Y,h-27.5,Smooth(.105,.34,t)));
                p=Between(p,target,done?Smooth(.496,.821,t):Smooth(.448,.785,t));
                if(!done||!f.HasMark)
                {
                    double floor=pulse.Bottom+11+10*Smooth(.121,.318,t);
                    // An unread-only badge starts as a single glyph in the
                    // centre, before there is a logo above it to clear.
                    p.Y=Mix(p.Y,Math.Max(p.Y,floor),f.HasMark?1:Smooth(.035,.19,t));
                }
                fadeOut=Smooth(done?.821:.785,.895,t);
            }
            else
            {
                p=Between(seed,target,Smooth(.021,done?.543:.456,t));
                fadeOut=Smooth(.56,.80,t);
            }
            // A single count travels between the two measured slots. Hand
            // it back to the styled label only when their centres coincide.
            if(counter!=null&&counter.Opacity!=fadeOut)counter.Opacity=fadeOut;
            if(fadeOut>=1)continue;
            var at=Map(p);
            // The knight and seal have taller digits and larger gaps than
            // the classic badge. Keep the rule in the moving gap on both
            // the opening stroke and the reverse stroke.
            if(i==0)first=at;
            else if(first is {} upper&&t<.18)
            {
                var gap=at-upper;
                double cap=(1-Smooth(.011,.18,t))*Smooth(17,23,turn?gap.Length:gap.Y);
                Point mid=Between(upper,at,.5);
                dc.PushOpacity(cap);
                Vector axis=turn&&gap.Length>0?new Vector(gap.Y,-gap.X)*(11/gap.Length):new(11,0);
                dc.DrawLine(new Pen(skin.Edge,1),mid-axis,mid+axis);
                dc.Pop();
            }
            double a1=Smooth(.025,.124,t);
            if(a1<1)
            {
                // Move the badge's existing glyphs, including the user's own
                // digit font, from their measured (and DPI-rounded) positions.
                dc.PushOpacity(1-a1);
                dc.PushClip(new RectangleGeometry(new Rect(at.X-source.ActualWidth*.5,at.Y-source.ActualHeight*.5,
                    source.ActualWidth,source.ActualHeight)));
                dc.DrawRectangle(digits,null,new Rect(at.X-from.X,at.Y-from.Y,f.Handle.Width,f.Handle.Height));
                dc.Pop();dc.Pop();
            }
            if(a1<=0)continue;
            dc.PushOpacity(a1*(1-fadeOut));
            double width=Math.Max(22,pin.Value.Width+9);
            if(pair>0)
            {
                dc.PushOpacity(pair);
                dc.DrawText(pin.Title,new(at.X-width*.5-7-pin.Title.Width,at.Y-pin.Title.Height*.5));
                dc.Pop();
            }
            dc.DrawRoundedRectangle(pin.Fill,null,new(at.X-width*.5,at.Y-8.5,width,17),8,8);
            dc.DrawText(pin.Value,new(at.X-pin.Value.Width*.5,at.Y-pin.Value.Height*.5));
            dc.Pop();
        }
    }

    private static readonly Brush PulseFill=Motion.Freeze(new LinearGradientBrush(new GradientStopCollection
    {
        new(Skin.ColorOf("#6D4EFF").Color,0),new(Skin.ColorOf("#495CEB").Color,.41),
        new(Skin.ColorOf("#377BEA").Color,.71),new(Skin.ColorOf("#1BBADB").Color,1)
    },new Point(.036,.05),new Point(.954,.847)));
    private static readonly Brush JadeFill=Motion.Freeze(new LinearGradientBrush(
        Skin.ColorOf("#ADFFD3").Color,Skin.ColorOf("#54EAB6").Color,48)),
        JadeInk=Skin.ColorOf("#0D362A"),InkFill=Skin.ColorOf("#BD412B"),
        CyanLight=Glow(0x52,22,225,219),VioletLight=Glow(0x30,168,182,253);

    private void Banner(DrawingContext dc,Rect rect,double t,double k)
    {
        double a=Smooth(.002,.235,k),w=rect.Width,h=rect.Height;
        if(a<1)
        {
            dc.PushOpacity(1-a);
            DrawLogo(dc,rect.X+w*.5,rect.Y+h*.5,h);
            dc.Pop();
        }
        if(a==0)return;
        double radius=Mix(.282*h,18,k);
        dc.PushOpacity(a);
        dc.PushClip(new RectangleGeometry(rect,radius,radius));
        dc.DrawRectangle(skin.Kind switch{SkinKind.Jade=>JadeFill,SkinKind.Ink=>InkFill,_=>PulseFill},null,rect);
        if(skin.Kind==SkinKind.Cloud)
        {
            dc.PushOpacity(k);
            dc.DrawEllipse(CyanLight,null,new(rect.X+.8*w,rect.Y+1.21*h),.55*w,.79*h);
            dc.DrawEllipse(VioletLight,null,new(rect.X+.47*w,rect.Y-.47*h),.425*w,.91*h);
            dc.Pop();
        }
        PulseStroke(dc,rect,.498+.068*k*Math.Cos(Math.PI*Smooth(.053,.784,t)),k,
            skin.Kind==SkinKind.Jade?JadeInk:Brushes.White,Mix(h*.059,3.65,k));
        dc.Pop();dc.Pop();
    }
    internal static void PulseStroke(DrawingContext dc,Rect r,double center,double k,Brush ink,double thickness)
    {
        double h=r.Height,cy=r.Y+h*.5,cx=r.X+r.Width*center,amplitude=h*.25*(1-.139*k);
        double sx=Math.Min(h*(.613+.387*k),r.Width*.88);
        double rim=Math.Min(Mix(.174*h,19,k),r.Width*.16);
        var wave=new StreamGeometry();
        using(var g=wave.Open())
        {
            g.BeginFigure(new(r.X+rim,cy),false,false);
            g.LineTo(new(cx-.267*sx,cy),true,true);
            g.LineTo(new(cx-.125*sx,cy-amplitude),true,true);
            g.LineTo(new(cx+.125*sx,cy+amplitude),true,true);
            g.LineTo(new(cx+.267*sx,cy),true,true);
            g.LineTo(new(r.Right-rim,cy),true,true);
        }
        dc.DrawGeometry(null,new Pen(ink,thickness){LineJoin=PenLineJoin.Round,
            StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round},wave);
    }
}
