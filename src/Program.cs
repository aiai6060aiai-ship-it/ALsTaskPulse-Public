// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Threading;
using System.Drawing;
using Forms=System.Windows.Forms;

namespace ALsTaskPulse;

internal sealed class Pulse:Application
{
    private readonly Store store=new(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ALsTaskPulse"));
    private readonly CodexNotifications notifications=new();
    private readonly CodexReadSync readSync=new(CodexReader.Home);
    private readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromMilliseconds(100)};
    private readonly EventWaitHandle signal=new(false,EventResetMode.AutoReset,@"Local\ALsTaskPulse.Open");
    private readonly CancellationTokenSource cancel=new();
    private readonly Forms.NotifyIcon tray=new();
    private LicenseWindow? licenseWindow;
    private Tracker tracker=null!;
    private Dialogs dialogs=null!;
    private Overlay overlay=null!;
    private Settings config=null!;
    private string? startupWarning,syncWarning;
    private string source="正在连接 Codex";
    private int revision=-1;
    private (int Count,bool Failed,int Pixels)? trayState;
    private readonly HashSet<string> opening=[];
    private long check;
    private readonly long launched=Clock.Now;

    [STAThread]
    public static void Main(string[] args)
    {
        if(args.Contains("--licenses"))
        {
            new Application().Run(new LicenseWindow());
            return;
        }
        using var single=new Mutex(true,@"Local\ALsTaskPulse.Single",out var first);
        if(!first)
        {
            if(!args.Contains("--login"))
            {
                using var e=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\ALsTaskPulse.Open");
                e.Set();
            }
            return;
        }
        try
        {
            var app=new Pulse{ShutdownMode=ShutdownMode.OnExplicitShutdown};
            app.Run();
        }
        catch(Exception error)
        {
            try
            {
                var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ALsTaskPulse");
                Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir,"errors.log"),$"{DateTime.Now:g} {error.GetType().Name} {error.HResult}\n{error.StackTrace}\n");
            }catch{}
            MessageBox.Show("启动遇到问题。请检查本地数据目录下的 errors.log。","ALsTaskPulse");
        }
        finally{single.ReleaseMutex();}
    }
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        config=store.Load<Settings>("settings.json");config.Validate();
        var journal=store.Load<Journal>("tracking.json");
        if(journal.FailureSince<=0)journal.FailureSince=launched;
        tracker=new(config,journal);
        overlay=new(tracker,Skin.From(config));
        dialogs=new(tracker,notifications){Apply=Apply,ApplyAppearance=ApplyAppearance,TrySaveSettings=store.TrySaveSettings,Open=Jump,Status=Status,
            Acknowledge=overlay.Acknowledge,Marks=HistoryMarks.Load(store)};
        overlay.Save=Save;overlay.Open=async t=>await Jump(t.Id);overlay.ShowSettings=dialogs.Settings;
        overlay.ShowHistory=dialogs.History;
        overlay.SyncRead=SyncRead;
        overlay.OpenNotice=async n=>{
            if(n.ChatId==null){dialogs.List(n);return;}
            if(tracker.Chats.TryGetValue(n.ChatId,out var t)&&await Jump(t.Id))
            {
                tracker.Opened(n);overlay.Refresh();
            }
        };
        var menu=new Forms.ContextMenuStrip{ShowImageMargin=false,ShowCheckMargin=true};
        menu.Items.Add("任务与未读结果",null,(_,_)=>dialogs.List());
        menu.Items.Add("历史聊天记录",null,(_,_)=>dialogs.History());
        var pin=new Forms.ToolStripMenuItem("固定展开",null,(_,_)=>overlay.SwitchPin());menu.Items.Add(pin);
        menu.Items.Add("移回主屏幕",null,(_,_)=>{config.Screen="";config.Position=.45;Apply();});
        menu.Items.Add("皮肤管理",null,(_,_)=>dialogs.Skins());
        menu.Items.Add("动效管理",null,(_,_)=>dialogs.Motions());
        menu.Items.Add("设置",null,(_,_)=>dialogs.Settings());
        menu.Items.Add("许可与源码",null,(_,_)=>{
            if(licenseWindow is null)
            {
                licenseWindow=new LicenseWindow();
                licenseWindow.Closed+=(_,_)=>licenseWindow=null;
                licenseWindow.Show();
            }
            if(licenseWindow.WindowState==WindowState.Minimized)licenseWindow.WindowState=WindowState.Normal;
            licenseWindow.Activate();
        });
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("退出 ALsTaskPulse",null,(_,_)=>Dispatcher.BeginInvoke(()=>Shutdown()));
        menu.Opening+=(_,_)=>{
            pin.Checked=config.Pinned;
            if(!SystemParameters.HighContrast)TrayMenu.Apply(menu,Skin.From(config));
        };
        tray.ContextMenuStrip=menu;
        tray.MouseClick+=(_,ev)=>{if(ev.Button==Forms.MouseButtons.Left)dialogs.List();};
        UpdateTray();tray.Visible=true;
        timer.Tick+=(_,_)=>Tick();timer.Start();
        Apply();
        var resume=tracker.Requests.Select(n=>n.ChatId).OfType<string>().Concat(tracker.Log.Order)
            .Concat(tracker.Log.Observed.Keys.Select(key=>key.Split('/',2)[0])).Distinct().ToArray();
        _=Task.Run(()=>Watch(cancel.Token,resume));
    }
    private string Status()=>store.Warning??startupWarning??syncWarning??source;
    private async void SyncRead(Chat item)
    {
        var result=await Task.Run(()=>readSync.MarkAsync(item,cancel.Token));
        if(cancel.IsCancellationRequested)return;
        syncWarning=result switch
        {
            CodexReadSync.Result.Read=>null,
            CodexReadSync.Result.Changed=>"聊天状态已变化，未覆盖 Codex 中的新状态",
            _=>"已在本机标为已读，未能确认 Codex 同步"
        };
        UpdateTray();dialogs.Refresh();
    }
    private void Save()
    {
        store.Save("settings.json",config);store.Save("tracking.json",tracker.Log);
    }
    private void ApplyAppearance()
    {
        Save();overlay.Theme(Skin.From(config));UpdateTray();
    }
    private async void Apply()
    {
        ApplyAppearance();
        if(store.CanSave("settings.json"))startupWarning=await WindowsServices.Startup(config.Startup);
        dialogs.Refresh();
    }
    private async Task<bool> Jump(string id)
    {
        if(!opening.Add(id))return false;
        try
        {
            if(await Task.Run(()=>WindowsServices.Jump(id)))return true;
            MessageBox.Show("无法打开此聊天。请确认已安装 Codex 桌面版并已注册 codex 协议。未读状态已保留。","ALsTaskPulse");
            return false;
        }
        finally{opening.Remove(id);}
    }
    private async Task Watch(CancellationToken token,string[] resume)
    {
        using var reader=new CodexReader(CodexReader.Home,tracker.Log.FirstSeen,resume);
        while(!token.IsCancellationRequested)
        {
            int delay=430;
            try
            {
                var snapshot=reader.Poll();
                if(snapshot!=null)await Dispatcher.InvokeAsync(()=>
                {
                    if(token.IsCancellationRequested)return;
                    tracker.Apply(snapshot);
                    string next=snapshot.HasActiveIndex?"已连接本机 Codex":"本地追踪中，活动索引暂不可用";
                    if(source!=next){source=next;dialogs.Refresh();UpdateTray();}
                    Tick();store.Save("tracking.json",tracker.Log);
                },DispatcherPriority.Background);
            }
            catch(Exception e) when(e is Microsoft.Data.Sqlite.SqliteException or IOException or InvalidCastException or UnauthorizedAccessException)
            {
                if(token.IsCancellationRequested)return;
                delay=2400;
                await Dispatcher.InvokeAsync(()=>
                {
                    source="未能读取 Codex 本地状态，正在重试";
                    UpdateTray();dialogs.Refresh();
                });
            }
            catch(OperationCanceledException){return;}
            try{await Task.Delay(delay,token);}catch(OperationCanceledException){return;}
        }
    }
    private async void ReadNotifications()
    {
        var old=notifications.Status;
        var events=await notifications.Poll(config.Listen,launched);
        if(cancel.IsCancellationRequested)return;
        if(config.Listen&&events.Count>0)
        {
            foreach(var item in events)tracker.AddWindows(item);
            overlay.Refresh();store.Save("tracking.json",tracker.Log);
        }
        if(old!=notifications.Status)dialogs.Refresh();
    }
    private void Tick()
    {
        long now=Clock.Now;
        if(signal.WaitOne(0))dialogs.List();
        if(now>=check)
        {
            check=now+1000;overlay.CheckDisplay();
            int pixels=TrayIcon.PixelSize();
            if(pixels!=trayState?.Pixels)UpdateTray(pixels);
            if(tracker.Ready||now-launched>3000)ReadNotifications();
        }
        tracker.Tick(now);overlay.Poll(now);
        if(revision==tracker.ContentRevision)return;
        revision=tracker.ContentRevision;UpdateTray();dialogs.Refresh();
    }
    private void UpdateTray(int? pixels=null)
    {
        int failed=tracker.Failed.Count;
        string failures=failed>0?$"  ·  {failed} 失败":"";
        var text=$"ALsTaskPulse  ·  {tracker.Running.Count} 进行中  ·  {tracker.Requests.Count()} 待处理{failures}  ·  {tracker.Unread.Count} 未读\n{Status()}";
        text=text.Length>120?text[..120]:text;
        if(tray.Text!=text)tray.Text=text;
        // All counts above 99 share the same artwork. The tooltip keeps exact totals.
        var state=(Count:Math.Min(100,tracker.ResultCount),Failed:failed>0,Pixels:pixels??trayState?.Pixels??TrayIcon.PixelSize());
        if(trayState==state)return;
        var old=tray.Icon;
        tray.Icon=TrayIcon.Draw(state.Count,state.Failed,state.Pixels);
        trayState=state;
        old?.Dispose();
    }
    protected override void OnExit(ExitEventArgs e)
    {
        timer.Stop();cancel.Cancel();Save();store.Flush();
        tray.Visible=false;tray.Icon?.Dispose();tray.ContextMenuStrip?.Dispose();tray.Dispose();
        dialogs.Close();overlay.Dispose();signal.Dispose();base.OnExit(e);
    }
}
internal sealed class TrayMenu(Skin skin):Forms.ProfessionalColorTable
{
    private static Color From(System.Windows.Media.SolidColorBrush brush)
        =>Color.FromArgb(brush.Color.R,brush.Color.G,brush.Color.B);
    public override Color ToolStripDropDownBackground=>From(skin.Paper);
    public override Color MenuBorder=>From(skin.Edge);
    public override Color MenuItemBorder=>From(skin.Tint);
    public override Color MenuItemSelected=>From(skin.Tint);
    public override Color ImageMarginGradientBegin=>From(skin.Paper);
    public override Color ImageMarginGradientMiddle=>From(skin.Paper);
    public override Color ImageMarginGradientEnd=>From(skin.Paper);
    public override Color CheckBackground=>From(skin.Tint);
    public override Color CheckSelectedBackground=>From(skin.Tint);
    public override Color SeparatorDark=>From(skin.Edge);
    public override Color SeparatorLight=>From(skin.Paper);
    public static void Apply(Forms.ContextMenuStrip menu,Skin palette)
    {
        if(menu.BackColor==From(palette.Paper)&&menu.ForeColor==From(palette.Text))return;
        menu.Renderer=new Forms.ToolStripProfessionalRenderer(new TrayMenu(palette));
        menu.BackColor=From(palette.Paper);menu.ForeColor=From(palette.Text);
        foreach(Forms.ToolStripItem item in menu.Items)
            if(item is Forms.ToolStripMenuItem)item.Padding=new Forms.Padding(2,5,6,5);
    }
}
