// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ALsTaskPulse;

// Each list owns a persistent viewport. Rows just outside the viewport are kept
// warm, while the rest only take up space in the extent, not in the visual tree.
internal sealed class TaskRows:Panel
{
    public const int Pitch=54;
    public sealed record Item(Chat? Chat,Notice? Request=null,bool Done=false,string? Heading=null,HistoryChat? History=null)
    {
        public string Key=>Heading??Request?.Key??History?.Id??Chat!.Key;
    }

    private sealed class Entry(Item item,string caption,FrameworkElement view)
    {
        public readonly Item Item=item;
        public readonly string Caption=caption;
        public readonly FrameworkElement View=view;
        public int Slot=-1;
        private DockSpring y,visibility;
        private bool leaving;
        private double reveal=1;
        private readonly TranslateTransform shift=new();
        private MatrixTransform? stretch;
        private bool tiled;
        public double Top=>y.Position;
        public void Rebase(double distance){y.Translate(distance);Paint();}
        public void ContinueFrom(Entry previous)
        {
            // A new caption rebuilds the button, not the task's trajectory.
            Slot=previous.Slot;y=previous.y;visibility=previous.visibility;
            leaving=previous.leaving;
            View.RenderTransform=shift;
            Paint();
        }

        public void Place(int index,bool animate,double? origin)
        {
            double top=index*Pitch;
            if(Slot<0)
            {
                // Use a neighbour's motion when the row can enter through
                // the edge. Only fade in place for an interior replacement.
                bool inserted=animate&&!origin.HasValue;
                y.Aim(origin??(top+(inserted?6:0)),false);
                visibility.Aim(!inserted,false);
                View.RenderTransform=shift;
            }
            leaving=false;Slot=index;
            y.Aim(top,animate,7);
            visibility.Aim(true,animate);
            Paint();
        }
        public void Retire(bool fold,int travel)
        {
            leaving=true;View.IsHitTestVisible=false;
            if(travel!=0)y.Aim((Slot+travel)*Pitch,true,7);
            else if(!fold)visibility.Aim(false,true);
        }
        public bool Advance(double dt,MotionPreset effect)
        {
            if(!y.Moving&&!visibility.Moving)return false;
            y.Advance(dt,effect);visibility.Advance(dt,effect);
            Paint();
            return y.Moving||visibility.Moving;
        }
        private void Paint()
        {
            shift.Y=y.Position-Slot*Pitch;
            double a=tiled||stretch!=null?1:Math.Clamp((visibility.Position-.65)/.35,0,1);
            View.Opacity=a*a*(3-2*a)*reveal;
            View.IsHitTestVisible=!leaving&&a>.65&&reveal>.6;
        }
        private void ClearEffect()
        {
            if(tiled){View.Clip=null;tiled=false;}
            if(stretch!=null){View.RenderTransform=shift;stretch=null;}
        }
        public void Reveal(double progress,double scroll,double clip,bool left,MotionPreset effect)
        {
            if((effect.Continuous()||effect is MotionPreset.Pixel or MotionPreset.Funnel)&&double.IsFinite(clip))
            {
                // Intersect both edges so the first new task and rows revealed
                // at the fold use the same curve even in a scrolled viewport.
                double top=Math.Max(Top,scroll),bottom=Math.Min(Top+Pitch,clip);
                double q=Math.Clamp(Math.Min((bottom-top)/Pitch,visibility.Position),0,1);
                if(q<.99995)
                {
                    double width=View.ActualWidth>0?View.ActualWidth:Views.Width-16;
                    shift.X=0;
                    if(effect==MotionPreset.Pixel)
                    {
                        if(stretch!=null)ClearEffect();
                        tiled=true;
                        View.Clip=q<=0?Geometry.Empty:PixelTiles.Build(width,Pitch,10,q,left);
                        reveal=q<=0?0:1;
                        Paint();
                    }
                    else if(effect.Continuous())
                    {
                        if(tiled)ClearEffect();
                        stretch??=new();
                        double tail=1-q,hand=left?1:-1,sign=Top<scroll?-1:1;
                        reveal=RevealMotion.Smooth(.03,.79,q);
                        Paint();
                        var m=Matrix.Identity;
                        if(effect==MotionPreset.ArcLift)m.Translate(-hand*18*tail,sign*6*tail);
                        else if(effect==MotionPreset.QuarterTurn)m.RotateAt(sign*3.4*tail,32,Pitch*.5);
                        else if(effect==MotionPreset.GlidePlane)
                        {
                            double skew=sign*hand*tail*.04925;
                            m.M12=skew;m.OffsetY=-skew*width*.5;
                        }
                        else m.ScaleAt(1-.076*tail,1,32,Pitch*.5);
                        m.Translate(0,shift.Y);
                        stretch.Matrix=m;
                        View.RenderTransform=stretch;
                    }
                    else
                    {
                        if(tiled)ClearEffect();
                        stretch??=new();
                        double sx=.72+.28*q,sy=.62+.38*q;
                        reveal=RevealMotion.Smooth(.22,.91,q);
                        Paint();
                        stretch.Matrix=new(sx,0,0,sy,left?0:width*(1-sx),
                            shift.Y+(top+bottom)/2-Top-sy*Pitch/2);
                        View.RenderTransform=stretch;
                    }
                    return;
                }
            }
            bool reset=tiled||stretch!=null;
            if(reset)ClearEffect();
            bool ripple=effect==MotionPreset.Ripple;
            // Travel with the moving list cutoff even when the outer
            // silhouette has already reached its full size.
            double fraction=ripple?Math.Clamp((clip-Top)/44,0,1):1;
            double slide=ripple?(left?-1:1)*((1-progress)*58+(1-fraction)*40+
                Math.Clamp(y.Velocity*.008,-18,18)):0;
            double alpha=Math.Clamp((progress-.02)/.75,0,1);
            alpha=alpha*alpha*(3-2*alpha)*(.15+.85*fraction);
            if(!reset&&shift.X==slide&&reveal==alpha)return;
            shift.X=slide;reveal=alpha;Paint();
        }
        public void Finish()
        {
            if(tiled||stretch!=null){ClearEffect();reveal=1;}
            y.Aim(Slot*Pitch,false);visibility.Aim(true,false);Paint();
        }
    }
    private readonly Dictionary<string,Entry> active=new(),retiring=new();
    private IReadOnlyList<Item> items=[];
    private readonly Func<Chat,string> label;
    private readonly Func<Item,FrameworkElement> factory;
    private readonly bool dock;
    private int first=-1,last=-1,requests;
    private double limit,hold;
    private bool animating;
    public double TargetHeight {get;private set;}
    public readonly SmoothScroll Scroll;
    public TaskRows(Func<Chat,string> label,Func<Item,FrameworkElement> factory,bool dock=false)
    {
        this.label=label;this.factory=factory;this.dock=dock;
        Scroll=Skin.Scroll(this,1);
        Scroll.ScrollChanged+=(_,_)=>Realize(false);
        ClipToBounds=true;
    }
    public void Set(IReadOnlyList<Item> next,double maxHeight,bool animate=false,bool folding=false,bool resetScroll=false)
    {
        double offset=resetScroll?0:Scroll.VerticalOffset;
        int anchor=(int)(offset/Pitch);
        // Keep the same task under the pointer when new results arrive above it.
        if(anchor>0&&anchor<items.Count)
        {
            string key=items[anchor].Key;
            int index=0;
            while(index<next.Count&&next[index].Key!=key)index++;
            if(index<next.Count)offset+=(index-anchor)*Pitch;
        }
        int previousCount=items.Count;
        items=next;
        requests=items.TakeWhile(t=>t.Request!=null).Count();
        limit=maxHeight>=Pitch?Math.Floor(maxHeight/Pitch)*Pitch:Math.Max(1,Math.Floor(maxHeight));
        double extent=items.Count*Pitch;
        double clamped=Math.Clamp(offset,0,Math.Max(0,extent-limit));
        bool sameScroll=Math.Abs(clamped-Scroll.VerticalOffset)<1;
        animating=dock&&animate&&(sameScroll||clamped==0);
        if(animating&&!sameScroll)
        {
            // Folding a scrolled list changes its logical origin immediately.
            // Its visible rows must depart from their old screen positions.
            foreach(var row in active.Values)row.Rebase(clamped-Scroll.VerticalOffset);
            foreach(var row in retiring.Values)row.Rebase(clamped-Scroll.VerticalOffset);
        }
        hold=animating?Math.Max(hold,TargetHeight):0;
        TargetHeight=Math.Min(extent,limit);
        // A shrinking viewport must still be able to paint the departing rows.
        // Only the section clip changes until the last spring comes to rest.
        Height=Math.Max(extent,hold);
        Scroll.MaxHeight=Math.Max(limit,hold);
        if(dock)Scroll.Height=Math.Max(TargetHeight,hold);
        if(clamped!=Scroll.VerticalOffset)Scroll.ScrollToVerticalOffset(clamped);
        Realize(true,clamped,previousCount,folding,sameScroll);
    }
    private void Realize(bool changed,double? top=null,int previousCount=0,bool folding=false,bool sameScroll=false)
    {
        var offset=top??Scroll.VerticalOffset;
        int begin=Math.Max(0,(int)Math.Floor(offset/Pitch)-1);
        int end=Math.Min(items.Count,(int)Math.Ceiling((offset+Scroll.MaxHeight)/Pitch)+1);
        if(!changed&&first==begin&&last==end)return;
        bool slide=changed&&animating;
        bool dialogMotion=!dock&&IsVisible&&changed&&sameScroll&&Motion.Enabled;
        first=begin;last=end;
        if(!slide)ClearRetiring();
        var keys=new HashSet<string>();
        // Bound the retained run. New entries above it travel down with the
        // first retained row, displaced entries leave through the other edge.
        Entry? head=null,tail=null;
        int headIndex=-1,tailIndex=-1;
        for(int i=begin;i<end;i++)
        {
            var key=items[i].Key;keys.Add(key);
            if(slide&&!folding&&active.TryGetValue(key,out var common))
            {
                if(head==null){head=common;headIndex=i;}
                tail=common;tailIndex=i;
            }
        }
        double lead=headIndex*Pitch-(head?.Top??0);
        double trail=tailIndex*Pitch-(tail?.Top??0);
        foreach(var key in active.Keys.Where(k=>!keys.Contains(k)).ToArray())
        {
            var row=active[key];active.Remove(key);
            if(slide)
            {
                int travel=head!=null&&row.Slot<head.Slot?Math.Min(0,headIndex-head.Slot):
                    tail!=null&&row.Slot>tail.Slot?Math.Max(0,tailIndex-tail.Slot):0;
                row.Retire(folding&&sameScroll&&row.Slot>=items.Count,travel);
                retiring[key]=row;
            }
            else Children.Remove(row.View);
        }
        for(int i=begin;i<end;i++)
        {
            var item=items[i];
            var caption=item.Chat==null?"":label(item.Chat);
            if(!active.TryGetValue(item.Key,out var entry)&&retiring.Remove(item.Key,out var returning))
                active[item.Key]=entry=returning;
            bool created=entry==null;
            if(created||entry!.Item!=item||entry.Caption!=caption)
            {
                var next=new Entry(item,caption,factory(item));
                if(entry!=null)
                {
                    if(dock)next.ContinueFrom(entry);
                    Children.Remove(entry.View);
                }
                active[item.Key]=entry=next;
            }
            if(dock)
            {
                double? origin=folding&&i>=previousCount?i*Pitch:
                    i<headIndex&&lead>0?i*Pitch-lead:
                    tail!=null&&i>tailIndex&&trail<0?i*Pitch-trail:null;
                entry.Place(i,slide,origin);
            }
            else
            {
                if(dialogMotion)
                {
                    if(created)Motion.Appear(entry.View);
                    else if(entry.Slot>=0)Motion.MoveRow(entry.View,entry.Slot,i);
                }
                entry.Slot=i;
            }
            if(entry.View is Views.TaskButton task)task.Place(i,requests,items.Count);
            int slot=i-begin;
            if(slot<Children.Count&&Children[slot]==entry.View)continue;
            if(entry.View.Parent==this)Children.Remove(entry.View);
            Children.Insert(slot,entry.View);
        }
        InvalidateArrange();
    }
    public bool Advance(double dt,MotionPreset effect)
    {
        if(!animating)return false;
        bool running=false;
        foreach(var row in active.Values)running|=row.Advance(dt,effect);
        foreach(var row in retiring.Values)running|=row.Advance(dt,effect);
        return running;
    }
    public void Reveal(DockSpring[]? wave,bool left,double height,int firstWave,MotionPreset effect)
    {
        double scroll=Scroll.VerticalOffset;
        int origin=(int)(scroll/Pitch);
        void Show(Entry row)
        {
            int i=Math.Clamp(firstWave+row.Slot-origin,0,6);
            row.Reveal(wave?[i].Position??1,scroll,animating?scroll+height:double.PositiveInfinity,left,effect);
        }
        foreach(var row in active.Values)Show(row);
        foreach(var row in retiring.Values)Show(row);
    }
    private void ClearRetiring()
    {
        foreach(var row in retiring.Values)Children.Remove(row.View);
        retiring.Clear();
    }
    public void Settle()
    {
        if(!animating)return;
        animating=false;hold=0;
        ClearRetiring();
        foreach(var row in active.Values)row.Finish();
        Height=items.Count*Pitch;
        Scroll.MaxHeight=limit;
        Scroll.Height=TargetHeight;
        Realize(false);
    }
    public void UpdateTime(long now)
    {
        foreach(var item in active.Values)
            if(item.View is Views.LiveRow row)row.UpdateTime(now);
    }
    public void UpdateDate(DateTime today)
    {
        foreach(var item in active.Values)
            if(item.View is Views.CompletedRow row)row.UpdateDate(today);
    }
    public void ContinueFrom(TaskRows previous)
    {
        if(!previous.animating)return;
        animating=true;hold=previous.hold;
        Height=previous.Height;
        Scroll.MaxHeight=previous.Scroll.MaxHeight;Scroll.Height=previous.Scroll.Height;
        foreach(var (key,row) in active)
            if(previous.active.TryGetValue(key,out var other))row.ContinueFrom(other);
        foreach(var (key,old) in previous.retiring)
        {
            var row=new Entry(old.Item,old.Caption,factory(old.Item));
            row.ContinueFrom(old);
            if(row.View is Views.TaskButton task)task.Place(row.Slot,requests,items.Count);
            retiring.Add(key,row);Children.Add(row.View);
        }
    }
    protected override Size MeasureOverride(Size availableSize)
    {
        foreach(UIElement row in InternalChildren)row.Measure(new(availableSize.Width,Pitch));
        return new(0,Height);
    }
    protected override Size ArrangeOverride(Size size)
    {
        foreach(var row in active.Values)row.View.Arrange(new Rect(0,row.Slot*Pitch,size.Width,Pitch));
        foreach(var row in retiring.Values)row.View.Arrange(new Rect(0,row.Slot*Pitch,size.Width,Pitch));
        return size;
    }
}
