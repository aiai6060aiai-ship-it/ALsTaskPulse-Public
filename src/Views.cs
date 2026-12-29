// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using static ALsTaskPulse.Skin;

namespace ALsTaskPulse;

internal sealed class Views(Tracker tracker,Skin skin,Action<Chat>? acknowledge=null)
{
    public Action<Chat> Open=delegate{};
    public Action<Notice> Inspect=delegate{};
    public Action<Notice> CloseToast=delegate{};
    public Action<Notice> Dismiss=delegate{};
    public Action Pin=delegate{},Toggle=delegate{},ShowHistory=delegate{},ShowSettings=delegate{},Reveal=delegate{};
    public Action<FrameworkElement> Grip=delegate{};
    public Action<Button,Chat> BindDrag=delegate{};
    private readonly Settings options=tracker.Options;
    public const int Width=300;
    internal const int HeaderHeight=58;
    public const int ToastHeight=62;
    internal readonly TaskDetails Details=new(skin,tracker.Options.KeepCodexUnread,acknowledge,drawer:true);
    public string Caption(Chat t)=>options.Label(t);

    public Border Drawer(bool expanded,double available)
    {
        var panel=CreateDrawer();
        panel.Update(expanded,available);return panel.Root;
    }
    public DrawerView CreateDrawer(bool shared=false)=>new(this,tracker,skin,shared);
    internal sealed class DrawerView
    {
        private readonly Views ui;
        private readonly Tracker tracker;
        private readonly Skin s;
        private readonly TaskRows upper,lower;
        private readonly StackPanel actions;
        private readonly DockPanel liveTitle,doneTitle;
        private readonly TextBlock pending,elapsedTitle,endTitle,failureTitle;
        private readonly Border failureCount;
        private readonly SectionLabel count,unread;
        private readonly FoldCaption foldCaption;
        private readonly FrameworkElement fold,divider;
        private bool? pinned;
        private bool unfolded;
        private DateTime displayDate;
        public readonly Border Root;
        public FrameworkElement Actions=>actions;
        internal FrameworkElement? Counter(bool done)=>done&&tracker.Failed.Count>0?failureCount:(done?unread:count).Counter;
        public FrameworkElement Header {get;}
        public DrawerBody Body {get;}
        public double DisplayHeight=>s.BodyTop+s.BottomInset+Body.DisplayHeight;
        public DrawerView(Views ui,Tracker tracker,Skin skin,bool shared)
        {
            this.ui=ui;this.tracker=tracker;s=skin;
            actions=Line(s.HeaderButton("\uE81C","历史聊天记录",()=>ui.ShowHistory()));
            actions.Children.Add(Gap(s.HeaderButton("\uE713","设置",()=>ui.ShowSettings()),left:6));
            var header=s.Banner("ALsTaskPulse",actions,shared:shared);
            header.Cursor=Cursors.SizeAll;ui.Grip(header);
            count=new(s,false);pending=s.Label("",12,s.RequestInk,true);
            elapsedTitle=s.Label("用时",11.5,s.Sub);
            liveTitle=Row(null,Line(count,pending),elapsedTitle);
            unread=new(s,true);
            failureTitle=s.Label("执行失败",s.Story?15:13,s.FailureInk,true);
            failureCount=s.Box(s.Label("",12,s.Red,true),s.Blush,9,new Thickness(6,0,6,0));
            failureCount.Height=18;
            endTitle=s.Label("完成时间",11.5,s.DoneSub);
            doneTitle=Row(null,Line(failureTitle,Gap(failureCount,5,0,12),unread),endTitle);
            double start=s.Gilded?62:s.Layout is SkinKind.Mango or SkinKind.Knight?56:9;
            foreach(var item in new[]{liveTitle,doneTitle}){item.Height=29;Gap(item,start,0,9);}
            if(s.Story)
            {
                liveTitle.RenderTransform=new TranslateTransform(0,s.Kind==SkinKind.RoyalSeal?1:3);
                doneTitle.RenderTransform=new TranslateTransform(0,s.Kind==SkinKind.RoyalSeal?1:2);
            }
            FrameworkElement Build(TaskRows.Item item)=>item.Request!=null?ui.Request(item.Request):
                item.Done?ui.Completed(item.Chat!):ui.Running(item.Chat!);
            upper=new(ui.Caption,Build,shared);lower=new(ui.Caption,Build,shared);
            foldCaption=new(s);
            var foldFace=s.FoldFace(foldCaption);
            fold=Gap(s.Action(foldFace,()=>ui.Toggle(),"展开或收起运行任务"),
                s.Layout is SkinKind.Mango or SkinKind.Knight?MangoRail:5,s.Kind==SkinKind.RoyalSeal?2:4,5);
            bool noLine=s.Story||s.Kind is SkinKind.Cloud or SkinKind.Robot or SkinKind.Orbit or SkinKind.Carbon or SkinKind.Sand or SkinKind.Vinyl;
            divider=Gap(new Border{Height=1,Background=noLine?Brushes.Transparent:s.Edge},start,6,9,6);
            Header=header;
            Body=new(liveTitle,upper,fold,foldCaption,divider,doneTitle,lower,tracker.Options,s);
            // Root.Height already includes the bottom inset. Counting it again
            // in the stack can round the content one pixel taller than its slot
            // and clip the moving rows at the final height during a fold.
            Root=s.Surface(Stack(header,Gap(Body,8,s.BodyTop-HeaderHeight,8)),shared:shared,drawer:true);
            Root.Width=Width;
        }
        public void Update(bool expanded,double available,bool animate=false)
        {
            var options=tracker.Options;
            if(pinned!=options.Pinned)
            {
                if(pinned!=null)actions.Children.RemoveAt(1);
                pinned=options.Pinned;
                var pin=s.HeaderButton("\uE718",options.Pinned?"已固定 · 切换到自动贴边":"自动贴边 · 固定展开",()=>ui.Pin(),options.Pinned);
                actions.Children.Insert(1,Gap(pin,left:6));
            }
            actions.Children[1].Visibility=tracker.ResultsOnly?Visibility.Collapsed:Visibility.Visible;
            var run=tracker.Running.Count;
            var requests=tracker.Requests.ToArray();
            bool hasTop=run+requests.Length!=0;
            int failures=tracker.Failed.Count;
            bool hasBottom=tracker.ResultCount!=0;
            bool canFold=run>options.Rows;
            if(hasTop)
            {
                count.Set(run);
                elapsedTitle.Visibility=run>0?Visibility.Visible:Visibility.Collapsed;
                pending.Text=requests.Length>0?$"待处理  {requests.Length}":"";
                pending.Margin=new Thickness(run>0?14:0,0,0,0);
            }
            if(hasBottom)
            {
                failureTitle.Visibility=failureCount.Visibility=failures>0?Visibility.Visible:Visibility.Collapsed;
                failureTitle.Text=tracker.Unread.Count>0?"失败":"执行失败";
                ((TextBlock)failureCount.Child).Text=failures.ToString();
                unread.Set(tracker.Unread.Count,compact:failures>0);
                endTitle.Text=failures>0?"结束时间":"完成时间";
            }
            if(canFold)foldCaption.Label.Text=$"展开其余 {run-options.Rows} 项";
            var current=requests.Select(n=>new TaskRows.Item(n.ChatId==null?null:tracker.Chats.GetValueOrDefault(n.ChatId),n))
                .Concat(tracker.Running.Take(expanded?run:options.Rows).Select(t=>new TaskRows.Item(t))).ToArray();
            var finished=tracker.Failures.Concat(tracker.Unread.Values.OrderByDescending(t=>t.End).ThenByDescending(t=>t.Start))
                .Select(t=>new TaskRows.Item(t,Done:true)).ToArray();
            double chrome=s.BodyTop+s.BottomInset+(canFold?34:0)+(hasTop?29:0)+(hasBottom?29:0)+(hasTop&&hasBottom?s.DividerHeight:0);
            double room=Math.Floor(available)-chrome;
            double top=room;
            if(hasTop&&hasBottom)
            {
                // Prefer whole rows when both groups need to scroll.
                const int h=TaskRows.Pitch;
                double share=Math.Max(h,Math.Floor(room*.60/h)*h);
                top=Math.Min(current.Length*h,Math.Max(share,room-finished.Length*h));
                top=Math.Clamp(top,Math.Min(h,Math.Max(1,room/2)),Math.Max(h,room-h));
            }
            animate&=Root.IsVisible&&Motion.Enabled;
            upper.Set(current,top,animate,canFold&&expanded!=unfolded);
            lower.Set(finished,hasTop?room-top:room,animate);
            Body.Set(hasTop,hasBottom,canFold,expanded,animate);
            unfolded=expanded;
            Root.Height=s.BodyTop+s.BottomInset+Body.Height;
            UpdateTime(Clock.Now);
        }
        public void UpdateTime(long now)
        {
            upper.UpdateTime(now);
            var date=DateTimeOffset.FromUnixTimeMilliseconds(now).LocalDateTime.Date;
            if(displayDate==date)return;
            displayDate=date;
            lower.UpdateDate(date);
        }
    }

    public Border Handle(bool shared=false,int pending=0)
    {
        var badge=skin.HandleFace(tracker.Running.Count+pending,tracker.ResultCount,shared,tracker.Failed.Count>0);
        badge.Cursor=Cursors.Hand;
        var parts=new List<string>();
        if(tracker.Running.Count>0)parts.Add($"{tracker.Running.Count} 进行中");
        if(pending>0)parts.Add($"{pending} 待处理");
        if(tracker.Failed.Count>0)parts.Add($"{tracker.Failed.Count} 失败");
        if(tracker.Unread.Count>0)parts.Add($"{tracker.Unread.Count} 项未读");
        parts.Add(tracker.ResultsOnly?"悬停查看":"悬停展开 · 拖动可换边");
        badge.ToolTip=string.Join(" · ",parts);
        badge.MouseEnter+=(_,_)=>Reveal();Grip(badge);
        return badge;
    }

    internal class TaskButton:Button
    {
        public TextBlock? Ordinal;
        public Border? Separator;
        public PulseGlyph? Indicator;
        public Border? Above,Below;
        internal TextBlock Time=null!;
        internal FrameworkElement Highlight=null!;
        internal void HighlightRow(bool active)
        {
            void Fade(FrameworkElement layer,double target)
            {
                var previous=layer.Opacity;
                layer.Opacity=target;
                layer.BeginAnimation(OpacityProperty,Motion.Enabled&&IsVisible&&previous!=target?
                    Motion.Tween(previous,target,active?108:138):null);
            }
            Fade(Highlight,active?1:0);
            if(Separator!=null)Fade(Separator,active?0:1);
        }
        public void Place(int index,int requests,int count)
        {
            if(Ordinal!=null)Ordinal.Text=(index-requests+1).ToString("00");
            if(Indicator!=null)Indicator.Index=index-requests;
            if(Above!=null)Above.Visibility=index>requests?Visibility.Visible:Visibility.Hidden;
            if(Below!=null)Below.Visibility=index<count-1?Visibility.Visible:Visibility.Hidden;
            if(Separator!=null)Separator.Visibility=index>0?Visibility.Visible:Visibility.Hidden;
        }
    }
    internal sealed class LiveRow(TextBlock counter,long start):TaskButton
    {
        public void UpdateTime(long now)
        {
            var elapsed=TimeSpan.FromMilliseconds(Math.Max(0,now-start));
            counter.Text=start<=0?"进行中":elapsed.TotalHours>=1?$"{(int)elapsed.TotalHours}:{elapsed:mm\\:ss}":elapsed.ToString(@"mm\:ss");
        }
    }
    internal sealed class CompletedRow(long at,SkinKind kind,bool failed):TaskButton
    {
        public void UpdateDate(DateTime today)
        {
            Time.Text=FinishedAt(at,today,failed);
            SetFinishFont(Time,kind);
        }
    }
    private static void SetFinishFont(TextBlock stamp,SkinKind kind)
    {
        if(kind.LayoutKind() is >=SkinKind.Cinema and <=SkinKind.RoyalSeal)stamp.FontSize=stamp.Text.Length>5?12:15.5;
        else if(kind is SkinKind.Silver or SkinKind.Sand or SkinKind.Vinyl)
            stamp.FontSize=stamp.Text.Length>5?12.5:kind==SkinKind.Silver?16.5:kind==SkinKind.Sand?15:16;
    }
    private static string FinishedAt(long at,DateTime today,bool failed)
    {
        if(at<=0)return failed?"失败":"已完成";
        var date=DateTimeOffset.FromUnixTimeMilliseconds(at).LocalDateTime;
        return date.ToString(date.Date==today?"HH:mm":"MM/dd HH:mm");
    }
    public Button Running(Chat t)=>TaskRow(t,false);
    public Button Completed(Chat t)=>TaskRow(t,true);
    // One shared column for replies, approvals, activity and results. The
    // optical center stays fixed when a narrow shield becomes a wide letter.
    private Border IconColumn(FrameworkElement symbol)
    {
        (double center,double inset)=skin.Layout switch
        {
            SkinKind.Knight when skin.Gilded=>(24.5,62),SkinKind.Knight=>(22.5,56.5),SkinKind.Mango=>(20,56),SkinKind.RoyalSeal=>(31,62),
            SkinKind.Silver=>(15,35),SkinKind.Jade=>(20,41),SkinKind.Ink=>(21.5,45),
            SkinKind.Vinyl=>(24,54),SkinKind.Carbon or SkinKind.Sand=>(24,50),
            _ when skin.Story=>(25,56),_=>(25,52)
        };
        symbol.HorizontalAlignment=HorizontalAlignment.Center;
        return new Border{Width=inset,Padding=new(0,0,inset-2*center,0),Child=symbol};
    }
    private Button TaskRow(Chat t,bool done)
    {
        bool record=skin.Kind==SkinKind.Vinyl,reverse=record&&done;
        bool failed=done&&t.Phase==Phase.Failed;
        var signal=failed?Signal.Error:Signal.Success;
        var ink=failed?skin.FailureInk:reverse?Ivory:done?skin.Green:skin.Blue;
        bool inkStyle=skin.Kind==SkinKind.Ink,jade=skin.Kind==SkinKind.Jade;
        TextBlock? ordinal=null;
        PulseGlyph? underline=null;
        FrameworkElement symbol;
        if(inkStyle&&!done)
        {
            ordinal=skin.Label("01",18,ink);ordinal.FontFamily=Serif;ordinal.Width=25;
            underline=new PulseGlyph(skin,GlyphRole.Underline,25,4){VerticalAlignment=VerticalAlignment.Bottom};
            symbol=new Grid{Height=31,Children={ordinal,underline}};
        }
        else symbol=done?skin.Symbol(signal,reverse:reverse):skin.Activity();
        var project=string.IsNullOrEmpty(t.Project)?"Codex":t.Project;
        var title=skin.Label(Caption(t),skin.Story?15:inkStyle?14.8:14,done?skin.DoneText:skin.Text,true);
        if(inkStyle)title.FontFamily=Serif;
        if(skin.Story)title.FontWeight=FontWeights.Bold;
        var subtitle=skin.Label(project,11.5,done?skin.DoneSub:skin.Sub);
        if(skin.Kind==SkinKind.RoyalSeal||skin.Gilded){subtitle.FontFamily=Font;subtitle.FontSize=12;title.FontSize=15.5;}
        FrameworkElement detail=failed?Row(Gap(skin.Label("失败",11.5,ink,true),right:6),subtitle):subtitle;
        var info=Stack(title,Gap(detail,top:2));
        info.VerticalAlignment=VerticalAlignment.Center;
        var clockInk=skin.Story?skin.TimerInk(done):skin.Layout switch
        {
            SkinKind.Robot or SkinKind.Silver or SkinKind.Mango=>skin.Text,
            SkinKind.Sand=>Digital,
            SkinKind.Vinyl=>ink,
            SkinKind.Orbit=>done?skin.Text:skin.Blue,
            _=>done&&!jade?skin.Sub:ink
        };
        string finished=done?FinishedAt(t.End,DateTime.Today,failed):"";
        double clockSize=skin.Story?16:skin.Layout switch
        {
            SkinKind.Silver=>finished.Length>5?12.5:16.5,
            SkinKind.Robot or SkinKind.Orbit or SkinKind.Carbon or SkinKind.Mango=>14,
            _=>inkStyle?13.5:12.5
        };
        var time=skin.Label(finished,clockSize,failed?ink:clockInk,!inkStyle&&skin.Kind!=SkinKind.Silver);
        if(skin.Illustrated)time.FontWeight=FontWeights.Bold;
        if(skin.Kind==SkinKind.RoyalSeal){time.FontFamily=Royal.Figures;time.FontSize=17;}
        if(skin.Gilded){time.FontFamily=Skin.VellumNumbers;time.FontSize=17;}
        if(skin.Kind==SkinKind.Sand)UseGridDigits(time,15);
        if(record)UseRecordDigits(time,16);
        if(inkStyle)time.FontFamily=Serif;
        time.HorizontalAlignment=HorizontalAlignment.Right;
        Typography.SetNumeralAlignment(time,FontNumeralAlignment.Tabular);
        FrameworkElement clock=time;
        if(jade)
        {
            time.FontFamily=Mono;time.HorizontalAlignment=HorizontalAlignment.Center;
            var tile=skin.Box(time,failed?skin.Blush:done?skin.Mint:skin.Tint,5,new Thickness(7,0,7,0));
            tile.MinWidth=62;tile.Height=24;clock=tile;
        }
        var line=Row(IconColumn(symbol),info,Gap(clock,left:8));
        TaskButton b;
        var grid=new Grid();
        var face=skin.Box(grid,null,10);face.Height=TaskRows.Pitch-2;
        if(done)
        {
            var n=new Notice(t.Key,signal,t.Id,t.End,[t.Id],t.Turn);
            SetFinishFont(time,skin.Kind);
            b=new CompletedRow(t.End,skin.Kind,failed){Tag=n};skin.Action(face,()=>Inspect(n),null,ink,b);
        }
        else
        {
            var live=new LiveRow(time,t.Start);live.UpdateTime(Clock.Now);
            b=live;skin.Action(face,()=>Open(t),null,ink,live);b.Tag=t.Id;
            BindDrag(b,t);
        }
        b.Ordinal=ordinal;b.Time=time;
        if(skin.Kind==SkinKind.Lion)grid.Children.Add(Gap(new Border{Width=1,Height=31,
            Background=skin.Edge,HorizontalAlignment=HorizontalAlignment.Left},48));
        if(symbol is Border {Child:PulseGlyph glyph})b.Indicator=glyph;
        else b.Indicator=underline;
        if(symbol is Border {Child:StatusGlyph result})b.MouseEnter+=(_,_)=>skin.Icons.Replay(result);
        if(skin.Layout is SkinKind.Silver or SkinKind.Express&&!done)
        {
            Border Link(bool above)=>new()
            {
                Width=skin.Journey!=null?10:skin.Layout==SkinKind.Express?6:1,
                Height=skin.Layout==SkinKind.Express?27:21,
                Background=skin.Journey!=null?skin.Journey.Link(above):skin.Layout==SkinKind.Express?skin.Blue:skin.Edge,
                HorizontalAlignment=HorizontalAlignment.Left,
                VerticalAlignment=above?VerticalAlignment.Top:VerticalAlignment.Bottom,
                Margin=new Thickness(skin.Journey!=null?20:skin.Layout==SkinKind.Express?22:14.5,above?-1:0,0,above?0:-1),IsHitTestVisible=false
            };
            grid.Children.Add(b.Above=Link(true));grid.Children.Add(b.Below=Link(false));
        }
        if(skin.Kind!=SkinKind.Silver)
        {
            double indent=skin.Gilded?62:skin.Layout switch{SkinKind.Ink=>0,SkinKind.Jade=>31,SkinKind.Orbit=>9,
                SkinKind.Mango or SkinKind.Knight=>56,SkinKind.Vinyl=>54,_=>skin.NewSkin?51:43};
            b.Separator=Gap(new Border{Height=1,Background=skin.RowRule(done),VerticalAlignment=VerticalAlignment.Top,
                Visibility=Visibility.Hidden},indent,0,skin.NewSkin?9:0);
            grid.Children.Add(b.Separator);
        }
        b.Highlight=skin.RowHighlight(ink);
        grid.Children.Add(b.Highlight);
        grid.Children.Add(Gap(line,right:9));
        b.MouseEnter+=(_,_)=>b.HighlightRow(true);
        b.MouseLeave+=(_,_)=>b.HighlightRow(false);
        b.IsVisibleChanged+=(_,_)=>{if(!b.IsVisible)b.HighlightRow(false);};
        Details.Attach(b,t,done?signal:null);
        System.Windows.Automation.AutomationProperties.SetName(b,$"{Caption(t)}，{project}，{(failed?"执行失败":done?"已完成，未读":"进行中")}");
        return b;
    }
    public Border Request(Notice n)
    {
        Chat? t=n.ChatId==null?null:tracker.Chats.GetValueOrDefault(n.ChatId);
        var name=t==null?(n.Candidates.Length>0?$"选择聊天 · {n.Candidates.Length} 项":"Codex 需要操作"):Caption(t);
        var title=skin.Label(name,skin.Story?15:14,skin.Text,true);
        if(skin.Kind==SkinKind.Ink)title.FontFamily=Serif;
        if(skin.Story)title.FontWeight=FontWeights.Bold;
        var sub=skin.Label(skin.Style(n.Type).desc,11.5,skin.RequestInk);
        var symbol=skin.Symbol(n.Type,stagger:(uint)n.Key.GetHashCode()%1000/1000d);
        FrameworkElement details=n.Type==Signal.Approval?
            Line(sub,Gap(skin.Label(DateTimeOffset.FromUnixTimeMilliseconds(n.At).LocalDateTime.ToString("HH:mm:ss"),11,skin.Sub),left:6)):sub;
        var content=Row(IconColumn(symbol),Stack(title,Gap(details,top:2)));
        var link=skin.Action(skin.Box(content,null,9,new Thickness(0,4,0,4)),()=>Inspect(n),t==null?"查看候选任务":null,skin.RequestInk);
        if(t!=null)Details.Attach(link,t,n.Type);
        var done=skin.Pill("已处理",()=>Dismiss(n),skin.Paper,skin.RequestInk,"仅收起本次提醒，不会替你授权或回复");
        done.VerticalAlignment=VerticalAlignment.Center;
        var view=skin.Box(Row(null,link,Gap(done,5)),skin.RequestFill,11,new Thickness(0,0,9,0));
        view.Height=50;return view;
    }
    public Border Toast(Notice n,Func<bool>? announce=null)
    {
        var t=tracker.Chats[n.ChatId!];
        var style=skin.Style(n.Type);
        var sub=Row(Gap(skin.Label(style.desc,11.5,style.ink,true),right:9),skin.Label(t.Project,11.5,skin.Sub));
        var symbol=skin.Symbol(n.Type,toast:true);
        if(symbol.Child is StatusGlyph icon&&announce!=null)icon.Announce=announce;
        var title=skin.Label(Caption(t),14,skin.Text,true);
        var arrow=skin.Icon("\uE76C",skin.Sub,13);
        var row=Row(Gap(symbol,right:11),Stack(title,Gap(sub,top:2)),Gap(arrow,left:10));
        var b=skin.Action(skin.Box(row,null,14,new Thickness(10,0,12,0)),()=>Inspect(n),null,style.ink);
        var card=skin.Surface(b,4,16);card.Width=Width;card.Height=ToastHeight;
        card.BorderBrush=skin.FrameBrush;card.BorderThickness=new(1);
        Details.Attach(b,t,n.Type,card,n.Type==Signal.Error?()=>CloseToast(n):null);
        return card;
    }
}
