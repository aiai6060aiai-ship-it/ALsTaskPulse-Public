// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using Microsoft.Data.Sqlite;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

internal static partial class Program
{
    // Opt-in integration test. Only a fresh throwaway CODEX_HOME gets test rows.
    private static void CodexSyncChecks()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var home=Directory.CreateDirectory(Path.Combine(Dir,Guid.NewGuid().ToString("N"))).FullName;
        var exe=CodexReadSync.Executable()??throw new FileNotFoundException("Missing packaged Codex CLI");
        var start=new ProcessStartInfo(exe,"app-server --stdio"){
            UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,
            RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=home
        };
        start.Environment["CODEX_HOME"]=home;
        using(var server=Process.Start(start)!)
        {
            server.BeginErrorReadLine();
            server.StandardInput.WriteLine("""{"id":1,"method":"initialize","params":{"clientInfo":{"name":"pulse_tests","version":"1"}}}""");
            _=server.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(12)).GetAwaiter().GetResult();
            server.StandardInput.Close();
            if(!server.WaitForExit(5000)){server.Kill();throw new TimeoutException("Test server did not exit");}
        }
        var file=Path.Combine(home,"state_5.sqlite");
        Check(File.Exists(file),"Codex created a separate local state database for the test");
        using var db=new SqliteConnection(new SqliteConnectionStringBuilder{
            DataSource=file,Mode=SqliteOpenMode.ReadWrite,Pooling=false}.ToString());
        db.Open();
        void Run(string sql){using var cmd=db.CreateCommand();cmd.CommandText=sql;cmd.ExecuteNonQuery();}
        Chat Seed(int i)
        {
            var c=TaskAt(i,Phase.Completed,false) with{Id=Guid.NewGuid().ToString(),Turn=Guid.NewGuid().ToString(),
                ReadRevision=Guid.NewGuid().ToString(),SegmentId=Guid.NewGuid().ToString()};
            Run($"""
                INSERT INTO threads(id,rollout_path,created_at,updated_at,source,model_provider,cwd,title,sandbox_policy,approval_mode,originator)
                VALUES ('{c.Id}','rollout-{c.Id}_{c.SegmentId}.jsonl',{now/1000},{now/1000},'vscode','openai','D:/Test','模拟任务','read-only','never','Codex Desktop');
                INSERT INTO thread_read_receipts(thread_id,first_unread_turn,revision,last_published_turn)
                VALUES ('{c.Id}','{c.Turn}','{c.ReadRevision}','{c.Turn}');
                """);
            return c;
        }
        var first=Seed(1);var other=Seed(2);
        var model=Model();model.Options.Seconds=30;model.Options.Pinned=false;model.Options.Palette=SkinKind.Orbit;
        var sync=new CodexReadSync(home);
        Task<CodexReadSync.Result>? sent=null;
        int sends=0,opens=0;
        using var overlay=new Overlay(model,Skin.From(model.Options)){
            OpenNotice=_=>opens++,SyncRead=c=>{sends++;sent=Task.Run(()=>sync.MarkAsync(c,default));}
        };
        model.Apply(Snap([]));model.Apply(Snap([first]));overlay.Refresh();
        var toast=app.Windows.OfType<Flyout>().SelectMany(Nodes<ToastSurface>).Single();
        for(int i=0;i<200&&toast.Moving;i++)StepLoop(15);
        Check(CodexReader.Receipt(home,first)==(false,first.ReadRevision)&&sent==null,"no sync on notification delivery");
        var btn=Nodes<Button>(toast).Single();
        RightClick(btn);overlay.Acknowledge(first);
        Check(sends==1&&opens==0&&model.Unread.Count==0&&!toast.IsHitTestVisible,
            "right-click withdraws immediately and schedules a single background request");
        var clock=Stopwatch.StartNew();
        while(!sent!.IsCompleted&&clock.ElapsedMilliseconds<16000)StepLoop(15);
        var outcome=sent.GetAwaiter().GetResult();
        Console.WriteLine($"App server: {outcome} in {clock.ElapsedMilliseconds} ms");
        var actual=CodexReader.Receipt(home,first);
        Check(outcome==CodexReadSync.Result.Read&&actual.Read==true&&actual.Revision!=first.ReadRevision,
            "the installed Codex CLI confirms the originating chat read with a new revision");
        Check(CodexReader.Receipt(home,other)==(false,other.ReadRevision),"other unread chats are untouched");
        var local=Seed(3);
        model.Apply(Snap([first with{Read=true},local]));overlay.Refresh();
        model.Options.KeepCodexUnread=true;
        overlay.Theme(Skin.From(model.Options));
        for(int i=0;i<240&&app.Windows.OfType<Flyout>().SelectMany(Nodes<ToastSurface>).Any(s=>s.Moving);i++)StepLoop(15);
        var localButton=app.Windows.OfType<Flyout>().SelectMany(Nodes<ToastSurface>).SelectMany(Nodes<Button>).Single();
        Check(System.Windows.Automation.AutomationProperties.GetHelpText(localButton).Contains("右键仅收起，保留未读"),
            "changing the setting updates a mounted notification");
        RightClick(localButton);
        Check(sends==1&&opens==0&&overlay.ToastCount==0&&model.Unread.Count==0&&
            CodexReader.Receipt(home,local)==(false,local.ReadRevision),
            "local dismissal withdraws the card without a request or change to the Codex read receipt");
        model.Options.KeepCodexUnread=false;
        model.Apply(Snap([local]));overlay.Theme(Skin.From(model.Options));
        Check(model.Unread.Count==0&&sends==1&&CodexReader.Receipt(home,local)==(false,local.ReadRevision),
            "re-enabling sync cannot backfill locally dismissed turns");
        CodexReadSync.Result Mark(Chat c)=>Task.Run(()=>sync.MarkAsync(c,default)).GetAwaiter().GetResult();
        Check(Mark(other with{Turn="different"})==CodexReadSync.Result.Changed&&
            Mark(other with{ReadRevision="stale"})==CodexReadSync.Result.Changed&&CodexReader.Receipt(home,other).Read==false,
            "a changed revision or newer turn prevents the write");
        Check(Mark(other with{Question="q:ask"})==CodexReadSync.Result.Unavailable&&
            Mark(other with{Phase=Phase.Failed})==CodexReadSync.Result.Unavailable&&CodexReader.Receipt(home,other).Read==false,
            "questions and failures cannot mark a chat read");
        Run($"UPDATE thread_read_receipts SET last_published_turn='previous' WHERE thread_id='{other.Id}'");
        var pending=Task.Run(()=>sync.MarkAsync(other with{Read=null,ReadRevision=null},default));
        StepLoop(400);
        Check(!pending.IsCompleted,"wait for a delayed publication without marking the previous turn");
        Run($"UPDATE thread_read_receipts SET last_published_turn='{other.Turn}' WHERE thread_id='{other.Id}'");
        Check(pending.GetAwaiter().GetResult()==CodexReadSync.Result.Read&&CodexReader.Receipt(home,other).Read==true,
            "the same result is acknowledged after publication");
    }
}
