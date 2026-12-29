// SPDX-License-Identifier: MPL-2.0
using System.IO;
namespace PulsePreview;
internal static partial class Program
{
    private static readonly string ExportTag=Catalog.Range(Catalog.Latest).Replace('–','-');
    private static readonly string Dir=Path.Combine(Environment.CurrentDirectory,"docs","动效预览_"+ExportTag+
        (Catalog.Latest==Catalog.PixelWave?"_双向拼合版":""));
    [STAThread] static int Main(string[] args)
    {
        try
        {
            var app=new Application{ShutdownMode=ShutdownMode.OnMainWindowClose};
            if(args.Any(arg=>arg is "--skins" or "--ui" or "--animate" or "--film" or "--dock-film" or "--closeups" or "--frames" or "--verify"))
            {
                Directory.CreateDirectory(Dir);
                Directory.CreateDirectory(".build");
                if(args.Contains("--animate"))ExportMotion();
                if(args.Contains("--film"))ExportFilm();
                if(args.Contains("--dock-film"))ExportFilm(dockOnly:true);
                if(args.Contains("--closeups"))
                    for(int column=0;column<4;column++)ExportFilm(column);
                if(args.Contains("--frames"))CheckFrames();
                if(args.Contains("--verify"))new Desk(false).Verify(Dir);
                if(args.Contains("--skins"))SaveImage("皮肤对比",Sheet(false,Array.Empty<Pose>(),0,1.5));
                if(args.Contains("--ui"))
                {
                    var desk=new Desk(false);
                    foreach(var mode in Enum.GetValues<ViewMode>())
                        SaveImage("界面-"+mode,desk.Snapshot(mode));
                }
                return 0;
            }
            return app.Run(new Desk());
        }
        catch(Exception ex)
        {
            if(args.Length>0)File.WriteAllText($".build/preview-{ExportTag}-error.txt",ex.ToString());
            else MessageBox.Show(ex.Message,"ALsTaskPulse 预览");
            return 1;
        }
    }
    private static BitmapSource Render(double width,double height,double scale,Action<DrawingContext> paint)
    {
        var v=new DrawingVisual();
        using(var d=v.RenderOpen())paint(d);
        var result=new RenderTargetBitmap((int)Math.Ceiling(width*scale),(int)Math.Ceiling(height*scale),96*scale,96*scale,PixelFormats.Pbgra32);
        result.Render(v);result.Freeze();return result;
    }
    private static BitmapSource Sheet(bool animation,Pose[] poses,double seconds,double scale,int step=0,bool dockOnly=false)
    {
        double w=1344,h=animation?dockOnly?580:728:568;
        return Render(w,h,scale,d=>{
            if(animation)
            {
                // A solid field avoids visible gradient bands in indexed GIF playback.
                d.Box(0,0,w,h,0,"#DFE8F8");
                for(int i=1;i<4;i++)d.Line(i*336,26,i*336,h-74,"#99FFFFFF",1);
                d.At(0,h-728);
                d.Box(0,675,w,54,0,"#FFFFFF");
                d.Brand(23,686,30);
                d.Text("ALsTaskPulse",64,701,16,Deep,700);
                d.Line(213,692,213,711,Rule,1.3);
                string[] cue=dockOnly?["贴边展开","贴边收回"]:["贴边展开","展开列表","新增任务","减少任务","收起列表","贴边收回"];
                for(int i=0;i<cue.Length;i++)
                {
                    double x=(dockOnly?605:342)+134*i;
                    if(i==step)d.Box(x-53,685,106,32,11,"#E8EEFF");
                    d.Text(cue[i],x,701,15.2,i==step?Primary:Muted,i==step?700:500,.5);
                    if(i<cue.Length-1)d.Icon("\uE76C",x+67,701,10.5,"#9EAAC4");
                }
                d.Text("0.50×",1296,701,16,Primary,680,1,Mono);
                d.Pop();
            }
            else d.Backdrop(w,h,true);
            for(int i=0;i<4;i++)
            {
                double x=174+332*i;
                if(animation)
                {
                    var pose=poses[i];
                    x=168+336*i;
                    d.Box(x-64,18,30,30,9,Primary);
                    d.Text(Catalog.Letters[pose.Mode],x-49,33,18,"#FFFFFF",700,.5,Mono);
                    d.Text(Catalog.Moves[pose.Mode],x+20,32.7,21.5,Deep,700,.5);
                    d.Text(Catalog.Descriptions[pose.Mode],x,66,14.7,"#485B79",500,.5);
                    PanelArt.Draw(d,pose,1,x,dockOnly?305:376,false,-1,seconds);
                }
                else
                {
                    d.Text(Catalog.Numbers[i+1],x-46,42,14,Primary,650,.5,Mono);
                    d.Text(Catalog.Skins[i+1],x+15,41,17,Deep,680,.5);
                    PanelArt.Draw(d,new Pose(1,Scene.Rest),i+1,x,275);
                    var small=new Pose(1,new(false,5,false));
                    d.PushTransform(new ScaleTransform(.78,.78,x,525));
                    PanelArt.Draw(d,small,i+1,x+33,521,true);
                    d.Pop();
                    d.Text(Catalog.Materials[i+1],x+20,521,13.3,"#495879",500,.5);
                }
            }
        });
    }
    private static void SaveImage(string name,BitmapSource source)
    {
        var png=new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(source));
        using var file=File.Create(Path.Combine(Dir,name+".png"));png.Save(file);
    }
}
