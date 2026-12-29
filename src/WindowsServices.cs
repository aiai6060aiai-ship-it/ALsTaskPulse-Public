// SPDX-License-Identifier: MPL-2.0
using Microsoft.Win32;
using System.Text.RegularExpressions;
using Windows.ApplicationModel;
using Windows.UI.Notifications;
using Windows.UI.Notifications.Management;

namespace ALsTaskPulse;

internal static class WindowsServices
{
    private const string StartupKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string Name="ALsTaskPulse";
    public static bool Packaged {get;}=HasPackage();
    private static bool HasPackage()
    {
        try { return !string.IsNullOrEmpty(Package.Current.Id.FamilyName); }
        catch {return false;}
    }
    public static Uri ThreadUri(string id)=>new($"codex://threads/{Guid.ParseExact(id,"D"):D}");
    public static bool Jump(string id)
    {
        try {return Launch(ThreadUri(id));}
        catch(FormatException){return false;}
    }
    public static bool Launch(Uri uri)
    {
        try
        {
            using var proc=Process.Start(new ProcessStartInfo(uri.AbsoluteUri){UseShellExecute=true});
            return true;
        }
        catch(Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
        {return false;}
    }
    public static async Task<string?> Startup(bool enable)
    {
        try
        {
            if(Packaged)
            {
                var task=await StartupTask.GetAsync("ALsTaskPulseStartup");
                if(!enable&&task.State==StartupTaskState.Enabled)task.Disable();
                var state=enable&&task.State==StartupTaskState.Disabled?await task.RequestEnableAsync():task.State;
                if(enable && state is not (StartupTaskState.Enabled or StartupTaskState.EnabledByPolicy))
                    return "请在 Windows 启动应用设置中允许 ALsTaskPulse。";
                if(!enable&&state==StartupTaskState.EnabledByPolicy)return "Windows 策略要求登录启动。";
            }
            else
            {
                using var key=Registry.CurrentUser.CreateSubKey(StartupKey);
                var existing=key.GetValue(Name) as string;
                var command="\""+Environment.ProcessPath+"\" --login";
                if(enable&&existing!=command)key.SetValue(Name,command);
                if(!enable&&existing!=null)key.DeleteValue(Name,false);
            }
            return null;
        }
        catch{return "登录启动设置未能应用，请检查 Windows 启动应用设置。";}
    }
}

internal sealed class CodexNotifications
{
    internal const string Family="OpenAI.Codex_2p2nqsd0c76g0";
    internal readonly record struct Batch(string Status,List<NotificationEvent> Events);
    private readonly Func<long,Task<Batch>> scan;
    private bool scanning;
    private int statusRevision;
    private readonly Dictionary<string,long> seen=new();
    public string Status {get;private set;}="未开启";
    internal CodexNotifications(Func<long,Task<Batch>>? scan=null)=>this.scan=scan??ScanWindows;
    private const string Approval=@"需要(?:你|您)?(?:的)?(?:批准|授权|审批|确认执行)|请求(?:你|您)?(?:的)?(?:批准|授权|审批|权限)|正在等待(?:你|您)?(?:的)?(?:批准|授权|审批)|(?:approval|permission) (?:required|needed|requested)|(?:needs?|requires?|requests?|waiting for) (?:your )?(?:approval|permission)|approve (?:this |the )?(?:command|action)";
    private const string Input=@"(?:^|[\s·:：])(?:正在)?等待(?:回答|输入|回复|选择)[。.!！…\s]*$|需要(?:你|您)?(?:的)?(?:输入|回答|选择|回复)|等待(?:你|您)(?:的)?(?:回答|输入|回复|选择)|有(?:一个)?问题需要(?:你|您)|(?:input|response|answer) (?:required|needed|requested)|(?:needs?|requires?|waiting for) (?:your )?(?:input|response|answer)|(?:has|asks) a question";
    public static Signal? Classify(string family,IEnumerable<string> lines)
    {
        if(!Family.Equals(family,StringComparison.OrdinalIgnoreCase))return null;
        Signal? signal=null;
        const RegexOptions flags=RegexOptions.IgnoreCase|RegexOptions.CultureInvariant;
        const string negative=@"不(?:再)?(?:需要|用|必)|无[需须]|"+
            @"\bno\s+(?:(?:more|further|additional|new|other|extra|manual)\s+)*(?:approval|permission|input|response|answer)\b|"+
            @"\b(?:already |not |no longer )(?:approved|needs?|needed|requires?|required|request|waiting for|approve)|"+
            @"n['’]t\s+(?:need|require|request|ask for|approve)\b";
        const string finished=@"已(?:获批|授权|批准|完成)(?!的)|\b(?:turn|task) completed?\b";
        // The first line of a multi-line toast may be an arbitrary project title.
        // Prefer the action in the body. A trailing cancellation/completion still wins.
        var text=lines.Where(x=>!string.IsNullOrWhiteSpace(x)).ToArray();
        for(int i=text.Length-1;i>=0;i--)
        {
            if(i==0&&signal!=null)break;
            string line=text[i];
            if(Regex.IsMatch(line,negative,flags)||Regex.IsMatch(line,finished,flags))return null;
            if(signal!=null)continue;
            if(Regex.IsMatch(line,Approval,flags))signal=Signal.Approval;
            else if(Regex.IsMatch(line,Input,flags))signal=Signal.Input;
        }
        return signal;
    }
    public async Task<bool> Request()
    {
        // Only the UI thread may prompt for access. A scan started before
        // the prompt must not overwrite the newer permission result.
        statusRevision++;
        if(!WindowsServices.Packaged){Status="请安装 MSIX 版后开启";return false;}
        try
        {
            bool ok=await UserNotificationListener.Current.RequestAccessAsync()==UserNotificationListenerAccessStatus.Allowed;
            Status=ok?"已授权":"未获授权，在 Windows 设置中允许通知访问后重试";return ok;
        }
        catch {Status="系统暂时无法授权";return false;}
        finally {statusRevision++;}
    }
    public async Task<List<NotificationEvent>> Poll(bool enabled,long since)
    {
        if(!enabled)
        {
            statusRevision++;
            Status=WindowsServices.Packaged?"未开启":"便携版使用本地追踪";
            return [];
        }
        if(scanning)return [];
        scanning=true;
        int revision=statusRevision;
        try
        {
            // Getting the collection is async, but enumerating WinRT objects
            // and reading their properties can occupy the dispatcher for
            // hundreds of milliseconds. Keep the whole scan off the UI thread.
            var batch=await Task.Run(()=>scan(since));
            if(revision==statusRevision)Status=batch.Status;
            return batch.Events;
        }
        finally {scanning=false;}
    }
    private async Task<Batch> ScanWindows(long since)
    {
        var result=new List<NotificationEvent>();
        if(!WindowsServices.Packaged)return new("便携版使用本地追踪",result);
        try
        {
            var listener=UserNotificationListener.Current;
            if(listener.GetAccessStatus()!=UserNotificationListenerAccessStatus.Allowed)return new("通知访问未授权或已撤销",result);
            var notifications=await listener.GetNotificationsAsync(NotificationKinds.Toast);
            // Filter old history before querying package metadata, and touch
            // CreationTime only once per item. Return plain managed data.
            foreach(var (item,at) in notifications.Select(t=>(item:t,at:t.CreationTime.ToUnixTimeMilliseconds()))
                .Where(x=>x.at>=since).OrderBy(x=>x.at))
            {
                string key=$"win:{item.Id}:{at}";
                if(seen.ContainsKey(key)||!Family.Equals(item.AppInfo?.PackageFamilyName,StringComparison.OrdinalIgnoreCase))continue;
                seen.Add(key,at);
                var binding=item.Notification.Visual.GetBinding(KnownNotificationBindings.ToastGeneric);
                if(binding==null)continue;
                var lines=binding.GetTextElements().Select(x=>x.Text.Trim()).Where(x=>x.Length!=0).ToArray();
                if(Classify(Family,lines) is Signal type)result.Add(new(key,type,at,lines));
            }
            foreach(var k in seen.Where(x=>x.Value<Clock.Now-7L*86400000).Select(x=>x.Key).ToArray())seen.Remove(k);
            return new("已授权",result);
        }
        catch{return new("通知暂不可用，本地追踪仍在运行",result);}
    }
}
