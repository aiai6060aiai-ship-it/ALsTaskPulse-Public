// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json.Serialization;

namespace ALsTaskPulse;

internal enum Phase { Running, Completed, Failed, Stopped, Unknown }
internal enum Signal { Success, Error, Input, Approval }
// These are persisted IDs, not indices into the settings controls. Keep 0 retired.
internal enum MotionPreset
{
    Silk=1, Jelly=3, Ripple=4, Pixel=15, Funnel=16,
    ArcLift=61, GlidePlane=64, PulseBanner=75, QuarterTurn=89
}
internal enum SkinKind
{
    Cloud=1, Jade=2, Ink=3, Robot=4, Orbit=5, Silver=6, Carbon=7,
    Mango=8, Sand=9, Vinyl=10,
    Cinema=11, Express=12, Calico=13, Honey=14, Polar=15,
    Knight=16, Jester=17, Lion=18, Wizard=19, Ghost=20, RoyalSeal=21,
    WingedHeart=22, HeartRocket=23, LoveLetter=24, WingedAce=25,
    CrownWax=26, SilverSteed=27, EmeraldDrake=28, VioletKnight=29,
    RedCastle=30, GaleGriffin=31, FoxBard=32, RoseQueen=33,
    GoldGriffin=34, VineManor=35, SwordPact=36, ScribeAcademy=37,
    FrostWolf=38, SwanCourt=39, SerpentApothecary=40, SunSanctum=41,
    SilverPegasus=42, ForgeDwarf=43, RabbitRanger=44, StarMage=45,
    NorthBear=46, FlamePhoenix=47, PotionCat=48, CourtFool=49,
    StarSteed=50, SealLion=51, SealDragon=52, SnowOwl=53,
    Ringmaster=54, Pierrot=55, CardFool=56, StarMagician=57,
    Juggler=58, ClockFool=59, CandyFool=60, NightCat=61,
    QueenBee=62, BlueVoyage=63, FrogKing=64, BatCount=65,
    BellWax=66, SwanWax=67, AcornKnight=68, GemMole=69,
    CitrusBus=70, BlueFerry=71, ForestTrain=72, BerryPlane=73,
    AlpineGondola=74, OceanSub=75, LimeRacer=76, RainbowBalloon=77,
    MintScooter=78, RescueCopter=79, CoralSail=80, RingSaucer=81,
    MountainCamper=82, BlossomBike=83, SkyAirship=84, MoonRover=85,
    StrawberryVan=86, DuckBoat=87, WheatTractor=88, MailRocket=89,
    CatTram=90, PenguinSled=91, PandaRaft=92, BearParachute=93,
    Spacewalk=94, MarsLander=95, AuroraSatellite=96, CandySaturn=97,
    AzureShuttle=98, GoldenHole=99, CrescentCat=100, AuroraEarth=101,
    SolarFlare=102, GalaxyWhale=103, LimeVisitor=104, RoseComet=105,
    StarTrain=106, NebulaJelly=107, FoxPilot=108, Observatory=109,
    StarPost=110, LightGlass=111, StellarKoi=112, SproutPlanet=113
}
internal sealed record Chat(string Id, string Name, string Project, string Turn, Phase Phase, long Start, long End,
    bool? Read = null, string? Question = null, long QuestionTime = 0, long LastReply = 0)
{
    public string Key => Id + "/" + Turn;
    public string? SegmentId {get;init;}
    public string? ReadRevision {get;init;}
    public static string PendingTurn(string segmentId)=>"pending:"+segmentId;
    // A Windows request can precede the first history row. Only adopt that
    // request if the same segment is now running and the turn already existed.
    public bool MatchesRequest(string? turn,long at)=>Turn==turn||
        (Phase==Phase.Running&&Start<=at&&turn==PendingTurn(SegmentId??Id));
}
internal sealed record Notice(string Key, Signal Type, string? ChatId, long At, string[] Candidates, string? Turn = null);
internal sealed record NotificationEvent(string Key, Signal Type, long Time, string[] Labels);
internal sealed record Snapshot(List<Chat> Chats, long At, bool HasActiveIndex, int Inspected);
internal sealed class Settings
{
    public int Letters { get; set; } = 8;
    public int Rows { get; set; } = 4;
    public int Seconds { get; set; } = 5;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]
    public bool KeepCodexUnread { get; set; }
    public bool Pinned { get; set; } = true;
    public bool Left { get; set; }
    public string Screen { get; set; } = "";
    public double Position { get; set; } = .45;
    public bool Startup { get; set; } = true;
    public bool Listen { get; set; }
    // Earlier releases omitted both properties when the selected ID was zero.
    public const MotionPreset DefaultAnimation=MotionPreset.Silk;
    public const SkinKind DefaultPalette=SkinKind.Cloud;
    public MotionPreset Animation { get; set; } = DefaultAnimation;
    public SkinKind Palette { get; set; } = DefaultPalette;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public HashSet<SkinKind>? DeletedSkins { get; set; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public HashSet<SkinKind>? PermanentlyDeletedSkins { get; set; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public HashSet<MotionPreset>? DeletedMotions { get; set; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public double? AnimationSpeed { get; set; }
    public const int DefaultIconSize=32,MinIconSize=16,MaxIconSize=40;
    [JsonPropertyName("IconSize"),JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public int? CustomIconSize { get; set; }
    [JsonIgnore] public int IconSize
    {
        get=>Math.Clamp(CustomIconSize??DefaultIconSize,MinIconSize,MaxIconSize);
        set=>CustomIconSize=value==DefaultIconSize?null:Math.Clamp(value,MinIconSize,MaxIconSize);
    }
    public const int DefaultFps=30,MinFps=1,MaxFps=360;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]
    public bool FollowScreenRate { get; set; }
    internal int TargetFps(int hz)=>FollowScreenRate&&hz>1?Math.Min(hz,MaxFps):IconFps;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]
    public bool IconsPaused { get; set; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public int? IconFrameRate { get; set; }
    [JsonIgnore] public int IconFps
    {
        get=>IconFrameRate??DefaultFps;
        set=>IconFrameRate=value==DefaultFps?null:Math.Clamp(value,MinFps,MaxFps);
    }
    [JsonIgnore] public double Rate=>AnimationSpeed??1;
    public void SetRate(double value)
    {
        double rate=double.IsFinite(value)?Math.Round(Math.Clamp(value,.25,2)*20)/20:1;
        AnimationSpeed=rate==1?null:rate;
    }
    internal Settings WithSkins(SkinSelection skins)
    {
        var snapshot=(Settings)MemberwiseClone();
        skins.Commit(snapshot);
        return snapshot;
    }
    public string Label(Chat chat)
    {
        var name=chat.Name;
        var indexes=StringInfo.ParseCombiningCharacters(name);
        return indexes.Length <= Letters ? name : name[..indexes[Letters]]+"…";
    }
    public void Validate()
    {
        Letters=Math.Clamp(Letters,1,40); Rows=Math.Clamp(Rows,1,12);
        Seconds=Math.Clamp(Seconds,2,30); Position=Math.Clamp(Position,0,1);
        Animation=MotionSelection.Normalize(Animation,DeletedMotions);
        Palette=SkinSelection.Normalize(Palette,DeletedSkins,PermanentlyDeletedSkins);
        if(DeletedSkins?.Count==0)DeletedSkins=null;
        if(PermanentlyDeletedSkins?.Count==0)PermanentlyDeletedSkins=null;
        if(DeletedMotions?.Count==0)DeletedMotions=null;
        if(CustomIconSize is int size)IconSize=size;
        if(IconFrameRate is int fps)IconFps=fps;
        SetRate(Rate);
    }
}
internal sealed class Journal
{
    public long FirstSeen { get; set; }
    // Older versions showed failures only as toasts. Don't resurrect them on upgrade.
    public long FailureSince { get; set; }
    public Dictionary<string,string> ClearedFailures { get; set; } = new();
    public List<string> Order { get; set; } = new();
    public Dictionary<string,long> Dismissed { get; set; } = new();
    public Dictionary<string,long> Processed { get; set; } = new();
    public Dictionary<string,Notice> Pending { get; set; } = new();
    public HashSet<string> Unread { get; set; } = new();
    public Dictionary<string,long> Observed { get; set; } = new();
    // Keep one positive receipt per eligible chat. A new turn never inherits it.
    public Dictionary<string,string> ReadTurns { get; set; } = new();
    // A local acknowledgement survives a stale or absent Codex receipt.
    public Dictionary<string,string> ManualReadTurns { get; set; } = new();
    public void Validate()
    {
        Order??=[];Dismissed??=[];Processed??=[];Pending??=[];Unread??=[];Observed??=[];ReadTurns??=[];ManualReadTurns??=[];
        ClearedFailures??=[];
        foreach(var (key,n) in Pending.ToArray())
        {
            if(n==null||string.IsNullOrWhiteSpace(key)||n.Key!=key||n.Type is not (Signal.Approval or Signal.Input)||
               n.At<0||n.At>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
               n.ChatId!=null&&(string.IsNullOrWhiteSpace(n.ChatId)||string.IsNullOrWhiteSpace(n.Turn)))
            {
                Pending.Remove(key);continue;
            }
            if(n.Candidates==null||n.Candidates.Any(string.IsNullOrWhiteSpace))
                Pending[key]=n with{Candidates=n.Candidates?.Where(id=>!string.IsNullOrWhiteSpace(id)).ToArray()??[]};
        }
    }
}
internal sealed class Store(string directory)
{
    public string DirectoryPath { get; } = directory;
    private volatile string? warning;
    private readonly HashSet<string> unreadable=[];
    public bool CanSave(string file)=>!unreadable.Contains(file);
    public string? Warning=>unreadable.Count==0?warning:$"{string.Join("、",unreadable)} 读取失败，已暂停写入。请检查后重启。";
    private readonly Dictionary<string,string> latest=new(),pending=new();
    private readonly HashSet<string> failed=[];
    private Task? writer;
    public T Load<T>(string file) where T:new()
    {
        var path=Path.Combine(DirectoryPath,file);
        for(int attempt=0;;attempt++)
        {
            try
            {
                var raw=File.ReadAllText(path);
                T data;
                try {data=JsonSerializer.Deserialize<T>(raw)??throw new JsonException();}
                catch(JsonException)
                {
                    // Only replace malformed JSON if the original has actually been preserved.
                    File.Copy(path,path+"."+DateTime.UtcNow.Ticks+".bak");
                    warning="本地记录格式异常，原文件已备份。";
                    data=new();
                }
                unreadable.Remove(file);
                return data;
            }
            catch(Exception ex) when(ex is FileNotFoundException or DirectoryNotFoundException)
            {
                unreadable.Remove(file);return new();
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
            {
                if(attempt<2){Thread.Sleep(75);continue;}
                // A lock is not evidence of corruption. Never persist the
                // temporary defaults over a file we were unable to read.
                unreadable.Add(file);return new();
            }
        }
    }
    public void Save<T>(string file,T data)
    {
        if(!CanSave(file))return;
        // Snapshot mutable dispatcher state here. Only the writer touches disk,
        // with at most one pending replacement per file during a burst.
        var raw=JsonSerializer.Serialize(data);
        lock(pending)
        {
            if(latest.GetValueOrDefault(file)==raw)return;
            latest[file]=pending[file]=raw;
            writer??=Task.Run(Drain);
        }
    }
    public bool TrySaveSettings(Settings snapshot)
    {
        const string file="settings.json";
        if(!CanSave(file))return false;
        // Use the same writer as ordinary saves so an older queued snapshot
        // cannot overtake the confirmed deletion. Only this file must succeed.
        Save(file,snapshot);
        Flush();
        return !failed.Contains(file);
    }
    private void Drain()
    {
        while(true)
        {
            string file,raw;
            lock(pending)
            {
                if(pending.Count==0){writer=null;return;}
                (file,raw)=pending.First();pending.Remove(file);
            }
            try
            {
                Directory.CreateDirectory(DirectoryPath);
                var target=Path.Combine(DirectoryPath,file);
                var temp=target+".new";
                File.WriteAllText(temp,raw);
                File.Move(temp,target,true);
                failed.Remove(file);
                if(failed.Count==0)warning=null;
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
            {
                lock(pending)if(!pending.ContainsKey(file))latest.Remove(file);
                failed.Add(file);warning="设置无法写入，请检查本地数据目录。";
            }
        }
    }
    public void Flush()
    {
        Task? task;
        lock(pending)task=writer;
        task?.GetAwaiter().GetResult();
    }
}

internal static class Clock
{
    public static long Now=>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
}
