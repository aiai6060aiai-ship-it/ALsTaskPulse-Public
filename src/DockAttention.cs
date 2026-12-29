// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;
using static ALsTaskPulse.Motion;

namespace ALsTaskPulse;

// Observe the delivery queue, not the number of unread chats. Old receipts,
// redraws, and promotion from the waiting queue cannot create a second cue.
internal sealed class AttentionEvents(Tracker tracker)
{
    private bool ready=tracker.Ready;
    private Notice[] previous=tracker.Requests.ToArray();
    private readonly List<Notice> batch=[];
    internal bool Outstanding=>batch.Count!=0;
    // An empty first snapshot sets Ready without changing the content revision.
    internal bool NeedsBaseline=>!ready&&tracker.Ready;

    private static bool Same(Notice a,Notice b)
    {
        if(a.Type!=b.Type)return false;
        if(a.Key==b.Key)return true;
        // A Windows prompt can be replaced by the matching formal question.
        if(a.Type!=Signal.Input||a.Key.StartsWith("q:")||!b.Key.StartsWith("q:"))return false;
        if(a.ChatId!=null)return a.ChatId==b.ChatId&&a.Turn==b.Turn;
        return Math.Abs(a.At-b.At)<3000&&(a.Candidates.Length==0||a.Candidates.Contains(b.ChatId));
    }

    internal Signal? Observe()
    {
        var current=tracker.Requests.Concat(tracker.Visible.Select(c=>c.Event)).Concat(tracker.Waiting).ToArray();
        bool initial=NeedsBaseline;
        ready=tracker.Ready;
        var fresh=current.Where(n=>!previous.Any(old=>Same(old,n))&&
            !(initial&&n.Type is Signal.Input or Signal.Approval)).ToArray();
        previous=current;
        if(fresh.Length==0)
        {
            batch.RemoveAll(n=>!current.Any(now=>Same(n,now)));
            return null;
        }
        batch.Clear();
        batch.AddRange(fresh);
        // A single pair of twinkles for the entire batch. Requests and
        // failures take precedence over ordinary completions.
        if(batch.Any(n=>n.Type==Signal.Error))return Signal.Error;
        if(batch.Any(n=>n.Type==Signal.Approval))return Signal.Approval;
        if(batch.Any(n=>n.Type==Signal.Input))return Signal.Input;
        return Signal.Success;
    }
}

// A short, non-interactive cue independent of the running animation.
internal sealed class AttentionGlyph:TimedGlyph
{
    internal AttentionGlyph(Skin skin):base(skin,30){}
    internal Signal Reason {get;private set;}
    internal void Play(Signal reason)
    {
        Reason=reason;
        skin.Icons.Replay(this);
    }
    internal override void Advance(double dt)
    {
        elapsed+=dt/skin.Icons.RowSpeed;
        Awake=elapsed<1.72;
        SetPhase(Awake?elapsed/1.72:0);
    }
    protected override void OnRender(DrawingContext dc)
    {
        if(Phase<=0)return;
        dc.PushTransform(skin.LogoTransform(RenderSize,skin.Icons.Running));
        skin.DrawAttention(dc,Reason,Phase);
        dc.Pop();
    }
}

internal sealed partial class Skin
{
    private static readonly Brush GoldMist=Mist(255,198,43),OrangeMist=Mist(255,134,20),RedMist=Mist(255,65,73);
    private static readonly Brush GoldEdge=ColorOf("#E6AE6500"),OrangeEdge=ColorOf("#F0BF4A00"),RedEdge=ColorOf("#F0BF1832");
    private static Brush Mist(byte r,byte g,byte b)=>Freeze(new RadialGradientBrush(
        Color.FromArgb(236,r,g,b),Color.FromArgb(0,r,g,b)));

    // Primary highlight positions on the 32-unit mark, independent of
    // the ordinary motion cycle. Static emblems use the same landmarks.
    private Point HighlightAnchor=>Kind switch
    {
        SkinKind.Knight=>new(13.75,18.8), SkinKind.Jester=>new(26.35,9.5),
        SkinKind.Lion=>new(23.8,10.6), SkinKind.Wizard=>new(24.7,7.1),
        SkinKind.Ghost=>new(26.4,12.1), SkinKind.RoyalSeal=>new(18,6.4),
        SkinKind.Cinema=>new(27,7), SkinKind.Express=>new(22.55,23.65),
        SkinKind.Calico=>new(7.7,10.1), SkinKind.Honey=>new(12,10.3),
        SkinKind.Polar=>new(20.4,6.9), SkinKind.Robot=>new(16,4.9),
        SkinKind.Orbit=>new(5.4,6.1), SkinKind.Mango=>new(25.7,4.85),
        SkinKind.Sand=>new(26.9,19), SkinKind.Vinyl=>new(26,6.1),
        SkinKind.Cloud=>new(23.5,8.3), SkinKind.Jade=>new(24,7),
        SkinKind.Ink=>new(24.5,23.8), SkinKind.Silver=>new(13,6),
        SkinKind.Carbon=>new(24.7,6.4),
        SkinKind.WingedHeart=>new(19.2,5.8),SkinKind.HeartRocket=>new(26.6,4.6),SkinKind.LoveLetter=>new(24,6.1),
        SkinKind.WingedAce=>new(26.45,6.05),
        _=>new(24,7)
    };
    internal void DrawAttention(DrawingContext d,Signal signal,double phase)
    {
        if(phase is <=0 or >=1)return;
        static double Pulse(double t)=>Math.Abs(t)>=1?0:.5+.5*Math.Cos(Math.PI*t);
        // Leave time for the automatic reveal, then ease back to zero.
        double first=Pulse((phase-.34)/.23),second=.82*Pulse((phase-.72)/.23);
        double light=first+second;
        if(light<.003)return;
        Point spot=HighlightAnchor;
        var (halo,rim)=signal switch
        {
            Signal.Success=>(GoldMist,GoldEdge),
            Signal.Error=>(RedMist,RedEdge),
            _=>(OrangeMist,OrangeEdge)
        };
        double scale=1.55*(.55+.45*light);
        double radius=scale*5.55;
        d.PushOpacity(light);
        d.DrawEllipse(halo,null,spot,radius,radius);
        d.PushTransform(new MatrixTransform(scale,0,0,scale,spot.X,spot.Y));
        d.DrawGeometry(Brushes.White,PenFor(rim,.38),Glint);
        d.Pop();
        double side=spot.X>16?-1:1;
        double y=spot.Y>16?-5:5;
        Glimmer(d,spot.X+5.5*side,spot.Y+y,.77*light,FlameCore);
        d.Pop();
    }
}
