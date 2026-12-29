// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

internal static partial class Program
{
    private static Chat[] StudioTasks()
    {
        var m=DateTimeOffset.Now;
        // Fixed examples for the UI previews. Both the titles and times are synthetic.
        long at=new DateTimeOffset(m.Date.AddHours(16).AddMinutes(40),m.Offset).ToUnixTimeMilliseconds();
        return [
            TaskAt(0) with{Name="整理版本说明",Project="开发者手册",Start=Clock.Now-763000},
            TaskAt(1) with{Name="生成周报预览图",Project="每周简报",Start=Clock.Now-228000},
            TaskAt(2) with{Name="确认发布计划",Project="团队日历",Question="q:sample",QuestionTime=now},
            TaskAt(3,Phase.Completed,false) with{Name="更新导航图标",Project="DemoBoard",End=at},
            TaskAt(4,Phase.Completed,false) with{Name="校对目录页",Project="开发者手册",End=at-15*60000}
        ];
    }
    private static void Showcase()
    {
        var t=Model();t.Options.Pinned=false;
        var chats=StudioTasks();
        t.Apply(Snap(chats));
        var day=new Views(t,new(SkinKind.Cloud));var night=new Views(t,new(SkinKind.Carbon));
        var left=day.Drawer(false,800);var right=night.Drawer(false,800);
        var card=new Notice(chats[3].Key,Signal.Success,chats[3].Id,now,[chats[3].Id],chats[3].Turn);
        SaveImage(Skin.Line(Skin.Gap(left,16,16,12,16),Skin.Gap(right,12,16,16,16)),"overview.png");
        t.Apply(Snap(chats.Where(c=>c.Question==null)));
        var mixed=day.Handle();
        t.Apply(Snap(chats.Where(c=>c.Phase==Phase.Completed)));
        var mixedBadge=Skin.Line(Skin.Gap(mixed,18,18,12,18),Skin.Gap(day.Handle(),12,18,18,18));
        SaveImage(Skin.Line(mixedBadge,Skin.Gap(day.Toast(card),12,18,18,18)),"badges.png");
    }
    private static void Interactions()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var t=Model();t.Options.Left=true;t.Options.Pinned=true;
        t.Options.Position=AwayFromPointer(t.Options);
        using var o=new Overlay(t,Skin.From(t.Options));
        void Pump(int ms=270)
        {
            var frame=new DispatcherFrame();
            var timer=new DispatcherTimer(DispatcherPriority.Normal){Interval=TimeSpan.FromMilliseconds(ms)};
            timer.Tick+=(_,_)=>{timer.Stop();frame.Continue=false;};timer.Start();Dispatcher.PushFrame(frame);
        }
        Flyout Panel()=>app.Windows.OfType<Flyout>().Single(w=>w.Kind=="drawer");
        void SettleSize()
        {
            var surface=Nodes<DockSurface>(Panel()).Single();
            for(int i=0;i<60&&surface.Moving;i++)Pump(24);
            if(surface.Moving)throw new TimeoutException("Drawer height did not settle");
            Pump(30);
        }
        Window Dialog()=>app.Windows.Cast<Window>().Single(w=>w.IsVisible&&w.Title.Contains(" · ALsTaskPulse"));
        Button Find(DependencyObject host,string caption)=>Nodes<Button>(host).First(b=>Nodes<TextBlock>(b).Any(l=>l.Text.Contains(caption)));
        Button RunRow()=>Nodes<Button>(Panel()).First(b=>b.Tag is string);
        static void Click(Button b)=>b.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        static void Wheel(ScrollViewer scroll,int delta)=>scroll.RaiseEvent(new MouseWheelEventArgs(Mouse.PrimaryDevice,Environment.TickCount,delta){RoutedEvent=Mouse.MouseWheelEvent});
        var many=Enumerable.Range(0,160).Select(i=>TaskAt(i,i<7?Phase.Running:Phase.Completed,false)).ToArray();
        t.Apply(Snap(many));o.Refresh();Pump();
        var panel=Panel();
        var active=RunRow();
        var results=Nodes<ScrollViewer>(panel).Last();
        Check(results.ScrollableHeight>0&&Nodes<Button>(results).Count()<40,"160 tasks only realize the viewport with overscan");
        int handled=0;o.Open=c=>handled++;Click(active);
        Check(handled==1,"open callback through the retained drawer");
        Wheel(results,-120);Wheel(results,-120);Wheel(results,-120);Pump();
        Console.WriteLine($"3 wheel events -> {results.VerticalOffset} DIP");
        Check(results.VerticalOffset>0,"successive wheel deltas scroll the unread list");
        results.ScrollToVerticalOffset(13*TaskRows.Pitch);Pump(85);
        double offset=results.VerticalOffset;
        var rowAtOffset=Nodes<Button>(results).First(b=>b.Tag is Notice);
        many[1]=many[1] with{Name="新名称"};
        t.Apply(Snap(many));o.Refresh();Pump(80);
        Check(RunRow()==active&&Nodes<Button>(results).Contains(rowAtOffset)&&Math.Abs(results.VerticalOffset-offset)<1,
            "a title change from Codex keeps untouched rows and scroll position");
        var plus=TaskAt(400,Phase.Completed,false) with{End=now+90000};
        t.Apply(Snap([..many,plus]));o.Refresh();Pump();
        Check(o.ToastCount==1&&Math.Abs(results.VerticalOffset-offset-TaskRows.Pitch)<1&&Nodes<Button>(results).Contains(rowAtOffset),
            "new unread above viewport preserves the visible task");
        var contents=t.ContentRevision;
        for(int i=0;i<100&&app.Windows.OfType<Flyout>().SelectMany(Nodes<ToastSurface>).Any(s=>s.Moving);i++)Pump(20);
        t.Tick(now+200000);o.Refresh();Pump();
        Check(o.ToastCount==0&&t.ContentRevision==contents&&Nodes<Button>(results).Contains(rowAtOffset),"toast expiration leaves drawer content intact");
        results.ScrollToBottom();Pump(130);
        Check(Nodes<Button>(results).Any(b=>b.Tag is Notice {ChatId:var id}&&id==Id(7)),"last unread row available after virtual scroll");
        Click(Find(Panel(),"展开其余"));Pump(120);
        Check(Nodes<Button>(panel).Count(b=>b.Tag is string)==7&&RunRow()==active,"expand reuses existing running rows");
        t.Apply(Snap(many.Take(2)));o.Refresh();SettleSize();
        var outline=Nodes<DockSurface>(panel).Single();
        double shortHeight=outline.Outline.Height;
        t.Apply(Snap(many.Take(4)));o.Refresh();SettleSize();
        Console.WriteLine($"Resized drawer: {shortHeight} -> {outline.Outline.Height}");
        Check(Math.Abs(outline.Outline.Height-shortHeight-TaskRows.Pitch*2)<2,"visible drawer resizes by the exact new row count");
        var bottom=Nodes<Button>(panel).Last(b=>b.Tag is string);
        Check(bottom.TransformToAncestor(panel).Transform(new Point(0,bottom.ActualHeight)).Y<=outline.Outline.Bottom,
            "last new row fits inside the native window");
        o.SwitchPin();o.Poll(Clock.Now+1000);Pump();
        Check(o.PanelMode=="handle","auto-hide after switching pin mode");
        for(int i=0;i<6;i++)
        {
            o.Reveal();Pump(35);o.Poll(Clock.Now+1000);Pump(28);
        }
        o.Reveal();Pump();
        Check(o.PanelMode=="drawer"&&panel==Panel()&&Nodes<Button>(panel).Contains(active)&&app.Windows.OfType<Flyout>().Count(w=>w.IsVisible)==1,
            "rapid enter and leave reversals settle on one cached drawer");
        var old=t.Options.Palette;
        var dialog=new Dialogs(t,new()){Apply=()=>o.Theme(Skin.From(t.Options)),Status=()=>"已连接本机 Codex",Acknowledge=o.Acknowledge};
        dialog.Settings();Pump();
        var settings=Dialog();
        SaveImageClone(settings,"preferences.png");
        RadioButton Seg(Window w,string title)=>Nodes<RadioButton>(w).Single(b=>Equals(b.Content,title));
        const string local="仅收起，保留 Codex 未读";
        Check(Seg(settings,"收起并同步 Codex 已读").IsChecked==true&&!t.Options.KeepCodexUnread,
            "right-click sync is selected by default");
        Seg(settings,local).IsChecked=true;
        var startup=Nodes<CheckBox>(settings).First();startup.IsChecked=!startup.IsChecked;
        ChooseSkin(settings,"炭黑时计");Seg(settings,"屏幕右侧").IsChecked=true;
        var slider=Nodes<Slider>(settings).First();slider.Value=31;Pump(160);
        var thumb=Nodes<Thumb>(slider).Single();
        Check(thumb.TranslatePoint(new Point(0,0),slider).X>slider.ActualWidth*.6&&Nodes<TextBlock>(settings).Any(x=>x.Text=="31 字"),
            "styled slider thumb and value track the selected number");
        Click(Find(settings,"取消"));Pump(90);
        Check(!t.Options.KeepCodexUnread&&t.Options.Startup&&t.Options.Palette==old&&t.Options.Left&&t.Options.Letters==8,"cancel preserves preferences after toggle and segment changes");
        dialog.Settings();Pump(215);settings=Dialog();
        Seg(settings,local).IsChecked=true;
        ChooseSkin(settings,"炭黑时计");Seg(settings,"固定展开").IsChecked=true;
        Click(Find(settings,"保存设置"));Pump();
        Check(t.Options.Palette==SkinKind.Carbon&&outline.Palette==SkinKind.Carbon&&t.Options.Pinned&&o.PanelMode=="drawer","theme and pin applied from gallery and settings");
        dialog.Settings();Pump();SaveImageClone(Dialog(),"preferences-dark.png");
        Check(t.Options.KeepCodexUnread&&Seg(Dialog(),local).IsChecked==true,"local-only action survives saving and reopening settings");
        dialog.Close();
        var group=StudioTasks();t.Apply(Snap(group));o.Refresh();Pump();
        dialog.List();Pump();SaveImageClone(Dialog(),"inbox-dark.png");
        Check(Find(Dialog(),"确认发布计划")!=null,"pending task reachable from tray list");
        var inbox=Dialog();
        RightClick(Find(inbox,group[0].Name));RightClick(Find(inbox,group[2].Name));
        Check(Dialog()==inbox&&t.Unread.Count==2&&t.Requests.Count()==1&&t.Running.Count==2,
            "right-clicking running or pending tasks leaves the list and request unchanged");
        int syncs=0;o.SyncRead=_=>syncs++;
        RightClick(Find(inbox,group[3].Name));Pump();
        Check(syncs==0&&Dialog()==inbox&&t.Unread.Count==1&&t.Unread.ContainsKey(group[4].Id)&&
            Nodes<TextBlock>(inbox).Any(x=>x.Text=="已完成 · 未读  1"),"tray right-click dismisses only the chosen result locally");
        dialog.Close();
        t.Apply(Snap([]));o.Refresh();Pump();
        Check(!o.PanelVisible&&o.ToastCount==0,"no stale surfaces or cards after the burst");
        Console.WriteLine($"Total {passed}");
    }
}
