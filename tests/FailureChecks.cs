// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

internal static partial class Program
{
    private static void FailureChecks()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        static Tracker Reload(Tracker source)=>new(source.Options,JsonSerializer.Deserialize<Journal>(JsonSerializer.Serialize(source.Log))!);
        var a=TaskAt(1) with{Name="生成周报预览图",Project="每周简报"};
        var b=TaskAt(2) with{Name="校对活动邀请函",Project="团队日历"};
        var failed=a with{Phase=Phase.Failed,End=now+20,Read=true};
        var other=b with{Phase=Phase.Failed,End=now+30};
        var done=TaskAt(3,Phase.Completed,false) with{Name="更新导航图标",Project="DemoBoard"};
        var active=TaskAt(4) with{Name="整理版本说明",Project="开发者手册"};
        var t=Model();
        t.Apply(Snap([a,b]));
        t.Apply(Snap([failed,other,done]));
        Check(t.Failures.SequenceEqual([other,failed])&&t.Visible.Count==3&&t.Unread.Count==1&&t.ResultCount==3,
            "failed results lead, newest first, even if Codex has a read receipt");
        var revision=t.ContentRevision;
        t.Tick(now+6000);
        Check(t.Visible.Count==0&&t.Failed.Count==2&&t.ContentRevision==revision&&t.ResultsOnly,
            "expiring the last notification leaves retained rows and counts intact");
        t=Reload(t);t.Apply(Snap([failed,other,done]));
        Check(t.Failed.Count==2&&t.Visible.Count==0,"restart restores without replaying toasts");
        t.Opened(failed.Key);
        Check(t.Failed.Count==2,"left-click navigation alone never clears failures");
        Check(t.Acknowledge(failed)&&!t.Acknowledge(failed)&&t.Failed.Single().Value==other&&t.Unread.Count==1&&
            t.Log.ManualReadTurns.Count==0&&!t.Log.Observed.ContainsKey(failed.Key),"clear exactly one failed turn with no read receipt");
        t=Reload(t);t.Apply(Snap([failed,other,done]));
        Check(t.Failed.Single().Value==other&&t.ResultCount==2,"cleared failure remains gone across restart");
        t.Apply(Snap([other,done]));t.Apply(Snap([failed,other,done]));
        Check(t.Failed.Count==1&&t.Visible.Count==0,"short projection gap cannot reannounce a cleared failure");
        var retry=a with{Turn="new",Start=now+8500};
        t.Apply(Snap([retry,b with{Turn="retry"},done]));
        Check(t.Failed.Count==0&&t.Running.Count==2&&!t.Acknowledge(other),"new work replaces prior errors, stale row click ignored");
        var again=retry with{Phase=Phase.Failed,End=now+8800};
        t.Apply(Snap([again,done]));
        Check(t.Failed.Single().Value==again&&!t.Acknowledge(failed)&&t.Visible.Single().Event.Type==Signal.Error,
            "a later failure in the same chat can be reported independently");
        t.Apply(Snap([retry with{Phase=Phase.Completed,End=now+9100,Turn="ok",Read=false},done]));
        Check(t.Failed.Count==0&&t.Unread.Count==2,"successful retry is counted only as a completion");
        var upgrade=new Tracker(new(),new(){FirstSeen=now-9000000,FailureSince=now,Observed={[b.Key]=now-10000}});
        upgrade.Apply(Snap([failed with{End=now-500},other with{End=now-400},TaskAt(3,Phase.Stopped),TaskAt(4,Phase.Unknown)]));
        Check(upgrade.Failed.Single().Key==b.Id&&upgrade.Visible.Count==0,
            "upgrade excludes old historical failures, stopped and unknown tasks, but retains work tracked before upgrade");
        var offline=Reload(upgrade);
        offline.Apply(Snap([failed,other with{End=now-400}]));
        Check(offline.Failed.Count==2&&offline.Visible.Count==0,"failure while offline restored on the next launch");
        var burst=Model();
        var batch=Enumerable.Range(1,6).Select(i=>TaskAt(i)).ToArray();
        burst.Apply(Snap(batch));
        var errors=batch.Select((item,i)=>item with{Phase=Phase.Failed,End=now+i}).ToArray();
        burst.Apply(Snap(errors));
        Check(burst.Failed.Count==6&&burst.Visible.Count==3&&burst.Waiting.Count==3&&burst.Acknowledge(errors[4])&&
            burst.Waiting.Count==2&&burst.Acknowledge(errors[0])&&burst.Visible.Count==3&&burst.Waiting.Count==1,
            "clearing a visible or queued failure removes just that toast, with FIFO refill");
        burst.Tick(Clock.Now+10000);burst.Tick(Clock.Now+20000);
        Check(burst.Failed.Count==4&&burst.Visible.Count==0&&burst.Unread.Count==0,"all unhandled failures survive burst expiry");

        t=Model();t.Options.Palette=SkinKind.WingedAce;t.Options.Pinned=false;t.Options.Position=AwayFromPointer(t.Options);
        t.Apply(Snap([a]));t.Apply(Snap([failed]));
        t.Tick(now+10000);
        int saves=0,syncs=0;
        Notice? target=null;
        using var overlay=new Overlay(t,Skin.From(t.Options)){Save=()=>saves++,SyncRead=_=>syncs++,OpenNotice=n=>target=n};
        overlay.Refresh();StepLoop(500);
        Check(overlay.PanelVisible&&overlay.PanelMode=="handle"&&overlay.ToastCount==0,"failure-only badge remains after timeout");
        overlay.Reveal();StepLoop(750);
        var dock=app.Windows.OfType<Flyout>().SelectMany(Nodes<DockSurface>).Single();
        var button=Nodes<Views.CompletedRow>(dock).Single();
        Check(button.Tag is Notice {Type:Signal.Error}&&AutomationProperties.GetHelpText(button).Contains("右键清除失败记录"),
            "hovering the failure-only badge reveals a clearable error");
        button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        Check(target?.ChatId==a.Id&&target.Type==Signal.Error&&t.Failed.Count==1,"failure opens the original chat and stays visible");
        RightClick(button.Time);StepLoop(450);
        Check(!overlay.PanelVisible&&t.Failed.Count==0&&saves==1&&syncs==0,"right-click inside failure row clears and saves locally, no Codex sync");

        var mixed=Model();mixed.Apply(Snap([failed,done,active]));
        var dialogs=new Dialogs(mixed,new()){Acknowledge=c=>mixed.Acknowledge(c)};
        dialogs.List();StepLoop(220);
        var window=app.Windows.Cast<Window>().Single(w=>w.Title=="任务与未读结果 · ALsTaskPulse");
        var trayRow=NamedButton(window,failed.Name);
        Check(Nodes<TextBlock>(window).Any(x=>x.Text=="执行失败  1")&&AutomationProperties.GetHelpText(trayRow).Contains("右键清除失败记录"),
            "tray list keeps failure and unread sections separate");
        RightClick(trayRow);StepLoop(110);
        Check(mixed.Failed.Count==0&&mixed.Unread.Count==1&&mixed.Running.Count==1,"tray list dismisses only that failure");
        dialogs.Close();

        var sample=Model();
        sample.Apply(Snap([active,failed,done]));
        var sheet=Skin.Stack();var line=Skin.Line();
        foreach(var kind in SkinCatalog.All)
        {
            var ui=new Views(sample,new Skin(kind));
            var panel=ui.Drawer(false,800);var badge=ui.Handle();
            var preview=Skin.Line(Skin.Gap(panel,12,12,12,12),Skin.Gap(badge,3,12,12,12));
            // Realize the scroll viewer's content before reading the visual tree.
            preview.Measure(new Size(410,800));preview.Arrange(new Rect(preview.DesiredSize));preview.UpdateLayout();
            if(kind==SkinKind.WingedAce)SaveImage(preview,"failure-mixed.png");
            else
            {
                if(line.Children.Count==3){sheet.Children.Add(line);line=Skin.Line();}
                line.Children.Add(preview);
            }
            var rows=Nodes<Views.CompletedRow>(panel).ToArray();
            var indicator=Nodes<Border>(badge).Single(x=>x.Background==Skin.FailureBadge);
            double bottom=indicator.TranslatePoint(new Point(0,indicator.ActualHeight),badge).Y;
            Check(bottom<=badge.ActualHeight-badge.Padding.Bottom+.01&&indicator.ActualHeight>=17,
                kind+" failure counter stays inside the badge padding");
            Check(rows.Length==2&&rows[0].Tag is Notice {Type:Signal.Error}&&rows[1].Tag is Notice {Type:Signal.Success}&&
                Nodes<TextBlock>(badge).Last().Text=="2"&&badge.ToolTip is string text&&text.Contains("1 失败")&&text.Contains("1 项未读"),
                kind+" mixed results give distinct rows and one badge with the exact breakdown");
            if(line.Children.Count==3&&sheet.Children.Count==3)
            {
                sheet.Children.Add(line);SaveImage(sheet,"failure-skins-"+(int)kind+".png");
                sheet=Skin.Stack();line=Skin.Line();
            }
        }
        sample.Apply(Snap([failed]));
        var only=new Views(sample,new Skin(SkinKind.WingedAce));
        SaveImage(Skin.Line(Skin.Gap(only.Drawer(false,800),12,12,12,12),Skin.Gap(only.Handle(),3,12,12,12)),"failure-only.png");
    }
}
