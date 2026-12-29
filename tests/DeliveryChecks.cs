// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

internal static partial class Program
{
    private static void DeliveryChecks()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var t=Model();
        t.Options.Seconds=2;t.Options.SetRate(.25);t.Options.Left=true;
        t.Options.Animation=MotionPreset.Silk;t.Options.Palette=SkinKind.Silver;
        using var overlay=new Overlay(t,Skin.From(t.Options));
        var running=Enumerable.Range(0,5).Select(i=>TaskAt(i)).ToArray();
        long at=Clock.Now;
        var done=running.Select((chat,i)=>chat with{Phase=Phase.Completed,Read=false,End=at+i}).ToArray();
        void Apply(Chat[] list){t.Apply(Snap(list,Clock.Now));overlay.Refresh();}
        void Settle()
        {
            var timer=Stopwatch.StartNew();
            while(app.Windows.OfType<Flyout>().SelectMany(Nodes<ToastSurface>).Any(s=>s.Moving))
            {
                if(timer.ElapsedMilliseconds>9000)throw new TimeoutException("Toast stack never settled");
                StepLoop(10);
            }
        }
        Apply(running);StepLoop(100);Apply(done);Settle();
        var first=t.Visible[0];long firstDeadline=first.Until;
        long afterEntry=firstDeadline-Clock.Now;
        var successor=t.Waiting[0];
        t.Opened(t.Visible[1].Event);overlay.Refresh();Settle();
        Check(t.Visible.Contains(first)&&first.Until==firstDeadline,"stack updates do not restart other notification timers");
        var replacement=t.Visible.Single(c=>c.Event==successor);
        long afterSwap=replacement.Until-Clock.Now;
        Console.WriteLine($"2s dwell at 0.25x: {afterEntry}ms after entry, {afterSwap}ms after handoff");

        bool accept=false;
        var dialogs=new Dialogs(t,new()){Open=id=>Task.FromResult(accept&&id==done[4].Id)};
        dialogs.List();StepLoop(120);
        var tray=app.Windows.Cast<Window>().Single(w=>w.Title.StartsWith("任务与未读结果"));
        var queued=Nodes<Button>(tray).Single(b=>AutomationProperties.GetName(b)==done[4].Name);
        void Click()=>queued.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        Click();
        Check(tray.IsVisible&&t.Waiting.Count==1&&t.Unread.Count==5,"failed tray jump keeps the queued card and unread list");
        accept=true;Click();
        bool cancelled=!tray.IsVisible&&t.Waiting.Count==0&&t.Unread.Count==5;
        Console.WriteLine($"Queued after successful tray jump: {t.Waiting.Count}, unread: {t.Unread.Count}");

        var drawer=new Views(t,Skin.From(t.Options)).CreateDrawer();
        drawer.Update(false,800);
        drawer.Root.Measure(new Size(Views.Width,800));
        drawer.Root.Arrange(new Rect(drawer.Root.DesiredSize));drawer.Root.UpdateLayout();
        var row=Nodes<Views.TaskButton>(drawer.Root).Single(b=>b.Tag is Notice n&&n.ChatId==done[0].Id);
        var tomorrow=DateTimeOffset.FromUnixTimeMilliseconds(at).AddDays(1);
        drawer.UpdateTime(tomorrow.ToUnixTimeMilliseconds());
        string expected=DateTimeOffset.FromUnixTimeMilliseconds(at).LocalDateTime.ToString("MM/dd HH:mm");
        Console.WriteLine($"Retained row on next day: {row.Time.Text}, expected {expected}");
        Check(afterEntry is >=1800 and <=2000,"full configured dwell after slow entry");
        Check(afterSwap is >=1800 and <=2000,"outgoing and incoming travel do not consume the queued card's dwell");
        Check(cancelled,"tray jump cancels only the selected queued toast without marking it read");
        Check(row.Time.Text==expected&&row.Time.FontSize==12.5,"retained unread row gains a date and smaller silver clock after midnight");
        t.Tick(replacement.Until-1);
        Check(t.Visible.Contains(replacement),"replacement survives until the final millisecond");
        t.Tick(replacement.Until);
        Check(!t.Visible.Contains(replacement)&&t.Unread.Count==5,"replacement expires on schedule with unread results intact");
        overlay.Refresh();Settle();
        Check(overlay.ToastCount==0,"no queued result reappears after a successful tray jump");
        Console.WriteLine($"Total {passed}");
    }
}
