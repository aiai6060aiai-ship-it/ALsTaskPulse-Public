// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls.Primitives;
using System.Runtime.InteropServices;
using Microsoft.Data.Sqlite;

internal static partial class Program
{
    private static int passed;
    private static readonly long now=Clock.Now;
    private static string Dir=>Path.Combine(Environment.CurrentDirectory,".build","validation");
    private static string Id(int i)=>$"00000000-0000-7000-8000-{i:D12}";
    private static Chat TaskAt(int i,Phase phase=Phase.Running,bool? read=null)=>new(Id(i),i switch{
        0=>"编写示例应用使用指南",1=>"整理示例应用测试结果",2=>"页面排版",3=>"工作台提醒",4=>"确认展示尺寸",5=>"更新软件图标",6=>"打包应用",7=>"校对文稿",_=>"整理书签"
    },"项目 "+i,"turn"+i,phase,now-i*1000,phase==Phase.Running?0:now+i*100,read);
    private static Snapshot Snap(IEnumerable<Chat> chats,long at=0)=>new(chats.ToList(),at==0?now:at,true,0);
    private static Tracker Model()=>new(new(),new(){FirstSeen=now-50000});
    // DockSurface rounds the small badge to actual device pixels. At 175%
    // The shared 50-DIP default is 87.5 pixels at 175% scaling.
    private static double BadgeWidth(DockSurface dock)
    {
        double scale=VisualTreeHelper.GetDpi(dock).DpiScaleX;
        return Math.Round(50*scale)/scale;
    }
    private static Size BadgeSize(DockSurface dock,double height)
    {
        double scale=VisualTreeHelper.GetDpi(dock).DpiScaleY;
        return new(BadgeWidth(dock),Math.Round(height*scale)/scale);
    }
    // A real hover holds the drawer open. Put the fixture on the far half
    // of the display without moving the user's pointer.
    private static double AwayFromPointer(Settings options)
    {
        var area=Desktop.ScreenFor(options).WorkingArea;
        return System.Windows.Forms.Cursor.Position.Y<area.Top+area.Height/2?.78:.22;
    }
    private static void Check(bool ok,string title)
    {
        if(!ok)throw new Exception("FAIL "+title);
        Console.WriteLine($"PASS {++passed:D2}  {title}");
    }
    [STAThread] static int Main(string[] args)
    {
        Directory.CreateDirectory(Dir);
        if(args.Contains("--licenses")){CheckLegalDocuments();CheckLicenseWindow();Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--tray")){TrayIconChecks();Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--failures")){FailureChecks();Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--history")){HistoryChecks();Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--audit-history")){AuditHistory();Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--sync-read")){CodexSyncChecks();Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--segments")){SegmentChecks();Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--reliability")){ReliabilityChecks();Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--review")){ProjectReviewChecks();Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--audit-segments")){AuditSegments();return 0;}
        if(args.Contains("--probe")){Probe();return 0;}
        if(args.Contains("--timing")){Timing();return 0;}
        if(args.Contains("--motion-timing")){MotionTiming();return 0;}
        if(args.Contains("--hover-motion")){HoverMotionChecks();Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--notification-motion")){NotificationMotionChecks();Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--morph")){Morph(args.Contains("--preview"));return 0;}
        if(args.Contains("--height")){HeightMotion(args.Contains("--preview"));return 0;}
        if(args.Contains("--gallery")){GalleryChecks();return 0;}
        if(args.Contains("--journeys")){JourneyChecks();return 0;}
        if(args.Contains("--motions")){MotionGalleryChecks(args.Contains("--preview"));return 0;}
        if(args.Contains("--styles")){StyleChecks();return 0;}
        if(args.Contains("--op")){PanelTransitionChecks(args.Contains("--preview"));return 0;}
        if(args.Contains("--continuous")){PanelTransitionChecks(args.Contains("--preview"),true);return 0;}
        if(args.Contains("--entry")){BadgeEntryChecks(args.Contains("--preview"));return 0;}
        if(args.Contains("--wheel")){WheelChecks(args.Contains("--preview"));return 0;}
        if(args.Contains("--icons")){IconChecks(args.Contains("--preview"));return 0;}
        if(args.Contains("--icon-size")){IconSizeChecks();return 0;}
        if(args.Contains("--book")){BookChecks(args.Contains("--preview"));Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--emblems")){EmblemChecks(args.Contains("--preview"));return 0;}
        if(args.Contains("--plume")){PlumeChecks(args.Contains("--preview"));return 0;}
        if(args.Contains("--refresh")){RefreshRateChecks(args.Contains("--measure"));return 0;}
        if(args.Contains("--busy-frames")){BusyFrameChecks();return 0;}
        if(args.Contains("--bake-plume")){PlumeArt.Bake();return 0;}
        if(args.Contains("--attention")){AttentionChecks(args.Contains("--preview"));return 0;}
        if(args.Contains("--symbols")){SymbolMotionChecks(args.Contains("--preview"));return 0;}
        if(args.Contains("--continuity")){Continuity(args.Contains("--baseline"));return 0;}
        if(args.Contains("--live-preview")){PreviewChecks();return 0;}
        if(args.Contains("--support")){SupportChecks();Console.WriteLine("Total "+passed);return 0;}
        if(args.Contains("--hover")){HoverChecks();return 0;}
        if(args.Contains("--toast")){ToastMotion(args.Contains("--preview"));return 0;}
        if(args.Contains("--delivery")){DeliveryChecks();return 0;}
        if(args.Contains("--interaction")){Interactions();return 0;}
        if(args.Contains("--request-window"))return RequestWindow();
        if(args.Length==2 && args[0]=="--alert-test")return AlertClick.Run(Guid.ParseExact(args[1],"D").ToString());
        if(args.Contains("--jump"))
        {
            var id=args[Array.IndexOf(args,"--jump")+1];
            Check(WindowsServices.Jump(id),"Windows accepted codex://threads link");
            System.Threading.Thread.Sleep(1300);
            GetWindowThreadProcessId(GetForegroundWindow(),out var pid);
            var proc=Process.GetProcessById((int)pid);
            Console.WriteLine($"Foreground after launch={proc.ProcessName}");
            return 0;
        }
        if(args.Contains("--ui")){TestWindows();return 0;}
        CheckLegalDocuments();
        Logic();ReadChecks();RegressionChecks();SegmentChecks();ReliabilityChecks();ProjectReviewChecks();AppearanceMigration();TrayIconChecks();Render();
        Console.WriteLine("Total "+passed);
        return 0;
    }
    private static void Probe()
    {
        var sw=Stopwatch.StartNew();
        using var r=new CodexReader(CodexReader.Home,now);
        var snap=r.Poll(true)!;
        var elapsed=sw.ElapsedMilliseconds;
        var t=new Tracker(new(),new(){FirstSeen=now});
        t.Apply(snap);
        Console.WriteLine($"index={snap.HasActiveIndex} inspected={snap.Inspected} running={t.Running.Count} pending={t.Requests.Count()} unread={t.Unread.Count} stale={snap.Chats.Count(c=>c.Phase==Phase.Unknown)} first={elapsed}ms");
        Check(t.Ready&&snap.HasActiveIndex,"live data sources");
        Check(snap.Chats.All(c=>Guid.TryParse(c.Id,out _)),"valid desktop chat IDs");
        Check(t.Unread.Count==0&&t.Visible.Count==0,"ignore historical results");
        sw.Restart();for(int i=0;i<10;i++)r.Poll(true);
        Console.WriteLine($"refresh mean {sw.Elapsed.TotalMilliseconds/10:0.00}ms");
        using var previous=new CodexReader(CodexReader.Home,now-3600000);
        var chat=previous.Poll(true)!.Chats;
        Console.WriteLine($"last hour samples={chat.Count} read={chat.Count(t=>t.Read==true)} unread={chat.Count(t=>t.Read==false)} prompts={chat.Count(t=>t.Question!=null)}");
    }
    private static void Logic()
    {
        var t=Model();var first=TaskAt(0);var second=TaskAt(1);
        t.Apply(Snap([first,second,TaskAt(90,Phase.Completed,false) with{End=now-82000}]));
        Check(t.Running.Count==2&&t.Unread.Count==0,"take over live chats only");
        t.Apply(Snap([first with{Phase=Phase.Completed},second]));
        Check(t.Unread.Count==1&&t.Visible.Count==1&&t.Running.Count==1,"finish one while another runs");
        var both=new[]{TaskAt(0,Phase.Completed,false),TaskAt(1,Phase.Completed,false)};
        t.Apply(Snap(both));t.Apply(Snap(both));
        Check(t.Unread.Count==2&&t.Visible.Count==2,"deduplicate same turn");
        t.Opened(t.Visible[0].Event);
        Check(t.Unread.Count==2&&t.Visible.Count==1,"opening URL is not a read receipt");
        t.Apply(Snap([both[0] with{Read=true},both[1]]));
        Check(t.Unread.Count==1,"read via overlay");
        t.Apply(Snap(both.Select(c=>c with{Read=true})));
        Check(t.Unread.Count==0&&t.Visible.Count==0,"read via Codex sidebar");
        var former=Model();former.Apply(Snap([first]));
        var resume=new Tracker(former.Options,former.Log);
        resume.Apply(Snap([..both,TaskAt(2,Phase.Completed,true)]));
        Check(resume.Unread.Count==2&&resume.Visible.Count==0,"offline recovery with no replay");
        var repeat=new Tracker(resume.Options,resume.Log);
        repeat.Apply(Snap([..both,TaskAt(2,Phase.Completed,true)]));
        Check(repeat.Unread.Count==2&&repeat.Visible.Count==0,"repeat restart idempotent");
        t=Model();var five=Enumerable.Range(0,5).Select(i=>TaskAt(i)).ToArray();
        var done=Enumerable.Range(0,5).Select(i=>TaskAt(i,Phase.Completed,false)).ToArray();
        t.Apply(Snap(five));t.Apply(Snap(done,now+1000));
        Check(t.Visible.Count==3&&t.Waiting.Count==2&&t.Unread.Count==5,"three visible plus two waiting");
        t.Apply(Snap(done.Select((c,i)=>i==1?c with{Read=true}:c),now+3000));
        Check(t.Visible[^1].Event.ChatId==Id(3)&&t.Visible[^1].Until==now+8000&&t.Waiting.Count==1,"FIFO refill with own timer");
        t.Apply(Snap(done.Select((c,i)=>i is 1 or 4?c with{Read=true}:c),now+4000));
        t.Tick(now+6001);
        Check(t.Visible.Count==1&&t.Waiting.Count==0&&t.Unread.Count==3,"skip read item while queued");
        t.Tick(now+8000);
        Check(t.Visible.Count==0&&t.Unread.Count==3,"time out without read");
        t=Model();t.Apply(Snap(five));
        t.Apply(Snap([TaskAt(0,Phase.Stopped),TaskAt(1,Phase.Failed),TaskAt(2,Phase.Unknown)]));
        Check(t.Visible.Single().Event.Type==Signal.Error&&t.Unread.Count==0,"failure only, interruption silent");
        t.Apply(Snap([TaskAt(1,Phase.Completed) with{Turn="retry"}]));
        Check(t.Visible.Single().Event.Type==Signal.Success&&t.Unread.Count==1,"successful retry");
        t=Model();t.Apply(Snap(five));t.Move(Id(4),Id(1));t.Apply(Snap(five));
        Check(t.Running[1].Id==Id(4)&&t.Running[2].Id==Id(1),"manual order kept on update");
        t.Apply(Snap([..five,TaskAt(7) with{Start=now+1000}]));
        Check(t.Running[0].Id==Id(7)&&t.Running[2].Id==Id(4),"insert new without disturbing existing order");
        t.Options.Letters=1;
        Check(t.Options.Label(first)=="编…"&&t.Options.Label(TaskAt(3) with{Name="👩‍💻开发"})=="👩‍💻…","grapheme-safe title prefix");
        t=Model();t.Apply(Snap([first]));
        var q=TaskAt(0,Phase.Completed,false) with{Question="q:abc",QuestionTime=now};
        t.Apply(Snap([q]));
        Check(t.Requests.Count()==1&&t.Visible.Count==0&&t.Unread.Count==0,"formal question overrides completion");
        t.AddWindows(new("win:q",Signal.Input,now,[q.Name]));
        Check(t.Requests.Count()==1,"same prompt from OS and local");
        t.Opened(t.Requests.Single());t.Tick(now+40000);
        Check(t.Requests.Count()==1,"open and timeout keep prompt");
        t.Dismiss(t.Requests.Single(),now);t.Apply(Snap([q]));
        Check(!t.Requests.Any(),"dismiss only this request");
        t.Apply(Snap([q with{Question="q:b",QuestionTime=now+200}]));
        Check(t.Requests.Count()==1,"new request can follow immediately");
        t.Apply(Snap([first with{Turn="new"}]));
        Check(t.Running.Count==1&&!t.Requests.Any(),"next turn resolves prompt");
        t.Apply(Snap([first,second]));
        t.AddWindows(new("win:approval",Signal.Approval,now,[first.Id]));
        Check(t.Requests.Single().ChatId==first.Id&&t.Running.Count==1,"exact notification ID");
        t.Apply(Snap([TaskAt(0,Phase.Stopped),second]));
        Check(!t.Requests.Any(),"stop resolves approval");
        t.Apply(Snap([first,second with{Name=first.Name}]));
        t.AddWindows(new("win:maybe",Signal.Approval,now,[first.Name]));
        Check(t.Requests.Single().ChatId==null&&t.Requests.Single().Candidates.Length==2,"ambiguous title opens chooser");
        t.Dismiss(t.Requests.Single(),now);t.AddWindows(new("win:maybe",Signal.Approval,now,[first.Name]));
        Check(!t.Requests.Any(),"duplicate notification after dismissal");
        t=Model();
        t.Apply(Snap([]));t.AddWindows(new("unmatched",Signal.Approval,now,["Approval required"]));
        Check(t.Requests.Single().ChatId==null&&t.Requests.Single().Candidates.Length==0,"unmatched notice kept without candidates");
        t.Apply(Snap([first,second]));
        Check(t.Requests.Single().Candidates.Length==2,"unmatched notice fills candidates once known");
        t.Dismiss(t.Requests.Single(),now);
        t.AddWindows(new("repeat",Signal.Approval,now+1,[first.Name]));
        t.Apply(Snap([first with{Phase=Phase.Completed,End=now+900},second],now+1000));
        Check(!t.Requests.Any()&&t.Visible.Single().Event.Type==Signal.Success,"approval clears on confirmed turn completion");
        var beforeRead=t.Log;
        var afterRead=new Tracker(t.Options,beforeRead);
        afterRead.Apply(Snap([first with{Phase=Phase.Completed,Read=true},second]));
        var again=new Tracker(afterRead.Options,afterRead.Log);
        again.Apply(Snap([first with{Phase=Phase.Completed,Read=true},second]));
        Check(again.Unread.Count==0&&again.Visible.Count==0,"read remains clear after restart");
        Check(CodexNotifications.Classify("other",["请求批准"])==null&&CodexNotifications.Classify(CodexNotifications.Family,["还需要继续吗？"])==null,"other apps and ordinary questions ignored");
        Check(CodexNotifications.Classify(CodexNotifications.Family,["Codex 需要你的批准"])==Signal.Approval&&CodexNotifications.Classify(CodexNotifications.Family,["Input required"])==Signal.Input,"explicit requests in Chinese and English");
        Check(WindowsServices.ThreadUri(first.Id).AbsoluteUri=="codex://threads/"+first.Id,"thread-specific deep link");
        var store=new Store(Path.Combine(Dir,"storage"));
        t.Options.Pinned=false;store.Save("prefs.json",t.Options);store.Flush();
        var read=store.Load<Settings>("prefs.json");
        Check(!read.Pinned&&read.Label(first)=="编写示例应用使用…","remember pin mode and title length");
        for(int i=0;i<100;i++)
        {
            t.Options.Letters=i%40+1;
            store.Save("prefs.json",t.Options);
            store.Save("tracking.json",t.Log);
        }
        store.Flush();
        Check(store.Load<Settings>("prefs.json").Letters==20&&store.Load<Journal>("tracking.json").FirstSeen==t.Log.FirstSeen&&
            !File.Exists(Path.Combine(store.DirectoryPath,"prefs.json.new")),"coalesced settings and tracking writes flushed on shutdown");
        var p=Desktop.Place(new(-1920,0,1920,1080),false,.99,1.5,270,380,10);
        Check(p.x==-420&&p.y+570<1080,"negative display coordinates and 150% scaling");
    }
    private static void Fixture(Action<bool,string> expect)
    {
        var path=Path.Combine(Dir,Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(path,"sqlite"));
        SqliteConnection Db(string name){var c=new SqliteConnection($"Data Source={Path.Combine(path,name)};Pooling=false");c.Open();return c;}
        void Run(SqliteConnection db,string sql){using var q=db.CreateCommand();q.CommandText=sql;q.ExecuteNonQuery();}
        using var s=Db("state_5.sqlite");using var h=Db("thread_history_1.sqlite");using var a=Db("sqlite/codex.db");
        Run(s,$"""
            CREATE TABLE threads(id,name,title,cwd,updated_at_ms,recency_at_ms,created_at_ms,archived,attached_thread_parent_id,source,originator,thread_source);
            CREATE TABLE thread_read_receipts(thread_id,first_unread_turn,last_published_turn);
            INSERT INTO threads VALUES ('{Id(1)}','测试一','','D:\项目',{now},0,0,0,null,'vscode','Codex Desktop','user'),
            ('{Id(2)}','旧任务','','D:\项目',{now-9999999},0,0,0,null,'vscode','Codex Desktop','user'),
            ('{Id(3)}','子任务','','D:\项目',{now},0,0,0,'{Id(1)}','vscode','Codex Desktop','user');
            INSERT INTO thread_read_receipts VALUES ('{Id(1)}',null,'previous');
            """);
        Run(a,$"CREATE TABLE active_chat_turns(thread_id);INSERT INTO active_chat_turns VALUES ('{Id(1)}')");
        Run(h,$$"""
            CREATE TABLE thread_turns(thread_id,turn_id,status,started_at,completed_at,rollout_ordinal,duration_ms);
            CREATE TABLE thread_items(thread_id,turn_id,item_id,item_type,item_json,created_at_ms,completed_at_ms,rollout_ordinal);
            INSERT INTO thread_turns VALUES ('{{Id(1)}}','a','inProgress',{{now/1000}},null,1,null),('{{Id(2)}}','b','inProgress',0,null,2,null);
            INSERT INTO thread_items VALUES ('{{Id(1)}}','a','x','agentMessage','{"text":"要继续吗？","phase":"final_answer"}',{{now}},null,1);
            """);
        using var r=new CodexReader(path,now-30000);
        var t=r.Poll()!.Chats.Single();
        Check(t.Phase==Phase.Running&&t.Question==null&&t.Read==null,"SQLite active, stale, subagent, question mark, delayed receipt");
        Check(r.Poll()==null,"idle data_version path");
        Run(h,$$"""
            UPDATE thread_turns SET status='completed',completed_at={{now/1000}} WHERE turn_id='a';
            UPDATE thread_items SET item_json='{"text":"请选择\n:::question_for_user{foo}","phase":"final_answer"}';
            """);
        Check(r.Poll()!.Chats.Single().Question!=null,"structured question inside final message");
        Run(h,$$"""INSERT INTO thread_items VALUES ('{{Id(1)}}','a','y','userMessage','{"text":"send_user_message_question_reply"}',{{now+500}},null,2)""");
        Run(s,"UPDATE thread_read_receipts SET first_unread_turn='a',last_published_turn='a'");
        t=r.Poll()!.Chats.Single();
        Check(t.Question==null&&t.Read==false&&t.LastReply>now,"formal response detected");
        Run(s,"UPDATE thread_read_receipts SET first_unread_turn=null");
        Check(r.Poll()!.Chats.Single().Read==true,"published read confirmation");
        Run(h,$$"""INSERT INTO thread_items VALUES ('{{Id(1)}}','a','z','agentMessage','{"questions":[1]}',{{now+750}},null,3)""");
        Check(r.Poll()!.Chats.Single().Question!=null,"structured async questions");
        Run(h,"UPDATE thread_turns SET status='interrupted'");
        Check(r.Poll()!.Chats.Single().Phase==Phase.Stopped,"SQLite interrupted");
        Run(h,"UPDATE thread_turns SET status='failed'");
        Check(r.Poll()!.Chats.Single().Phase==Phase.Failed,"SQLite failed");
        // Keep the state DB unchanged while history receives a late reply or a new turn.
        long old=now-300000;
        Run(a,"DELETE FROM active_chat_turns");
        Run(s,$"UPDATE threads SET updated_at_ms={old} WHERE id='{Id(1)}'");
        Run(h,$"UPDATE thread_turns SET status='completed',started_at={old/1000-30},completed_at={old/1000} WHERE turn_id='a';UPDATE thread_items SET created_at_ms={old}");
        using var aged=new CodexReader(path,old-60000);
        expect(aged.Poll()!.Chats.Single().Question!=null&&aged.Poll(true)!.Inspected==0,
            "stable completed history still uses the cache");
        Run(h,$$"""INSERT INTO thread_items VALUES ('{{Id(1)}}','a','late','userMessage','{"content":[{"text":"<send_user_message_question_reply>ok</send_user_message_question_reply>"}]}',{{now}},null,4)""");
        var replied=aged.Poll()!.Chats.Single();
        expect(replied.Question==null&&replied.LastReply==now,"history-only reply invalidates a cached question");
        Run(h,$"INSERT INTO thread_turns VALUES ('{Id(1)}','new','inProgress',{now/1000},null,5,null)");
        expect(aged.Poll()!.Chats.Single().Turn=="new","new history turn replaces cached turn before state publication");
        Run(s,$"UPDATE threads SET updated_at_ms={now} WHERE id='{Id(1)}'");
        Run(h,$$"""
            INSERT INTO thread_items VALUES ('{{Id(1)}}','new','ask','agentMessage','{"questions":[1]}',{{now}},null,6),
            ('{{Id(1)}}','new','plain','userMessage','{"content":[{"text":"explain send_user_message_question_reply please"}]}',{{now+1}},null,7);
            """);
        var ordinary=aged.Poll()!.Chats.Single();
        expect(ordinary.Question!=null&&ordinary.LastReply==0,"mentioning the reply marker in prose does not answer a question");
    }
    private static void Render()
    {
        Showcase();
        var t=Model();t.Apply(Snap(Enumerable.Range(0,9).Select(i=>TaskAt(i))));
        t.AddWindows(new("w",Signal.Approval,now,[Id(8)]));
        var s=Skin.From(t.Options);var v=new Views(t,s);
        var drawer=v.Drawer(false,900);
        int clicks=0;v.Open=_=>clicks++;
        var row=v.Running(t.Running[0]);row.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        Check(clicks==1,"WPF button routes to chat");
        var mock=Skin.Line(Skin.Gap(drawer,12,12,12,12),Skin.Gap(v.Drawer(true,900),12,12,12,12));
        SaveImage(mock,"drawer.png");
        t.Apply(Snap(Enumerable.Range(0,9).Select(i=>TaskAt(i,i<3?Phase.Completed:Phase.Running))));
        var cards=Skin.Stack(t.Visible.Select(c=>(UIElement)Skin.Gap(v.Toast(c.Event),12,6,12,6)).ToArray());
        SaveImage(Skin.Line(Skin.Gap(v.Drawer(false,900),12,12,12,12),cards,Skin.Gap(v.Handle(),12,12,12,12)),"cards.png");
        SaveImage(Skin.Gap(new Views(t,new(SkinKind.Carbon)).Drawer(false,900),12,12,12,12),"dark.png");
        Check(File.Exists(Path.Combine(Dir,"cards.png")),"light, dark, folded, expanded and stacked WPF views");
        var sample=Model();
        sample.Options.Pinned=false;
        var live=TaskAt(4) with{Name="为新用户编写快速入门文档"};
        var finished=new[]{TaskAt(0,Phase.Completed,false),TaskAt(1,Phase.Completed,false)};
        sample.Apply(Snap([live,..finished,TaskAt(3,Phase.Completed,true)]));
        var mixed=new Views(sample,s);
        var both=mixed.Drawer(false,800);
        SaveImage(Skin.Gap(both,12,12,12,12),"hover-mixed.png");
        var results=Nodes<Button>(both).Where(b=>b.Tag is Notice).ToArray();
        Check(results.Length==2&&((Notice)results[0].Tag).ChatId==Id(1),"unread rows ordered latest first with read results excluded");
        var run=Nodes<Button>(both).Single(b=>b.Tag is string);
        double Y(Button b)=>b.TransformToAncestor(both).Transform(new Point()).Y;
        Check(Y(run)<Y(results[0])&&Y(results[0])<Y(results[1]),"one running row above separate completion rows");
        string? target=null;
        mixed.Inspect=n=>target=n.ChatId;
        results[1].RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        Check(target==Id(0)&&sample.Unread.Count==2,"completed row opens the correct chat without marking it read");
        var limited=Model();
        limited.Apply(Snap(Enumerable.Range(0,35).Select(i=>TaskAt(i,i<12?Phase.Running:Phase.Completed,false))));
        var many=new Views(limited,s).Drawer(true,420);
        SaveImage(Skin.Gap(many,12,12,12,12),"hover-many.png");
        var scrollers=Nodes<ScrollViewer>(many).ToArray();
        Check(many.ActualHeight<=420&&scrollers.Length==2&&scrollers.All(x=>x.ScrollableHeight>0&&x.ViewportHeight>=49),"both sections remain visible and independently scrollable on short screens");
        sample.Apply(Snap(finished));
        var only=mixed.Handle();
        SaveImage(Skin.Line(Skin.Gap(only,12,12,12,12),Skin.Gap(mixed.Drawer(false,800),12,12,12,12)),"hover-unread.png");
        Check(Nodes<TextBlock>(only).Single().Text=="2","unread-only handle has just the green count");
        var waiting=Model();
        // Opened ticks the live clock. Start this fixture's dwell timer here,
        // independent of the time spent rendering previous examples.
        waiting.Apply(Snap(Enumerable.Range(0,5).Select(i=>TaskAt(i)),Clock.Now));
        waiting.Apply(Snap(Enumerable.Range(0,5).Select(i=>TaskAt(i,Phase.Completed,false)),Clock.Now));
        var queued=waiting.Waiting[0];
        waiting.Opened(queued);
        Check(waiting.Waiting.Count==1&&waiting.Waiting.All(n=>n.Key!=queued.Key)&&waiting.Unread.Count==5,"opening a queued result cancels only its pending toast");
    }
    private static void SaveImage(FrameworkElement ui,string file)
    {
        var root=new Border{Background=Skin.ColorOf("#CDD8F1"),Child=ui};
        root.Measure(new Size(1500,1400));var size=root.DesiredSize;
        root.Arrange(new Rect(size));root.UpdateLayout();
        var bitmap=new RenderTargetBitmap((int)Math.Ceiling(size.Width*1.5),(int)Math.Ceiling(size.Height*1.5),144,144,PixelFormats.Pbgra32);
        bitmap.Render(root);
        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream=File.Create(Path.Combine(Dir,file));enc.Save(stream);
    }
    [DllImport("user32.dll")]static extern nint GetForegroundWindow();
    [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(nint hwnd,out uint id);
    private static IEnumerable<T> Nodes<T>(DependencyObject root) where T:DependencyObject
    {
        if(root is T current)yield return current;
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(root);i++)
            foreach(var x in Nodes<T>(VisualTreeHelper.GetChild(root,i)))yield return x;
    }
    private static int RequestWindow()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var t=Model(); t.Options.Pinned=false;t.Options.Left=true;
        t.Options.Position=AwayFromPointer(t.Options);
        using var overlay=new Overlay(t,Skin.From(t.Options));
        void Pump(int ms=440)
        {
            var frame=new DispatcherFrame();var delay=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(ms)};
            delay.Tick+=(_,_)=>{delay.Stop();frame.Continue=false;};delay.Start();
            Dispatcher.PushFrame(frame);
        }
        Window Panel()=>app.Windows.Cast<Window>().Single(w=>w.IsVisible&&w.Title=="ALsTaskPulse");
        var batch=Enumerable.Range(0,3).Select(i=>TaskAt(i)).ToList();
        t.Apply(Snap(batch));overlay.Refresh();Pump();
        var dock=Nodes<DockSurface>(Panel()).Single();
        var start=dock.Outline.Height;
        Console.WriteLine($"Handle {dock.Outline.Width} x {start}");
        t.AddWindows(new("win:isolated",Signal.Approval,Clock.Now,[batch[0].Id]));
        overlay.Refresh();Pump();
        var panel=Panel();
        double withRequest=dock.Outline.Height;
        SaveImageClone(panel,"approval-from-edge.png");
        var row=Nodes<TextBlock>(panel).Single(n=>n.Text=="等待授权");
        Rect area=row.TransformToAncestor(panel).TransformBounds(new Rect(row.RenderSize));
        Console.WriteLine($"Drawer {dock.Outline}; label {area}");
        bool fits=dock.Outline.Contains(area)&&area.Height>0&&withRequest>=start+120;
        t.Apply(Snap([batch[0] with{Phase=Phase.Stopped},batch[1],batch[2]]));
        overlay.Refresh();Pump();
        bool shrunk=overlay.PanelMode=="handle"&&Math.Abs(dock.Outline.Height-start)<1;
        Console.WriteLine($"Approval label fully visible = {fits}, back to handle = {shrunk}");
        overlay.Reveal();Pump();
        bool hover=dock.Outline.Height>start+60&&Math.Abs(withRequest-dock.Outline.Height-TaskRows.Pitch)<2;
        Console.WriteLine($"Hover drawer height = {dock.Outline.Height}, rows visible = {hover}");
        return fits&&shrunk&&hover?0:1;
    }
    private static void TestWindows()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        DrawerRightClicks(app);
        var t=Model();var one=TaskAt(1);t.Options.Left=true;
        t.Options.Position=AwayFromPointer(t.Options);
        using var overlay=new Overlay(t,Skin.From(t.Options));
        void Pump(int ms=400)
        {
            var frame=new DispatcherFrame();var delay=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(ms)};
            delay.Tick+=(_,_)=>{delay.Stop();frame.Continue=false;};delay.Start();
            Dispatcher.PushFrame(frame);
        }
        t.Apply(Snap([]));overlay.Refresh(true);Pump(100);
        Check(!overlay.PanelVisible,"idle starts hidden");
        nint fg=GetForegroundWindow();
        t.Apply(Snap([one]));overlay.Refresh();Pump();
        Check(overlay.PanelVisible&&overlay.PanelMode=="drawer","running task shows actual window");
        nint after=GetForegroundWindow();
        if(after!=fg)
        {
            GetWindowThreadProcessId(fg,out var from);
            GetWindowThreadProcessId(after,out var to);
            Console.WriteLine($"Foreground process {from} -> {to}, test host {Environment.ProcessId}");
        }
        Check(after==fg,"overlay preserves foreground");
        overlay.SwitchPin();overlay.Poll(Clock.Now+2000);Pump();
        Check(overlay.PanelMode=="handle","automatic edge handle");
        overlay.Reveal();Pump();Check(overlay.PanelMode=="drawer","hover reveal");
        overlay.Poll(Clock.Now+2000);Pump();
        t.Apply(Snap([TaskAt(1,Phase.Completed,false)]));overlay.Refresh();Pump();
        Console.WriteLine($"Last completion: mode {overlay.PanelMode}, over {Panel().IsMouseOver}, toasts {overlay.ToastCount}, unread {t.Unread.Count}");
        Check(overlay.ToastCount==1&&overlay.PanelMode=="handle"&&t.ResultsOnly,"last completion leaves a badge next to its toast");
        t.Tick(Clock.Now+9000);overlay.Refresh();Pump();
        Check(overlay.ToastCount==0&&overlay.PanelVisible&&t.Unread.Count==1&&Nodes<DockSurface>(Panel()).Single().Outline.Height==40,"badge remains after last toast times out");
        void HoverBadge()
        {
            var handle=Nodes<Border>(Panel()).First(x=>x.ToolTip is string tip&&tip.Contains("悬停查看"));
            handle.RaiseEvent(new System.Windows.Input.MouseEventArgs(System.Windows.Input.Mouse.PrimaryDevice,Environment.TickCount)
                {RoutedEvent=UIElement.MouseEnterEvent});
            Pump();
        }
        HoverBadge();
        Check(overlay.PanelMode=="drawer"&&Nodes<TextBlock>(Panel()).Any(x=>x.Text.Contains("已完成"))&&
            Nodes<Button>(Panel()).Any(b=>b.Tag is Notice),"hover unread-only badge directly reveals completed task");
        t.Apply(Snap([TaskAt(1,Phase.Completed,true)]));overlay.Refresh();Pump();
        Check(!overlay.PanelVisible&&!t.ResultsOnly,"last read receipt removes panel and badge");
        t.Options.Pinned=true;
        t.Apply(Snap([TaskAt(1,Phase.Completed,false)]));overlay.Refresh();Pump();
        Check(overlay.PanelMode=="handle"&&t.Options.Pinned,"unread-only collapses even when running tasks are pinned");
        HoverBadge();
        Check(overlay.PanelMode=="drawer"&&t.Options.Pinned,"pinned preference does not block unread hover");
        overlay.Poll(Clock.Now+2000);Pump();
        t.Apply(Snap([TaskAt(1,Phase.Completed,false),TaskAt(2)]));overlay.Refresh();Pump();
        Check(overlay.PanelMode=="drawer"&&Nodes<TextBlock>(Panel()).Any(x=>x.Text.Contains("进行中"))&&
            Nodes<Button>(Panel()).Any(b=>b.Tag is Notice)&&Nodes<Button>(Panel()).Any(b=>b.Tag is string),"new running task restores fixed mode with unread below");
        t.Options.Pinned=false;
        t.Apply(Snap([one]));t.AddWindows(new("w",Signal.Approval,now,[one.Id]));overlay.Refresh();Pump();
        Check(overlay.PanelVisible&&overlay.PanelMode=="drawer","persistent orange auto-opens");
        t.Apply(Snap([TaskAt(1,Phase.Stopped)]));overlay.Refresh();Pump();
        Check(!overlay.PanelVisible&&overlay.ToastCount==0,"stop request and hide");
        t.Options.Pinned=true;
        var eight=Enumerable.Range(0,8).Select(i=>TaskAt(i)).ToList();
        t.Apply(Snap(eight));overlay.Refresh(true);Pump();
        Window Panel()=>app.Windows.Cast<Window>().Single(w=>w.IsVisible&&w.Title=="ALsTaskPulse"&&w is Flyout { Kind:"drawer" or "handle" });
        Button Btn(Window w,string caption)=>Nodes<Button>(w).First(b=>Nodes<TextBlock>(b).Any(x=>x.Text.Contains(caption)));
        void Click(Button b){b.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));Pump(90);}
        Check(Nodes<Button>(Panel()).Count(b=>b.Tag is string)==4,"eight tasks folded to four rows");
        Click(Btn(Panel(),"展开其余 4 项"));
        Check(Nodes<Button>(Panel()).Count(b=>b.Tag is string)==8,"expand all tasks");
        t.Move(Id(5),Id(1));overlay.Refresh();Pump(90);Click(Btn(Panel(),"收起列表"));
        Check(Nodes<Button>(Panel()).Where(b=>b.Tag is string).ElementAt(1).Tag.ToString()==Id(5),"reordered item retained after fold");
        int applied=0;
        var d=new Dialogs(t,new()){Apply=()=>{applied++;overlay.Theme(Skin.From(t.Options));}};
        Window Dialog()=>app.Windows.Cast<Window>().Single(w=>w.IsVisible&&w.Title.Contains(" · ALsTaskPulse"));
        d.Settings();Pump(160);
        var win=Dialog();
        SaveImageClone(win,"settings.png");
        Nodes<Slider>(win).ElementAt(1).Value=6;Click(Btn(win,"保存设置"));
        Check(t.Options.Rows==6&&applied==1&&Btn(Panel(),"展开其余 2 项")!=null,"settings save and change row limit");
        RightClick(Nodes<Views.LiveRow>(Panel()).First());
        Check(overlay.PanelMode=="handle"&&t.Options.Pinned&&t.Running.Count==8&&
            !app.Windows.Cast<Window>().Any(w=>w.IsVisible&&w.Title.Contains(" · ALsTaskPulse")),
            "right-click on a running task retracts the drawer without changing pinning or tasks");
        Pump(640);overlay.Poll(Clock.Now);overlay.Reveal();Pump(640);
        Check(overlay.PanelMode=="drawer"&&t.Options.Pinned,"hover after manual collapse restores the pinned panel");
        var finish=eight.Select((c,i)=>i<5?c with{Phase=Phase.Completed,End=now+i,Read=false}:c).ToArray();
        t.Apply(Snap(finish,Clock.Now));overlay.Refresh();Pump();
        Check(overlay.ToastCount==3&&t.Waiting.Count==2,"three independent windows and two waiting");
        var second=t.Visible[1].Event;
        t.Opened(second);overlay.Refresh();Pump();
        Check(overlay.ToastCount==3&&t.Waiting.Count==1&&t.Unread.Count==5,"click middle and refill while receipts pending");
        d.List();Pump(120);
        Check(Nodes<TextBlock>(Dialog()).Any(x=>x.Text.Contains("已完成 · 未读  5")),"unread list via tray dialog");
        d.Close();Pump(60);
        RightClick(Nodes<Views.CompletedRow>(Panel()).Single(b=>b.Tag is Notice n&&n.Key==finish[4].Key));Pump();
        Check(overlay.PanelMode=="drawer"&&!t.Unread.ContainsKey(finish[4].Id)&&t.Unread.Count==4&&t.Waiting.Count==0&&overlay.ToastCount==3,
            "right-click on an unread list row cancels its queued notification only");
        t.Apply(Snap([]));overlay.Refresh();Pump();
        Check(!overlay.PanelVisible&&overlay.ToastCount==0,"no visible overlay after all results read");
        using(var proc=Process.GetCurrentProcess())
        {
            var start=proc.TotalProcessorTime;
            var sample=Stopwatch.StartNew();
            for(int i=0;i<25;i++){overlay.Poll(Clock.Now);Pump(100);}
            proc.Refresh();
            var seconds=(proc.TotalProcessorTime-start).TotalSeconds;
            Console.WriteLine($"Test host, hidden overlay, {sample.Elapsed.TotalSeconds:0.00}s, CPU {seconds*100/sample.Elapsed.TotalSeconds/Environment.ProcessorCount:0.000}% Working set {proc.WorkingSet64/1048576d:0.0} MiB");
        }
        Console.WriteLine("Total "+passed);
    }
    static void SaveImageClone(Window win,string filename)
    {
        var target=new RenderTargetBitmap((int)Math.Ceiling(win.ActualWidth),(int)Math.Ceiling(win.ActualHeight),96,96,PixelFormats.Pbgra32);
        target.Render(win);
        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(target));
        using var stream=File.Create(Path.Combine(Dir,filename));enc.Save(stream);
    }
}
