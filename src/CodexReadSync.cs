// SPDX-License-Identifier: MPL-2.0
using Windows.Management.Deployment;

namespace ALsTaskPulse;

// Only an explicit right-click schedules a write. Keep the poller read-only
// and let Codex perform the conditional update in its own local app server.
internal sealed class CodexReadSync(string home)
{
    internal enum Result { Read,Changed,Unavailable }
    private readonly SemaphoreSlim serial=new(1,1);
    internal static string? Executable()
    {
        var package=new PackageManager().FindPackagesForUser("",CodexNotifications.Family)
            .FirstOrDefault(p=>!p.IsResourcePackage&&!p.IsBundle);
        if(package==null)return null;
        var path=Path.Combine(package.InstalledPath,"app","resources","codex.exe");
        return File.Exists(path)?path:null;
    }

    public async Task<Result> MarkAsync(Chat item,CancellationToken stopped)
    {
        if(item.Phase!=Phase.Completed||item.Question!=null||item.Read==true||
            !Guid.TryParseExact(item.Id,"D",out _)||string.IsNullOrWhiteSpace(item.Turn))return Result.Unavailable;
        try
        {
            await serial.WaitAsync(stopped);
            try
            {
                using var limit=CancellationTokenSource.CreateLinkedTokenSource(stopped);
                limit.CancelAfter(TimeSpan.FromSeconds(12));
                var token=limit.Token;
                var receipt=CodexReader.Receipt(home,item);
                // Only wait for the first publication. A conflict after that
                // requires another user action, never a retry with a new revision.
                for(int i=0;receipt.Read==null&&item.Read==null&&i<12;i++)
                {
                    await Task.Delay(250,token);
                    receipt=CodexReader.Receipt(home,item);
                }
                if(receipt.Read==true)return Result.Read;
                if(receipt.Read==null)return item.Read==null?Result.Unavailable:Result.Changed;
                if(string.IsNullOrEmpty(receipt.Revision))return Result.Unavailable;
                if(item.ReadRevision!=null&&item.ReadRevision!=receipt.Revision)return Result.Changed;
                if(Executable() is not string exe)return Result.Unavailable;
                return await UpdateAsync(exe,item.Id,receipt.Revision,token);
            }
            finally{serial.Release();}
        }
        catch(Exception ex) when(ex is not OutOfMemoryException)
        {
            // A missing CLI, incompatible protocol or timeout leaves the local
            // read intact. Never write to Codex's SQLite files as a fallback.
            return Result.Unavailable;
        }
    }

    private async Task<Result> UpdateAsync(string exe,string id,string revision,CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var start=new ProcessStartInfo(exe)
        {
            ArgumentList={"app-server","--stdio"},UseShellExecute=false,CreateNoWindow=true,
            RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,
            StandardInputEncoding=new UTF8Encoding(false),StandardOutputEncoding=Encoding.UTF8,
            WorkingDirectory=Path.GetDirectoryName(exe)!
        };
        start.Environment["CODEX_HOME"]=Path.GetFullPath(home);
        using var server=Process.Start(start)??throw new IOException();
        server.BeginErrorReadLine();
        try
        {
            var input=server.StandardInput;
            async Task Send(object message)=>await input.WriteLineAsync(JsonSerializer.Serialize(message).AsMemory(),token);
            async Task<JsonElement> Reply(int number)
            {
                while(await server.StandardOutput.ReadLineAsync(token) is string line)
                {
                    using var json=JsonDocument.Parse(line);
                    var root=json.RootElement;
                    if(!root.TryGetProperty("method",out _)&&root.TryGetProperty("id",out var request)&&
                        request.ValueKind==JsonValueKind.Number&&request.TryGetInt32(out var n)&&n==number)
                        return root.Clone();
                }
                throw new EndOfStreamException();
            }
            await Send(new{id=1,method="initialize",@params=new{
                clientInfo=new{name="als_task_pulse",title="ALsTaskPulse",version=typeof(Pulse).Assembly.GetName().Version!.ToString(3)},
                capabilities=new{experimentalApi=true,requestAttestation=false}}});
            var ready=await Reply(1);
            var actual=ready.GetProperty("result").GetProperty("codexHome").GetString();
            if(actual==null||!Path.TrimEndingDirectorySeparator(Path.GetFullPath(actual))
                .Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(home)),StringComparison.OrdinalIgnoreCase))
                return Result.Unavailable;
            await Send(new{method="initialized",@params=new{}});
            await Send(new{id=2,method="thread/readState/update",@params=new{
                threadId=id,operation=new{type="read"},expectedRevision=revision}});
            var reply=await Reply(2);
            if(reply.TryGetProperty("error",out var error))
                return error.TryGetProperty("data",out var data)&&data.TryGetProperty("reason",out var reason)&&
                    reason.GetString()=="readStateConflict"?Result.Changed:Result.Unavailable;
            var state=reply.GetProperty("result").GetProperty("readState");
            return state.GetProperty("firstUnread").ValueKind==JsonValueKind.Null?Result.Read:Result.Unavailable;
        }
        finally
        {
            server.StandardInput.Close();
            using var grace=new CancellationTokenSource(TimeSpan.FromSeconds(2));
            try{await server.WaitForExitAsync(grace.Token);}
            catch(OperationCanceledException){if(!server.HasExited)server.Kill();}
        }
    }
}
