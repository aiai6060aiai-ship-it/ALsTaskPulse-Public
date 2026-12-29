// SPDX-License-Identifier: MPL-2.0
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using ALsTaskPulse;

// Interactive fixture. Only the transition to "completed" is synthetic.
// It uses the real toast view and protocol handler, with a separate in-memory journal.
internal static class AlertClick
{
    public static int Run(string target)
    {
        using var db=new CodexReader(CodexReader.Home,Clock.Now-86400000);
        var chat=db.Poll(true)!.Chats.Single(t=>t.Id==target);
        var recipient=chat with {Phase=Phase.Running,Read=null,Question=null,End=0};
        var now=Clock.Now;
        var tracker=new Tracker(new Settings{Letters=30},new Journal{FirstSeen=now-100});
        tracker.Apply(new([recipient],now,true,1));
        tracker.Apply(new([recipient with{Phase=Phase.Completed,End=now,Read=false}],now+1,true,1));
        var signal=tracker.Visible.Single().Event;
        var log=Path.Combine(Environment.CurrentDirectory,".build","validation","click.log");
        void Report(string value)=>File.AppendAllText(log,$"{DateTimeOffset.Now:O} {value}\n");
        var app=new Application{ShutdownMode=ShutdownMode.OnLastWindowClose};
        var skin=new Skin();
        var view=new Views(tracker,skin);
        var host=new Window{Title="ALsTaskPulse · 完成提醒实测",ShowInTaskbar=true,
            Topmost=true,WindowStartupLocation=WindowStartupLocation.Manual,
            Left=SystemParameters.WorkArea.Right-354,Top=SystemParameters.WorkArea.Top+64,
            SizeToContent=SizeToContent.WidthAndHeight,ResizeMode=ResizeMode.NoResize,Background=skin.Soft};
        bool clicked=false;
        view.Inspect=n=>
        {
            if(n.Type!=Signal.Success||n.ChatId!=target)throw new InvalidDataException("Unexpected toast destination");
            Report($"Click {n.Type} {n.ChatId}");
            clicked=WindowsServices.Jump(n.ChatId);
            Report("Windows accepted "+clicked);
            if(clicked){tracker.Opened(n);host.Close();}
        };
        var card=view.Toast(signal);
        var heading=skin.Label("跳转测试  ·  点击下方完成提醒",12,skin.Sub);
        host.Content=Skin.Gap(Skin.Stack(Skin.Gap(heading,3,0,0,10),card),20,14,20,20);
        var expiry=new DispatcherTimer{Interval=TimeSpan.FromMinutes(3)};
        expiry.Tick+=(_,_)=>host.Close();expiry.Start();
        Report($"Ready {signal.ChatId}");
        app.Run(host);
        return clicked?0:2;
    }
}
