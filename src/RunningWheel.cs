// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static ALsTaskPulse.RevealMotion;

namespace ALsTaskPulse;

// The original TextBlock still owns measurement, accessibility and the resting
// pixels. Only the running row is projected while the count is turning.
internal sealed class RunningWheel:StackPanel
{
    private const double Duration=.300;
    private readonly TextBlock label;
    internal int Value {get;}
    private Turn? turn;
    internal bool Active=>turn!=null;
    internal double Progress=>turn?.Time/Duration??1;
    internal int Direction=>turn is {} t?Math.Sign(t.ToValue-t.From.Value):0;
    private sealed record Face(int Value,Drawing Ink,double Width,double Height,double Left,
        Drawing? Tens,Drawing? Units,double Split);
    private sealed class Turn(Face from,int to)
    {
        public readonly Face From=from;
        public readonly int ToValue=to;
        public Face? To;
        public double Time;
    }

    public RunningWheel(TextBlock label,int count)
    {
        this.label=label;
        Value=Math.Min(count,100); // The visible label saturates at 99+.
    }

    private Face? Capture()
    {
        if(label.ActualWidth<=0||VisualTreeHelper.GetDrawing(label) is not {} ink||ink.Bounds.IsEmpty)return null;
        double width=label.ActualWidth;
        double left=VisualTreeHelper.GetOffset(label).X-ActualWidth/2;
        Drawing content=ink;
        while(content is DrawingGroup {Children.Count:1,Transform:null} group)content=group.Children[0];
        // Use the font's own shaped glyphs. A rectangular cut between digits
        // can carry a sliver of a neighbouring glyph at fractional DPI.
        if(Value is >=10 and <=99&&content is GlyphRunDrawing {GlyphRun.GlyphIndices.Count:2} digits)
        {
            var run=digits.GlyphRun;
            double split=run.BaselineOrigin.X+run.AdvanceWidths[0];
            Drawing Single(int i,double x)=>Motion.Freeze(new GlyphRunDrawing(digits.ForegroundBrush,
                new GlyphRun(run.GlyphTypeface,run.BidiLevel,run.IsSideways,run.FontRenderingEmSize,run.PixelsPerDip,
                    [run.GlyphIndices[i]],new Point(x,run.BaselineOrigin.Y),[run.AdvanceWidths[i]],
                    run.GlyphOffsets is {Count:2} offsets?[offsets[i]]:null,null,null,null,null,run.Language)));
            return new(Value,ink,width,label.ActualHeight,left,Single(0,run.BaselineOrigin.X),Single(1,split),split);
        }
        return new(Value,ink,width,label.ActualHeight,left,null,null,0);
    }

    internal void ContinueFrom(RunningWheel previous)
    {
        // A changed unread row can replace the badge during a turn. Keep the
        // current pair of drawings, not a chain of detached controls.
        turn=previous.turn;
        if(turn?.To==null)
        {
            var from=turn?.From??(Value==previous.Value?null:previous.Capture());
            turn=from!=null&&from.Value!=Value?new Turn(from,Value):null;
        }
        if(Active)label.Opacity=0;
    }
    internal void Finish()
    {
        if(!Active)return;
        turn=null;label.Opacity=1;InvalidateVisual();
    }
    internal void Advance(double seconds)
    {
        if(turn is not {} t)return;
        // A reversal retraces the last frame. For bursts, finish the visible
        // pair quickly and go straight to the latest count without a queue.
        bool reverse=t.From.Value==Value;
        t.Time+=seconds*(reverse?-1:t.ToValue==Value?1:3);
        if(reverse&&t.Time<=0){Finish();return;}
        if(t.Time>=Duration-1e-9)
        {
            if(t.ToValue==Value||t.To==null){Finish();return;}
            turn=new Turn(t.To,Value);
        }
        InvalidateVisual();
    }

    private RectangleGeometry? clip;
    private LinearGradientBrush? edges;
    protected override void OnRender(DrawingContext dc)
    {
        if(turn is not {} t)return;
        t.To??=Capture();
        if(t.To is not {} next){Finish();return;}
        var old=t.From;
        double fraction=Math.Clamp(t.Time/Duration,0,1);
        double p=Smooth(0,1,1-Math.Pow(1-fraction,1.3));
        double h=label.ActualHeight,top=VisualTreeHelper.GetOffset(label).Y;
        bool whole=(old.Value>=10&&old.Tens==null)||(next.Value>=10&&next.Tens==null);
        double Offset(Face f)=>f.Left+f.Width/2+(!whole?f.Split/2:0);
        double x=Offset(old)+(Offset(next)-Offset(old))*p;
        double dir=Direction;

        // The mask is confined to this row, including when a gold unread
        // count is immediately below it. No layout changes on animation frames.
        var bounds=new Rect(0,top-.08*h,ActualWidth,h*1.16);
        if(clip?.Rect!=bounds)
        {
            clip=Motion.Freeze(new RectangleGeometry(bounds));
            edges=Motion.Freeze(new LinearGradientBrush(new GradientStopCollection {
                new(Colors.Transparent,0),new(Colors.Black,.20),new(Colors.Black,.80),new(Colors.Transparent,1)
            },new Point(0,bounds.Top),new Point(0,bounds.Bottom)){MappingMode=BrushMappingMode.Absolute});
        }
        dc.PushClip(clip);
        dc.PushOpacityMask(edges!);
        void Slot(Face face,bool tens,double v)
        {
            double q=Math.Abs(v);
            if(q>=.87)return;
            bool split=!whole&&face.Value>=10;
            double sx=1-.045*q,sy=1-.39*q*q;
            double origin=tens?face.Split/2:(face.Width+(split?face.Split:0))/2;
            double cx=ActualWidth/2+(tens?face.Left+origin:x);
            if(tens&&old.Value/10==next.Value/10)
                cx+=(1-p)*(old.Left+old.Split/2-next.Left-next.Split/2);
            double cy=top+h/2+dir*h*.852*v;
            dc.PushOpacity(1-Smooth(.24,.87,q));
            dc.PushTransform(new MatrixTransform(sx,0,0,sy,cx-origin*sx,cy-face.Height/2*sy));
            dc.DrawDrawing(split?(tens?face.Tens:face.Units):face.Ink);
            dc.Pop();dc.Pop();
        }
        if(!whole&&old.Value%10==next.Value%10)Slot(next,false,0);
        else {Slot(old,false,-p);Slot(next,false,1-p);}
        if(!whole)
        {
            double u=Smooth(.075,1,fraction);
            if(old.Value>=10&&old.Value/10==next.Value/10)Slot(next,true,0);
            else
            {
                if(old.Value>=10)Slot(old,true,-u);
                if(next.Value>=10)Slot(next,true,1-u);
            }
        }
        dc.Pop();dc.Pop();
    }
}
