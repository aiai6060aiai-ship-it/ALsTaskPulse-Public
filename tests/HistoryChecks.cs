// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using Microsoft.Data.Sqlite;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;

internal static partial class Program
{
    // Read-only opt-in. Report counts, never the real names, IDs or paths.
    private static void AuditHistory()
    {
        var watch=Stopwatch.StartNew();
        var entries=CodexReader.ReadHistory(CodexReader.Home);
        Console.WriteLine($"Read {entries.Count} desktop chats in {watch.ElapsedMilliseconds} ms");
        using var db=new SqliteConnection(new SqliteConnectionStringBuilder{
            DataSource=Path.Combine(CodexReader.Home,"state_5.sqlite"),Mode=SqliteOpenMode.ReadOnly,Pooling=false
        }.ToString());
        db.Open();
        using var cmd=db.CreateCommand();
        cmd.CommandText="""
            SELECT id,archived,attached_thread_parent_id,thread_source,source,originator FROM threads
            """;
        using var rows=cmd.ExecuteReader();
        var ids=new System.Collections.Generic.HashSet<string>();
        while(rows.Read())
        {
            if(rows.GetBoolean(1)||!rows.IsDBNull(2)||!rows.IsDBNull(3)&&rows.GetString(3) is not ("user" or "chatgpt_handoff")||
                rows.GetString(4)!="vscode"||rows.IsDBNull(5)||rows.GetString(5) is not ("Codex Desktop" or "codex_work_desktop"))continue;
            ids.Add(rows.GetString(0));
        }
        Check(entries.Count==ids.Count&&ids.SetEquals(entries.Select(c=>c.Id)),"history matches all non-archived local desktop chat IDs once");
        Check(entries.All(c=>WindowsServices.ThreadUri(c.Id).AbsoluteUri=="codex://threads/"+c.Id),"each row has a public Codex deep link");
        Check(entries.SequenceEqual(entries.OrderByDescending(c=>c.Updated)),"latest activity first across all local projects");
        var groups=entries.GroupBy(c=>c.Project).ToArray();
        Console.WriteLine($"Project groups {groups.Length}, unassigned {entries.Count(c=>c.Project.Key=="")}, "+
            $"shared names {groups.GroupBy(g=>g.Key.Name,StringComparer.OrdinalIgnoreCase).Count(g=>g.Count()>1)}");
        Check(groups.Select(g=>g.Key.Key).Distinct(StringComparer.OrdinalIgnoreCase).Count()==groups.Length&&
            groups.All(g=>!string.IsNullOrWhiteSpace(g.Key.Name))&&groups.Sum(g=>g.Count())==entries.Count,
            "each public chat belongs to one named project group or the unassigned group");
    }
    private static void HistoryChecks()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        // The test invokes buttons outside Application.Run. Await continuations
        // must use the same dispatcher as a real click in the app.
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(app.Dispatcher));
        var path=Directory.CreateDirectory(Path.Combine(Dir,Guid.NewGuid().ToString("N"))).FullName;
        var file=Path.Combine(path,"state_5.sqlite");
        using var db=new SqliteConnection($"Data Source={file};Pooling=False");
        db.Open();
        void Run(string sql)
        {
            using var command=db.CreateCommand();command.CommandText=sql;command.ExecuteNonQuery();
        }
        long at=new DateTimeOffset(DateTime.Today.AddHours(15).AddMinutes(36)).ToUnixTimeMilliseconds();
        const long minute=60000,day=1440*minute;
        Run($"""
            CREATE TABLE threads(id TEXT PRIMARY KEY,name,title,cwd,updated_at_ms,recency_at_ms,created_at_ms,
              archived DEFAULT 0,attached_thread_parent_id,source DEFAULT 'vscode',originator DEFAULT 'Codex Desktop',
              thread_source DEFAULT 'user',rollout_path);
            INSERT INTO threads(id,name,title,cwd,updated_at_ms,recency_at_ms,created_at_ms,rollout_path) VALUES
              ('{Id(1)}','优化任务筛选体验','旧标题','D:\项目\ALsTaskPulse\',{at-50*minute},{at},0,'rollout-2024-01-01-{Id(1)}_{Id(90)}.jsonl.zst'),
              ('{Id(2)}','整理春季阅读推荐书单','','D:\项目\周末书单',{at-38*minute},0,0,null),
              ('{Id(3)}','验证离线缓存与自动重试','','D:\项目\DemoLab',{at-94*minute},0,0,null),
              ('{Id(4)}','更新导航图标','','D:\项目\DemoBoard',{at-247*minute},0,0,null),
              ('{Id(5)}','调整读书会邀请函排版','','D:\项目\周末书单',{at-day+120*minute},0,0,null),
              ('{Id(6)}','更新导航图标','','D:\项目\ALsTaskPulse',{at-day+16*minute},0,0,null),
              ('{Id(7)}','  ','确认发布计划'||char(10)||'第二行','D:\项目\团队日历',{at-day-112*minute},0,0,null),
              ('{Id(8)}','整理读书会活动笔记','','D:\项目\DemoNotes',null,null,{at-2*day},null),
              ('{Id(9)}',null,'# AGENTS.md instructions',null,0,0,0,null);
            UPDATE threads SET originator='codex_work_desktop',thread_source='chatgpt_handoff' WHERE id='{Id(8)}';
            INSERT INTO threads(id,archived,attached_thread_parent_id,source,thread_source,originator) VALUES
              ('{Id(10)}',1,null,'vscode','user','Codex Desktop'),
              ('{Id(11)}',0,'parent','vscode','user','Codex Desktop'),
              ('{Id(12)}',0,null,'vscode','subagent','Codex Desktop'),
              ('{Id(13)}',0,null,'cli','user','Codex Desktop'),
              ('{Id(14)}',0,null,'vscode','user','other'),
              ('invalid',0,null,'vscode','user','Codex Desktop');
            WITH RECURSIVE series(i) AS (VALUES(100) UNION ALL SELECT i+1 FROM series WHERE i<1099)
            INSERT INTO threads(id,name,cwd,updated_at_ms)
              SELECT printf('00000000-0000-7000-8000-%012d',i),'第 '||i||' 期排版','D:\资料\往期归档',{at-3*day}-i FROM series;
            """);
        var test=CodexReader.ReadHistory(path);
        Check(test.Count==1009&&test.Take(9).Select(t=>t.Id).SequenceEqual(
            Enumerable.Range(1,8).Select(Id).Append(Id(100))),"all desktop threads by activity, no archive, children, agents, CLI or bad UUIDs");
        Check(test[0]==new HistoryChat(Id(1),"优化任务筛选体验",new(@"path:D:\项目\ALsTaskPulse","ALsTaskPulse",@"D:\项目\ALsTaskPulse"),at)&&test[7].Updated==at-2*day,
            "name and project, public thread ID after rollover, recency and creation fallbacks");
        Check(test[6].Name=="确认发布计划"&&test[^1].Name=="未命名聊天"&&test[^1].Project.Name=="未关联项目",
            "no instructions or multiline text in unnamed chats");
        var model=Model();
        model.Options.Pinned=false;model.Options.Palette=SkinKind.WingedAce;
        model.Options.Animation=MotionPreset.Ripple;model.Options.SetRate(.8);
        model.Options.Letters=18;
        model.Apply(Snap(StudioTasks().Where(t=>t.Phase==Phase.Running).Select(t=>t with{Question=null})));
        HistoryHeaders(model);
        var before=JsonSerializer.Serialize(model.Log);
        var original=Environment.GetEnvironmentVariable("CODEX_HOME");
        Environment.SetEnvironmentVariable("CODEX_HOME",path);
        var jump=new TaskCompletionSource<bool>();
        string? opened=null;int calls=0;
        var store=new Store(path);
        var marks=HistoryMarks.Load(store);
        var dialogs=new Dialogs(model,new()){Marks=marks,Open=id=>{opened=id;calls++;return jump.Task;}};
        static void Wait(Func<bool> ready)
        {
            var timer=Stopwatch.StartNew();
            while(!ready()&&timer.ElapsedMilliseconds<4000)StepLoop(25);
            if(!ready())throw new TimeoutException("History did not settle");
        }
        Window History()=>app.Windows.Cast<Window>().Single(w=>w.Title=="历史聊天记录 · ALsTaskPulse");
        Button[] Entries()=>Nodes<Button>(History()).Where(b=>b.Tag is HistoryChat).ToArray();
        static void Click(Button b)=>b.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        try
        {
            using var overlay=new Overlay(model,Skin.From(model.Options)){ShowHistory=dialogs.History};
            overlay.Refresh();overlay.Reveal();StepLoop(720);
            var flyout=app.Windows.OfType<Flyout>().Single(w=>w.Kind=="drawer");
            InvokeButton(flyout,"历史聊天记录");
            var window=History();
            dialogs.History();
            Wait(()=>Entries().Length>0);
            StepLoop(280);
            Check(window==History()&&window.ActualHeight<=SystemParameters.WorkArea.Height&&Entries().Length<20,
                "header opens one bounded, virtualized history window even after repeated clicks");
            var search=Nodes<TextBox>(window).Single();
            var scroll=Nodes<SmoothScroll>(window).Single();
            SaveImageClone(window,"history.png");
            scroll.ScrollToBottom();StepLoop(120);
            Check(scroll.VerticalOffset>0&&Entries().Last().Tag is HistoryChat {Name:"未命名聊天"},
                "last historical thread is reachable without activating any rows");
            search.Text="  alstaskPULSE ";StepLoop(220);
            Check(Entries().Length==2&&scroll.VerticalOffset==0&&Entries().First().Tag is HistoryChat {Name:"优化任务筛选体验"},
                "case-insensitive project search resets the scrolled viewport");
            search.Text="无此聊天";StepLoop(65);
            Check(Entries().Length==0&&Nodes<TextBlock>(window).Any(t=>t.Text.Contains("没有匹配")),"empty search results");
            InvokeButton(window,"清空搜索");StepLoop(160);
            Check(search.Text==""&&Entries().Length>2&&calls==0,"clear and browse never open a thread");
            void Pick(string name)
            {
                InvokeButton(window,"项目筛选");
                InvokeButton(window,name);
                StepLoop(190);
            }
            string Selection()=>AutomationProperties.GetItemStatus(NamedButton(window,"项目筛选"));
            string[] VisibleIds()=>Entries().Select(b=>((HistoryChat)b.Tag).Id).ToArray();
            InvokeButton(window,"项目筛选");StepLoop(155);
            var find=Nodes<TextBox>(window).Single(b=>AutomationProperties.GetName(b)=="搜索项目");
            SaveImageClone(window,"history-projects.png");
            Check(NamedButton(window,"全部项目").IsVisible&&NamedButton(window,"周末书单").IsVisible&&
                Nodes<TextBlock>(NamedButton(window,"周末书单")).Any(b=>b.Text=="2"),"dropdown includes all projects and exact counts");
            find.Text="没有此项目";StepLoop(50);
            Check(Nodes<TextBlock>(window).Any(b=>b.IsVisible&&b.Text=="没有匹配的项目")&&
                !NamedButton(window,"周末书单").IsVisible,"project search with no matches");
            find.Text="TASKP";StepLoop(60);
            Check(NamedButton(window,"ALsTaskPulse").IsVisible&&!NamedButton(window,"周末书单").IsVisible,"picker search is independent of the chat query");
            InvokeButton(window,"ALsTaskPulse");StepLoop(210);
            Check(Selection()=="ALsTaskPulse"&&VisibleIds().SequenceEqual([Id(1),Id(6)])&&search.Text==""&&calls==0,
                "select project to display only that project's threads in activity order");
            SaveImageClone(window,"history-filtered.png");
            search.Text="导航图标";StepLoop(140);
            Check(VisibleIds().SequenceEqual([Id(6)]),"title search is scoped to selected project");
            Pick("DemoBoard");
            Check(search.Text=="导航图标"&&VisibleIds().SequenceEqual([Id(4)]),"switching projects with identical titles preserves the query");
            Pick("周末书单");
            Check(Entries().Length==0&&Selection()=="周末书单","a project with no title matches does not leak other projects");
            InvokeButton(window,"清空搜索");StepLoop(140);
            Check(VisibleIds().SequenceEqual([Id(2),Id(5)]),"clearing search keeps the active project");
            InvokeButton(window,"刷新聊天记录");Wait(()=>NamedButton(window,"刷新聊天记录").IsEnabled);
            Check(Selection()=="周末书单"&&VisibleIds().SequenceEqual([Id(2),Id(5)]),"refresh preserves the project");
            Pick("未关联项目");
            Check(VisibleIds().SequenceEqual([Id(9)]),"chats without a project remain reachable");
            Pick("全部项目");StepLoop(140);
            var projectLink=Nodes<Button>(window).First(b=>AutomationProperties.GetName(b)=="只看此项目，周末书单");
            Click(projectLink);StepLoop(190);
            Check(VisibleIds().SequenceEqual([Id(2),Id(5)])&&calls==0,"clicking the project under a title filters without launching the chat");
            Pick("往期归档");scroll.ScrollToBottom();StepLoop(140);
            Check(scroll.VerticalOffset>0&&Entries().Length<20,"large project remains scrollable and virtualized");
            Pick("全部项目");
            Check(Selection()=="全部项目"&&scroll.VerticalOffset==0&&VisibleIds()[0]==Id(1),"all projects resets the viewport to the latest chat");

            InvokeButton(window,"只看收藏");StepLoop(80);
            Check(Entries().Length==0&&Nodes<TextBlock>(window).Any(t=>t.Text.Contains("星标")),"a first-time user can discover how to favorite");
            InvokeButton(window,"只看收藏");StepLoop(150);
            InvokeButton(window,"收藏聊天，优化任务筛选体验，ALsTaskPulse");
            InvokeButton(window,"收藏聊天，整理春季阅读推荐书单，周末书单");
            InvokeButton(window,"收藏聊天，更新导航图标，ALsTaskPulse");
            StepLoop(180);
            Check(calls==0&&marks.Favorites.SetEquals([Id(1),Id(2),Id(6)])&&VisibleIds()[0]==Id(1),
                "stars toggle only the intended chat, without navigation or resorting the full list");
            SaveImageClone(window,"history-stars.png");
            InvokeButton(window,"只看收藏");StepLoop(250);
            Check(VisibleIds().SequenceEqual([Id(1),Id(2),Id(6)])&&
                  AutomationProperties.GetItemStatus(NamedButton(window,"只看收藏"))=="已开启","favorites only in recent order");
            SaveImageClone(window,"history-favorites.png");
            search.Text="更新导航";StepLoop(130);
            Check(VisibleIds().SequenceEqual([Id(6)]),"a same-title sibling is not returned by a favorite search");
            Pick("DemoBoard");Check(Entries().Length==0,"favorites respect project membership");
            Pick("ALsTaskPulse");
            InvokeButton(window,"刷新聊天记录");Wait(()=>NamedButton(window,"刷新聊天记录").IsEnabled);
            Check(VisibleIds().SequenceEqual([Id(6)])&&search.Text=="更新导航"&&Selection()=="ALsTaskPulse",
                "reload retains query, favorite scope and project");
            InvokeButton(window,"取消收藏，更新导航图标，ALsTaskPulse");StepLoop(120);
            Check(Entries().Length==0&&!marks.Favorites.Contains(Id(6))&&calls==0,"unstar removes the item immediately from favorites");
            InvokeButton(window,"清空搜索");InvokeButton(window,"只看收藏");
            InvokeButton(window,"项目筛选");StepLoop(120);
            string[] Pins()=>Nodes<Button>(window).Select(AutomationProperties.GetName)
                .Where(n=>n.StartsWith("置顶项目，")||n.StartsWith("取消置顶，")).ToArray();
            var projectSearch=Nodes<TextBox>(window).Single(b=>AutomationProperties.GetName(b)=="搜索项目");
            projectSearch.Text="NOTES";StepLoop(100);
            InvokeButton(window,"置顶项目，DemoNotes");StepLoop(110);
            Check(Pins()[0]=="取消置顶，DemoNotes"&&Selection()=="ALsTaskPulse"&&projectSearch.Text=="NOTES"&&
                !NamedButton(window,"周末书单").IsVisible,"pinning from search does not select or reset the query");
            InvokeButton(window,"清空项目搜索");InvokeButton(window,"置顶项目，周末书单");StepLoop(200);
            Check(Pins().Take(3).SequenceEqual(["取消置顶，周末书单","取消置顶，DemoNotes","置顶项目，ALsTaskPulse"])&&
                  !Pins().Any(n=>n.Contains("未关联项目")),"pinned projects first, each group ordered by recency");
            SaveImageClone(window,"history-pins.png");
            InvokeButton(window,"取消置顶，周末书单");StepLoop(90);
            Check(Pins()[0]=="取消置顶，DemoNotes"&&Pins()[1]=="置顶项目，ALsTaskPulse"&&calls==0,
                "unpin restores normal project ranking without opening a chat");
            InvokeButton(window,"全部项目");StepLoop(110);
            store.Flush();
            var restored=HistoryMarks.Load(new Store(path));
            var saved=File.ReadAllText(Path.Combine(path,"history-marks.json"));
            Check(restored.Favorites.SetEquals([Id(1),Id(2)])&&restored.PinnedProjects.SetEquals([@"PATH:d:\项目\demonotes"])&&
                !saved.Contains("优化任务")&&!saved.Contains("导航图标")&&before==JsonSerializer.Serialize(model.Log),
                "marks survive a new store with case-insensitive keys and no chat text or tracking edits");
            scroll.ScrollToBottom();StepLoop(150);
            InvokeButton(window,"收藏聊天，未命名聊天，未关联项目");
            Check(scroll.VerticalOffset>0&&marks.Favorites.Contains(Id(9)),"starring in a long list keeps the viewport");
            scroll.ScrollToTop();StepLoop(170);
            Check(NamedButton(window,"取消收藏，整理春季阅读推荐书单，周末书单").IsVisible,
                "virtualized stars restore after scrolling off-screen");

            Run($"""
                UPDATE threads SET cwd='E:\备份\周末书单' WHERE id='{Id(5)}';
                UPDATE threads SET cwd='\\?\D:\项目\ALsTaskPulse\' WHERE id='{Id(6)}';
                """);
            InvokeButton(window,"刷新聊天记录");Wait(()=>NamedButton(window,"刷新聊天记录").IsEnabled);
            Pick(@"周末书单 · E:\备份");
            Check(VisibleIds().SequenceEqual([Id(5)]),"same-name projects in two folders remain separate");
            InvokeButton(window,"项目筛选");InvokeButton(window,@"置顶项目，周末书单 · E:\备份");
            Check(Pins().Contains(@"取消置顶，周末书单 · E:\备份")&&Pins().Contains(@"置顶项目，周末书单 · D:\项目"),
                "pins use stable folder identities, not duplicate project names");
            InvokeButton(window,@"周末书单 · E:\备份");
            Run($"UPDATE threads SET archived=1 WHERE id='{Id(5)}'");
            InvokeButton(window,"刷新聊天记录");Wait(()=>NamedButton(window,"刷新聊天记录").IsEnabled);
            Check(Selection()=="全部项目"&&Entries().Length>2,"a removed project falls back to all chats");
            InvokeButton(window,"项目筛选");
            Check(!Pins().Any(n=>n.Contains("备份"))&&Pins().Contains("置顶项目，周末书单"),
                "missing pinned projects stay hidden and do not repin a namesake");
            InvokeButton(window,"全部项目");
            Pick("ALsTaskPulse");
            Check(VisibleIds().SequenceEqual([Id(1),Id(6)]),"drive and extended Windows paths share one project");
            Pick("全部项目");
            search.Text="更新导航图标";StepLoop(220);
            Check(Entries().Length==2,"identical titles remain separate");
            SaveImageClone(window,"history-search.png");
            Click(Entries()[1]);Click(Entries()[1]);
            Check(opened==Id(6)&&calls==1,"one request for the selected public ID, including a pre-tracking chat");
            jump.SetResult(false);StepLoop(80);
            Check(window.IsVisible&&search.Text=="更新导航图标","a failed launch keeps the search and results");
            jump=new();Pick("ALsTaskPulse");search.Text="优化任务";StepLoop(180);Click(Entries().Single());
            jump.SetResult(true);StepLoop(100);
            Check(!window.IsVisible&&calls==2&&WindowsServices.ThreadUri(opened!).AbsoluteUri=="codex://threads/"+Id(1),
                "successful launch closes the history window and targets the parent chat");
            Check(before==JsonSerializer.Serialize(model.Log),"browsing and launching preserve tracking state");
            Run("UPDATE threads SET archived=1");
            dialogs.History();Wait(()=>Nodes<TextBlock>(History()).Any(t=>t.Text.Contains("暂无本机")));
            Check(Entries().Length==0,"reopening reads fresh state and handles empty history");
            Run("ALTER TABLE threads RENAME TO offline");
            InvokeButton(History(),"刷新聊天记录");
            Wait(()=>Nodes<TextBlock>(History()).Any(t=>t.Text.Contains("暂时无法读取")));
            Check(Entries().Length==0,"unavailable source shows a retryable error");
            Run($"ALTER TABLE offline RENAME TO threads;UPDATE threads SET archived=0 WHERE id='{Id(1)}'");
            InvokeButton(History(),"刷新聊天记录");Wait(()=>Entries().Length==1);
            Check(Entries()[0].Tag is HistoryChat {Name:"优化任务筛选体验"},"refresh recovers after read failure");
            InvokeButton(History(),"关闭");
            Run($"""
                ALTER TABLE threads ADD COLUMN project_id;
                CREATE TABLE projects(id,name);
                CREATE TABLE project_roots(project_id,path);
                INSERT INTO projects VALUES('one','项目甲'),('two','项目乙');
                INSERT INTO project_roots VALUES('one','D:\项目\ALsTaskPulse'),('one','E:\第二目录'),('two','D:\另一个');
                UPDATE threads SET archived=0 WHERE id IN ('{Id(2)}','{Id(3)}','{Id(4)}','{Id(5)}');
                UPDATE threads SET cwd='e:/第二目录/' WHERE id='{Id(2)}';
                UPDATE threads SET project_id='two' WHERE id='{Id(3)}';
                """);
            var metadata=Path.Combine(path,".codex-global-state.json");
            File.WriteAllText(metadata,$$$"""
                {"local-projects":{"legacy":{"rootPaths":["D:\\项目\\ALsTaskPulse"],"name":"项目甲"}},
                "thread-project-assignments":{"{{{Id(4)}}}":{"projectKind":"local","projectId":"legacy"},
                "{{{Id(3)}}}":{"projectKind":"local","projectId":"legacy"}},"projectless-thread-ids":["{{{Id(5)}}}"]}
                """);
            var assigned=CodexReader.ReadHistory(path);
            Check(assigned.Where(c=>c.Project.Name=="项目甲").Select(c=>c.Id).SequenceEqual([Id(1),Id(2),Id(4)])&&
                assigned[2].Project.Name=="项目乙"&&assigned[4].Project.Name=="未关联项目",
                "native project ID, multiple roots, older local assignments and explicitly unassigned chats");
            File.WriteAllText(metadata,"{");
            Check(CodexReader.ReadHistory(path).Count==5,"missing or incomplete optional project metadata never hides history");
        }
        finally{dialogs.Close();store.Flush();Environment.SetEnvironmentVariable("CODEX_HOME",original);}
    }

    private static void HistoryHeaders(Tracker model)
    {
        var sheet=new UniformGrid{Columns=3};
        foreach(var kind in SkinCatalog.All)
        {
            var view=new Views(model,new Skin(kind)).CreateDrawer();
            view.Update(false,800);
            var strip=new Border{Height=kind==SkinKind.RoyalSeal?74:58,ClipToBounds=true,Child=view.Root,Margin=new(5)};
            sheet.Children.Add(strip);
            strip.Measure(new Size(320,120));strip.Arrange(new Rect(strip.DesiredSize));strip.UpdateLayout();
            var tools=Nodes<Button>(view.Header).ToArray();
            double X(Button b)=>b.TranslatePoint(new(),view.Header).X;
            Check(tools.Length==3&&AutomationProperties.GetName(tools[0])=="历史聊天记录"&&
                tools.All(b=>b.ActualWidth>=29&&b.ActualHeight>=29)&&X(tools[0])+30<X(tools[1])&&
                X(tools[1])+30<X(tools[2])&&X(tools[2])+30<=Views.Width,$"{kind} history, pin and settings have separate targets");
        }
        SaveImage(sheet,"history-headers.png");
        SaveImage(Skin.Gap(new Views(model,new Skin(SkinKind.WingedAce)).Drawer(false,800),15,15,15,15),"history-drawer.png");
        var unread=Model();unread.Apply(Snap([TaskAt(4,Phase.Completed,false)]));
        var panel=new Views(unread,new Skin()).CreateDrawer();
        panel.Update(false,800);
        var actions=Nodes<Button>(panel.Header).ToArray();
        Check(actions[0].Visibility==Visibility.Visible&&actions[1].Visibility==Visibility.Collapsed&&
            actions[2].Visibility==Visibility.Visible,"unread-only header hides just the pin");
    }
}
