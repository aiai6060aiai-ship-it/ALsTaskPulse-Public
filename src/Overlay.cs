// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using Forms=System.Windows.Forms;
using Point=System.Windows.Point;
using Drawing=System.Drawing;

namespace ALsTaskPulse;

internal static class Desktop
{
    [DllImport("user32.dll")] internal static extern int GetWindowLongW(nint hwnd,int index);
    [DllImport("user32.dll")] internal static extern int SetWindowLongW(nint hwnd,int index,int value);
    [DllImport("user32.dll")] internal static extern bool SetWindowPos(nint hwnd,nint order,int x,int y,int w,int h,uint flags);
    [DllImport("user32.dll")] private static extern nint MonitorFromPoint(Drawing.Point pt,uint flags);
    [DllImport("Shcore.dll")] private static extern int GetDpiForMonitor(nint monitor,int type,out uint x,out uint y);
    internal static double Scale(Forms.Screen monitor)
    {
        var p=new Drawing.Point(monitor.Bounds.Left+2,monitor.Bounds.Top+2);
        return GetDpiForMonitor(MonitorFromPoint(p,2),0,out uint dpi,out _)==0?dpi/96d:1;
    }
    public static Forms.Screen ScreenFor(Settings s)=>Forms.Screen.AllScreens.FirstOrDefault(m=>m.DeviceName==s.Screen)??Forms.Screen.PrimaryScreen!;
    public static (int x,int y) Place(Drawing.Rectangle work,bool left,double anchor,double scale,double w,double h,int gap)
    {
        var x=left?work.Left+gap*scale:work.Right-(w+gap)*scale;
        var y=Math.Clamp(work.Top+anchor*work.Height-h*scale/2,work.Top+4*scale,Math.Max(work.Top+4*scale,work.Bottom-(h+4)*scale));
        return ((int)Math.Round(x),(int)Math.Round(y));
    }
}

internal sealed class Overlay:IDisposable
{
    private readonly Tracker tracker;
    private readonly Settings settings;
    private readonly Flyout drawer=new();
    private readonly DockSurface surface;
    private readonly AttentionEvents attention;
    private readonly List<ToastWindow> toasts=[];
    private const int Pitch=Views.ToastHeight+10;
    private sealed class ToastWindow:IDisposable
    {
        private readonly Flyout window=new();
        public readonly ToastSurface Surface=new();
        public Tracker.Card? Card;
        public string? Key=>Card?.Event.Key;
        public (Views view,Chat chat,string title)? Content;
        private (Drawing.Rectangle work,int y,double scale,bool left,int inset) anchor;
        public ToastWindow(Action retire)
        {
            Surface.Reposition=Place;
            Surface.Settled=()=>{if(Card==null)retire();else Card.Arrive(Clock.Now);};
        }
        public void Present(Settings options,int offset)
        {
            Surface.Present(Card!=null,options,offset:offset);
            // With Windows animations disabled there is no rendering callback.
            if(!Surface.Moving)Card?.Arrive(Clock.Now);
        }
        public void Anchor(Drawing.Rectangle work,int y,double scale,bool left,int inset)
        {
            anchor=(work,y,scale,left,inset);
            Place();
        }
        public void Place()
        {
            // Acknowledging a result can shrink the drawer while the old
            // face is still on screen. Keep its path horizontal until clear.
            var (work,y,scale,left,inset)=anchor;
            if(scale==0||Card==null||Surface.Replacing)return;
            if(Surface.SetInset(inset)||!window.IsVisible)window.Fill(Surface);
            int x=left?work.Left:work.Right-(int)Math.Ceiling(window.BodyWidth*scale);
            window.At(x,y+(int)Math.Round(Surface.Offset*scale),scale,left,"toast",false);
        }
        public void Dispose(){Surface.Dispose();window.Close();}
    }
    private Views ui;
    private Skin theme;
    private Views.DrawerView? list;
    private bool unfolded,expanded,dragging,disposed;
    // A manual close overrides pinning and the requests already on screen
    // until the next hover. A new request must still open the drawer.
    private HashSet<string>? foldedRequests;
    private bool waitForExit;
    private const int LeaveGrace=110;
    private readonly DispatcherTimer leave=new(DispatcherPriority.Input);
    private long collapseAt,lastSecond;
    private Drawing.Rectangle handleArea;
    private int revision=-1;
    private (int version,bool expanded,bool pinned,double room)? listState;
    private (int running,int unread,int pending,int failed)? badgeState;
    private string geometry="";
    private bool? lastPinned;
    private DispatcherOperation? warmup;
    public Action<Chat>? Open,SyncRead;
    public Action<Notice>? OpenNotice;
    public Action? ShowHistory,ShowSettings,Save;
    public bool PanelVisible=>drawer.IsVisible;
    public string PanelMode=>drawer.Kind;
    public int ToastCount=>toasts.Count(t=>t.Key!=null);
    public Overlay(Tracker model,Skin palette)
    {
        tracker=model;settings=model.Options;Motion.Configure(settings);theme=palette;ui=Build(palette);
        surface=new(drawer,palette);
        attention=new(model);
        leave.Tick+=(_,_)=>{leave.Stop();CheckLeave(Clock.Now);};
        WatchPointer(drawer);
        surface.MouseEnter+=(_,_)=>{if(drawer.Kind=="handle"&&surface.Reshaping)Reveal();};
        surface.MouseLeave+=(_,_)=>{if(!handleArea.Contains(Forms.Cursor.Position))waitForExit=false;};
        // Result rows handle their own right-click first. Only the remaining
        // clicks on the drawer (including its painted margins) reach here.
        surface.MouseRightButtonUp+=(_,e)=>
        {
            if(dragging||drawer.Kind!="drawer")return;
            e.Handled=true;
            unfolded=false;
            foldedRequests=tracker.Log.Pending.Keys.ToHashSet();
            waitForExit=true;
            Refresh(true);
        };
    }
    private Views Build(Skin skin)=>new(tracker,skin,Acknowledge)
    {
        Open=t=>Open?.Invoke(t),Inspect=n=>OpenNotice?.Invoke(n),
        CloseToast=n=>{tracker.Opened(n);Refresh();},
        Dismiss=n=>{tracker.Dismiss(n,Clock.Now);Refresh();Save?.Invoke();},
        Pin=SwitchPin,Reveal=Reveal,ShowHistory=()=>ShowHistory?.Invoke(),ShowSettings=()=>ShowSettings?.Invoke(),
        Toggle=()=>{expanded=!expanded;Refresh(true);},Grip=Grip,BindDrag=BindDrag
    };
    public void Acknowledge(Chat item)
    {
        if(!tracker.Acknowledge(item))return;
        Refresh();
        Save?.Invoke();
        if(item.Phase==Phase.Completed&&!settings.KeepCodexUnread)SyncRead?.Invoke(item);
    }
    public void Theme(Skin skin)
    {
        Motion.Configure(settings);
        bool restyle=theme.Kind!=skin.Kind||theme.Rate!=skin.Rate||theme.IconSize!=skin.IconSize;
        if(restyle)
        {
            surface.Restyle(skin);
            theme=skin;badgeState=null;
        }
        if(restyle||ui.Details.KeepCodexUnread!=settings.KeepCodexUnread)
        {
            // Recreate cached rows and toast help text when the shortcut changes.
            ui=Build(theme);list=null;
        }
        listState=null;Refresh(true);
    }
    public void SwitchPin()
    {
        leave.Stop();
        settings.Pinned=!settings.Pinned;unfolded=!settings.Pinned;collapseAt=Clock.Now+360;
        Refresh(true);Save?.Invoke();
    }
    public void Reveal()
    {
        if(disposed||unfolded||dragging||waitForExit||
            (settings.Pinned&&!tracker.ResultsOnly&&foldedRequests==null))return;
        foldedRequests=null;unfolded=true;collapseAt=Clock.Now+LeaveGrace;
        // Finish processing the enter event before changing the hit region.
        drawer.Dispatcher.BeginInvoke(DispatcherPriority.Input,new Action(()=>Refresh(true)));
    }
    // Measure from the actual leave event, independent of the slower tracker
    // poll. The original badge area and adjacent toasts still hold the drawer.
    private void WatchPointer(FrameworkElement target)
    {
        target.MouseEnter+=(_,_)=>leave.Stop();
        target.MouseLeave+=(_,_)=>
        {
            if(disposed||!unfolded||dragging)return;
            long now=Clock.Now;
            collapseAt=now+LeaveGrace;
            CheckLeave(now);
        };
    }
    private void CheckLeave(long now)
    {
        if(disposed||!unfolded||dragging)return;
        if(Hovering(Forms.Cursor.Position))
        {
            leave.Stop();collapseAt=now+LeaveGrace;
        }
        else if(now>=collapseAt)
        {
            leave.Stop();unfolded=false;Refresh(true);
        }
        else if(!leave.IsEnabled)
        {
            leave.Interval=TimeSpan.FromMilliseconds(Math.Min(360,collapseAt-now));
            leave.Start();
        }
    }
    // WPF may still report the old hover for one dispatch after a move.
    // Validate it against the outline on the current monitor.
    internal bool Hovering(Drawing.Point point)=>handleArea.Contains(point)||
        drawer.IsMouseOver&&surface.ContainsScreenPoint(point)||toasts.Any(t=>t.Surface.IsMouseOver);
    public void Poll(long now)
    {
        if(waitForExit)
        {
            var p=Forms.Cursor.Position;
            if(!handleArea.Contains(p)&&!surface.ContainsScreenPoint(p))waitForExit=false;
        }
        if(unfolded)CheckLeave(now);
        else if(!dragging&&drawer.Kind=="handle"&&surface.Reshaping&&handleArea.Contains(Forms.Cursor.Position))Reveal();
        Refresh();
        if(drawer.Kind=="drawer"&&now/1000!=lastSecond)
        {
            lastSecond=now/1000;list?.UpdateTime(now);
        }
    }
    private void PrepareList(double room)
    {
        var state=(tracker.ContentRevision,expanded,settings.Pinned,room);
        if(listState==state)return;
        list??=ui.CreateDrawer(true);
        list.Update(expanded,room,!dragging&&(drawer.Kind=="drawer"||surface.Reshaping));
        surface.SetList(list,theme);
        listState=state;
    }
    public void Refresh(bool force=false)
    {
        if(disposed||dragging&&!force||!force&&revision==tracker.Revision&&!attention.NeedsBaseline)return;
        revision=tracker.Revision;
        var alert=attention.Observe();
        var display=Desktop.ScreenFor(settings);
        surface.ScreenHz=DisplayRefresh.Read(display);
        theme.Icons.Configure(tracker.Running.Count>0,settings,surface.ScreenHz);
        if(lastPinned!=settings.Pinned&&settings.Pinned)unfolded=false;
        if(lastPinned!=settings.Pinned||foldedRequests!=null&&tracker.Log.Pending.Keys.Any(k=>!foldedRequests.Contains(k)))
        {
            foldedRequests=null;waitForExit=false;
        }
        if(!unfolded)leave.Stop();
        lastPinned=settings.Pinned;
        var work=display.WorkingArea;
        double scale=Desktop.Scale(display),room=work.Height/scale-16;
        bool pending=tracker.Log.Pending.Count!=0;
        bool show=tracker.Running.Count>0||pending||tracker.ResultCount>0;
        bool handle=show&&!unfolded&&(foldedRequests!=null||(!settings.Pinned||tracker.ResultsOnly)&&!pending);
        if(tracker.Running.Count<=settings.Rows)expanded=false;
        if(!show)
        {
            leave.Stop();
            unfolded=expanded=waitForExit=false;foldedRequests=null;handleArea=Drawing.Rectangle.Empty;
            surface.Stop(withdrawing:true);drawer.Withdraw(settings.Left);
        }
        double height=0;int startY=0;
        if(show)
        {
            if(handle)
            {
                var counts=(running:tracker.Running.Count,unread:tracker.Unread.Count,pending:tracker.Log.Pending.Count,failed:tracker.Failed.Count);
                if(badgeState!=counts)
                {
                    surface.SetBadge(ui.Handle(true,counts.pending),counts.running+counts.pending>0);
                    badgeState=counts;
                }
                // Reconcile new/retired rows while the badge is idle, including
                // changes after the first hover. Never rebuild a closing list.
                if(listState!=(tracker.ContentRevision,expanded,settings.Pinned,room))
                {
                    warmup?.Abort();
                    warmup=drawer.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>
                    {
                        if(!disposed&&drawer.Kind=="handle"&&!surface.Reshaping)PrepareList(room);
                    }));
                }
            }
            else
            {
                PrepareList(room);
                if(drawer.Kind!="drawer")list!.UpdateTime(Clock.Now);
            }
            (startY,height)=surface.Present(work,scale,settings,!handle,!dragging);
            if(handle||badgeState!=null)
            {
                var (x,y)=Desktop.Place(work,settings.Left,settings.Position,scale,surface.BadgeWidth,surface.BadgeHeight,1);
                handleArea=new(x,y,(int)Math.Ceiling(surface.BadgeWidth*scale),(int)Math.Ceiling(surface.BadgeHeight*scale));
            }
        }
        if(!show||!attention.Outstanding)surface.ClearNotification();
        else if(alert is {} reason)surface.Notify(reason);
        LayoutToasts(work,scale,startY,height);
    }
    public void CheckDisplay()
    {
        var d=Desktop.ScreenFor(settings);
        var g=d.DeviceName+d.WorkingArea+Desktop.Scale(d)+"@"+DisplayRefresh.Read(d);
        if(geometry!=g){geometry=g;Refresh(true);}
    }
    private void CompactToasts()
    {
        // Wait for the outgoing card to clear its space. The other buttons
        // stay mounted and spring into their new slots without replaying.
        foreach(var item in toasts.Where(t=>t.Key==null&&!t.Surface.Moving).ToArray())
        {
            toasts.Remove(item);
            item.Dispose();
        }
        for(int i=0;i<toasts.Count;i++)
        {
            var item=toasts[i];
            item.Present(settings,i*Pitch);
            item.Place();
        }
    }
    private void LayoutToasts(Drawing.Rectangle work,double scale,int top,double height)
    {
        surface.OutlineFrame=null;
        if(toasts.Count==0&&tracker.Visible.Count==0)return;
        foreach(var toast in toasts)
            if(toast.Card!=null&&!tracker.Visible.Contains(toast.Card))toast.Card=null;
        foreach(var card in tracker.Visible)
        {
            var e=card.Event;
            var toast=toasts.FirstOrDefault(p=>p.Key==e.Key)??toasts.FirstOrDefault(p=>p.Key==null);
            if(toast==null)
            {
                toast=new(CompactToasts);
                WatchPointer(toast.Surface);
                // Show() can pump several composition frames synchronously.
                // Park every new card beyond the display before showing the
                // native windows, then start the batch on the same frame.
                toast.Surface.Present(false,settings,false,toasts.Count*Pitch);
                toasts.Add(toast);
            }
            var chat=tracker.Chats[e.ChatId!];
            var state=(ui,chat,ui.Caption(chat));
            if(toast.Key!=e.Key||toast.Content!=state)
            {
                // Keep the card's movement and text in either state. Accents
                // stop on collapse and don't play later for an old card.
                bool announce=toast.Card!=card&&height>0&&surface.Open;
                toast.Surface.SetView(ui.Toast(e,()=>announce&&surface.HeaderVisible),toast.Key==null&&toast.Content!=null);
                toast.Content=state;
                if(toast.Card!=card)
                {
                    // A reused window first slides the outgoing result offscreen.
                    // Neither that journey nor the new entry consumes reading time.
                    toast.Card=card;card.BeginEntry();
                }
            }
        }
        if(ToastCount!=0)PositionToasts(work,scale,top,height);
        for(int i=0;i<toasts.Count;i++)
            toasts[i].Present(settings,i*Pitch);
        if(toasts.Any(t=>t.Key==null&&!t.Surface.Moving))CompactToasts();
    }
    private void PositionToasts(Drawing.Rectangle work,double scale,int top,double height)
    {
        const int stackH=3*Pitch-10;
        int inset=ToastSurface.Inset;
        var (_,y)=Desktop.Place(work,settings.Left,settings.Position,scale,Views.Width,stackH,inset);
        bool follow=surface.Reshaping;
        int align=0;
        if(height>0)
        {
            // Pick a side once, using the whole travel. Follow only the
            // visible edge, without rebuilding cards on animation frames.
            double start=follow?surface.ReservedTop:top;
            double size=follow?surface.ReservedHeight:height;
            if(start+(size+stackH+18)*scale<=work.Bottom)align=1;
            else if(start-(stackH+18)*scale>=work.Top)align=-1;
            else inset+=Views.Width+12;
        }
        void Place()
        {
            double edge=follow?surface.FrameTop:top;
            if(align>0)y=(int)Math.Round(edge+((follow?surface.Outline.Height:height)+10)*scale);
            if(align<0)y=(int)Math.Round(edge-(stackH+10)*scale);
            foreach(var toast in toasts)toast.Anchor(work,y,scale,settings.Left,inset);
            if(!surface.Reshaping)surface.OutlineFrame=null;
        }
        if(follow&&align!=0)surface.OutlineFrame=Place;
        Place();
    }

    private void Grip(FrameworkElement header)
    {
        Drawing.Point? point=null;
        double offset=0;
        header.MouseLeftButtonDown+=(_,e)=>
        {
            if(e.Handled)return;
            point=Forms.Cursor.Position;
            offset=e.GetPosition(header).Y;
            header.CaptureMouse();e.Handled=true;
        };
        header.MouseMove+=(_,e)=>
        {
            if(point==null||e.LeftButton!=MouseButtonState.Pressed)return;
            var p=Forms.Cursor.Position;
            if(!dragging&&Math.Abs(p.X-point.Value.X)+Math.Abs(p.Y-point.Value.Y)<5)return;
            dragging=true;
            bool open=drawer.Kind=="drawer";
            var d=Forms.Screen.FromPoint(p);var r=d.WorkingArea;double scale=Desktop.Scale(d);
            settings.Screen=d.DeviceName;settings.Left=p.X<r.Left+r.Width/2;
            double height=open?surface.PanelHeight:surface.BadgeHeight;
            settings.Position=Math.Clamp((p.Y-r.Top+(height/2-offset)*scale)/r.Height,0,1);
            surface.Present(r,scale,settings,open,false);
        };
        header.MouseLeftButtonUp+=(_,_)=>header.ReleaseMouseCapture();
        header.LostMouseCapture+=(_,_)=>{
            if(point==null)return;point=null;
            if(dragging){dragging=false;handleArea=Drawing.Rectangle.Empty;Refresh(true);Save?.Invoke();}
        };
    }

    private Border? dropMark;
    private void ClearDrop()
    {
        if(dropMark==null)return;
        dropMark.BorderBrush=null;dropMark.BorderThickness=new(0);dropMark=null;
    }
    private void BindDrag(Button b,Chat t)
    {
        Point? start=null;
        b.PreviewMouseLeftButtonDown+=(_,e)=>start=e.GetPosition(drawer);
        b.PreviewMouseLeftButtonUp+=(_,_)=>start=null;
        b.PreviewMouseMove+=(_,e)=>
        {
            if(start==null||dragging||e.LeftButton!=MouseButtonState.Pressed||(e.GetPosition(drawer)-start.Value).Length<6)return;
            start=null;dragging=true;
            try
            {
                Mouse.Capture(null);
                DragDrop.DoDragDrop(b,new DataObject("ALsTaskPulse.chat",t.Id),DragDropEffects.Move);
            }
            finally {ClearDrop();dragging=false;Refresh(true);}
        };
        b.AllowDrop=true;
        long lastScroll=0;
        b.DragOver+=(_,e)=>
        {
            if(!dragging||e.Data.GetData("ALsTaskPulse.chat") is not string id)return;
            e.Effects=DragDropEffects.Move;e.Handled=true;
            if(id!=t.Id&&b.Content is Border face&&dropMark!=face)
            {
                ClearDrop();dropMark=face;
                face.BorderBrush=theme.Blue;
                face.BorderThickness=tracker.Log.Order.IndexOf(id)<tracker.Log.Order.IndexOf(t.Id)?new(0,0,0,2):new(0,2,0,0);
            }
            var scroller=Ancestor<ScrollViewer>(b);
            if(scroller!=null&&Clock.Now-lastScroll>55)
            {
                var y=e.GetPosition(scroller).Y;
                if(y<16){scroller.LineUp();lastScroll=Clock.Now;}
                if(y>scroller.ActualHeight-16){scroller.LineDown();lastScroll=Clock.Now;}
            }
        };
        b.DragLeave+=(_,_)=>ClearDrop();
        b.Drop+=(_,e)=>
        {
            if(!dragging||e.Data.GetData("ALsTaskPulse.chat") is not string id)return;
            tracker.Move(id,t.Id);Save?.Invoke();e.Handled=true;
        };
    }
    private static T? Ancestor<T>(DependencyObject d) where T:DependencyObject
    {
        while(VisualTreeHelper.GetParent(d) is {} p){if(p is T value)return value;d=p;}
        return null;
    }
    public void Dispose()
    {
        disposed=true;leave.Stop();warmup?.Abort();
        surface.Dispose();drawer.Close();
        foreach(var toast in toasts)toast.Dispose();
        toasts.Clear();
    }
}
