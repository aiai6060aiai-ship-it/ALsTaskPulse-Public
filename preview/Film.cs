// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics;
using System.IO;

namespace PulsePreview;

internal static partial class Program
{
    // Cues are in tenths of a second so the 50 Hz GIF source and 60 Hz film
    // share the same instants. Nothing resets a pose within a take.
    private static readonly (int at,Scene state)[] TakeCues=[
        (4,Scene.Rest),(18,new(true,5,true)),(30,new(true,6,true)),
        (41,new(true,5,true)),(53,Scene.Rest),(66,Scene.Rest with {Open=false})
    ];
    private static IEnumerable<(Pose[] poses,double seconds)> TakeFrames(int hz,bool dockOnly)
    {
        var closed=Scene.Rest with {Open=false};
        var poses=Enumerable.Range(Catalog.Latest,4).Select(id=>new Pose(id,closed)).ToArray();
        // The GIF has an in-motion cover. Each film starts fully docked.
        bool joined=Catalog.Latest==Catalog.PixelWave;
        int start=dockOnly&&hz==50?(Catalog.Latest==Catalog.CheckStroke?18:joined||Catalog.Latest>=Catalog.Facet?20:Catalog.Latest==Catalog.PixelWing?13:Catalog.Latest>=Catalog.ArcLift?10:12):0;
        double half=joined?Demo.AssemblyHalf:1.1;
        int count=(int)Math.Round(hz*(dockOnly?2*half:7.8));
        // Sample the periodic orbit of the springs, including the last few
        // milliseconds of carry-over velocity on either side of the loop.
        if(dockOnly&&Catalog.Latest==Catalog.PixelWing)
        {
            foreach(var pose in poses)
            for(int n=0;n<2;n++)
            {
                pose.Target=Scene.Rest;pose.Advance(half);
                pose.Target=closed;pose.Advance(half);
            }
        }
        int cue=0;
        for(int frame=0;frame<start+count;frame++)
        {
            if(frame>=start)
            {
                double time=frame/(double)hz;
                if(dockOnly)time*=(joined?2:3)*Math.PI/(8*half);
                yield return (poses,time);
            }
            if(dockOnly)
            {
                bool open=frame%count<count/2;
                foreach(var pose in poses)pose.Target=open?Scene.Rest:closed;
            }
            else if(cue<TakeCues.Length&&frame==TakeCues[cue].at*hz/10)
            {
                var scene=TakeCues[cue++].state;
                foreach(var pose in poses)pose.Target=scene;
            }
            foreach(var pose in poses)pose.Advance(1d/hz);
        }
    }

    private static BitmapSource TakeSheet(Pose[] poses,double seconds,bool dockOnly,bool film)
    {
        if(poses[0].Mode>=Catalog.Quicksilver)return StudioShot(poses,seconds,dockOnly,film);
        const double w=1344;
        double h=dockOnly?560:756;
        return Render(film?1920:w,film?1080:h,film?1:.9375,d=>
        {
            if(film)d.PushTransform(new ScaleTransform(10d/7,10d/7));
            d.Box(0,0,w,h,0,Tint("#E8EEF8","#D9E4F4",78));
            if(film)
            {
                d.DrawEllipse(Glow("#75C9D8FD"),null,new(w,0),790,524);
                d.DrawEllipse(Glow("#7898DDD9"),null,new(0,h+220),622,517);
            }
            double labelY=dockOnly?38:48;
            double mid=dockOnly?293:390;
            for(int i=0;i<poses.Length;i++)
            {
                int mode=poses[i].Mode;
                double x=168+336*i;
                if(i>0)d.Line(336*i,24,336*i,h-66,"#9DFFFFFF");
                d.Box(x-78,labelY-15,40,30,10,"#F1FCFDFF","#DEFFFFFF");
                d.Text(Catalog.Letters[mode],x-58,labelY,16.4,Primary,650,.5,Mono);
                d.Text(Catalog.Moves[mode],x+21,labelY-.45,21,Deep,660,.5);
                PanelArt.Draw(d,poses[i],1,x,mid,false,-1,seconds);
            }
            double baseline=h-28;
            d.Line(30,h-55,w-30,h-55,"#BCFFFFFF");
            d.Brand(30,baseline-12,24);
            d.Text("ALsTaskPulse",64,baseline,15,Deep,650);
            d.Text("一镜到底",w/2,baseline,14,"#536789",550,.5);
            d.Text(film?"60 FPS   /   1.00×":"0.50×",w-30,baseline,14.5,"#455B82",600,1,Mono);
            if(film)d.Pop();
        });
    }

    // A dedicated, fixed 4:5 view with its own native-resolution render.
    // Each frame is sampled from the animation at half playback speed.
    private static BitmapSource Portrait(Pose pose,double seconds)
    {
        if(pose.Mode>=Catalog.Quicksilver)return StudioShot([pose],seconds,true,true);
        return Render(1080,1350,1,d=>
        {
            d.PushTransform(new ScaleTransform(2.5,2.5));
            var color=pose.Mode switch
            {
                Catalog.Confluence=>"#C5D8F0",Catalog.Pendulum=>"#D1D6DE",
                Catalog.Jade=>"#C4DEDD",Catalog.Prism=>"#CAD5ED",Catalog.Crescent=>"#D8D8DF",
                Catalog.Switchback=>"#BFD9DC",Catalog.Elevation=>"#C1CCE3",
                Catalog.Folio=>"#C6D5EA",Catalog.Vinyl=>"#CCD0DB",
                Catalog.Equalizer=>"#BEDADC",Catalog.Sail=>"#D8D3DC",
                Catalog.Infinity=>"#BED4EC",Catalog.Stair=>"#C5D5DE",
                Catalog.Loom=>"#DCD5CB",Catalog.Petals=>"#D7CAE7",_=>"#CBCFE9"
            };
            d.Box(0,0,432,540,0,Tint("#EDF2F8",color,70));
            d.DrawEllipse(Glow("#9BFFFFFF"),null,new(372,101),303,274);
            d.Box(24,20,36,26,9,"#DFFFFFFF","#FFFFFF",.85);
            d.Text(Catalog.Letters[pose.Mode],42,33,14.3,Primary,650,.5,Mono);
            d.Text(Catalog.Moves[pose.Mode],72,32.5,17,Deep,650);
            d.Text("0.50×",408,33,13.5,"#556785",600,1,Mono);
            PanelArt.Draw(d,pose,1,216,270,false,-1,seconds);
            d.Brand(24,495,21);
            d.Text("ALsTaskPulse",54,505,13.6,Deep,650);
            d.Text("一镜到底",408,505,12.5,"#495C77",550,1);
            d.Pop();
        });
    }

    // The optional development encoder is used only when producing the MP4.
    // Playback and all interactive animation stay local to the WPF window.
    private static void ExportFilm(int column=-1,bool dockOnly=false)
    {
        bool solo=column>=0;
        dockOnly|=solo;
        int width=solo?1080:1920,height=solo?1350:1080;
        int id=Catalog.Latest+column;
        string name=solo?$"{Catalog.Letters[id]}_{Catalog.Moves[id]}.mp4":
            (dockOnly?"半速开合_":"一镜到底_")+ExportTag+"_60fps.mp4";
        var file=Path.Combine(Dir,name);
        var start=new ProcessStartInfo("ffmpeg.exe")
        {
            UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardError=true
        };
        var local=Path.Combine(Environment.CurrentDirectory,".build","motion-encoder","imageio_ffmpeg","binaries");
        if(Directory.Exists(local))
            start.FileName=Directory.EnumerateFiles(local,"ffmpeg*.exe").FirstOrDefault()??start.FileName;
        foreach(string arg in new[]{"-nostdin","-hide_banner","-loglevel","error","-y",
            "-f","rawvideo","-pixel_format","bgra","-video_size",$"{width}x{height}","-framerate","60","-i","pipe:0",
            "-an","-c:v","libx264","-preset","veryfast","-crf","14","-threads","4","-pix_fmt","yuv420p",
            "-movflags","+faststart",file})
            start.ArgumentList.Add(arg);
        using var ffmpeg=Process.Start(start)??throw new IOException("无法启动视频编码器。");
        var errors=ffmpeg.StandardError.ReadToEndAsync();
        var pixels=new byte[width*height*4];
        try
        {
            var pipe=ffmpeg.StandardInput.BaseStream;
            int index=0;
            foreach(var (poses,time) in TakeFrames(dockOnly?120:60,dockOnly))
            {
                var frame=solo?Portrait(poses[column],time):TakeSheet(poses,time,dockOnly,true);
                if(dockOnly&&!solo&&index++==(Catalog.Latest==Catalog.CheckStroke?43:Catalog.Latest is Catalog.PixelWave or >=Catalog.Facet?48:Catalog.Latest==Catalog.PixelWing?31:Catalog.Latest>=Catalog.ArcLift?24:29))SaveImage("开合瞬间_"+ExportTag,frame);
                frame.CopyPixels(pixels,width*4,0);
                pipe.Write(pixels,0,pixels.Length);
            }
        }
        finally
        {
            ffmpeg.StandardInput.Close();
            ffmpeg.WaitForExit();
        }
        if(ffmpeg.ExitCode!=0)throw new IOException(errors.GetAwaiter().GetResult());
    }
}
