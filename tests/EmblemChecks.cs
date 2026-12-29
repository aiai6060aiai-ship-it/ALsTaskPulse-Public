// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static partial class Program
{
    // Keep sheets to six samples or fewer. The new 2 s loops are captured
    // separately from the original 7.2 s emblems.
    private static SkinKind[][] SkinPages()=>SkinCatalog.All
        .GroupBy(k=>k==SkinKind.WingedAce?"纸牌":k.IsHeart()?"心动":k.Group())
        .SelectMany(group=>group.Chunk(group.Key=="中世纪"?6:5)).ToArray();

    private static void EmblemChecks(bool preview)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var pages=SkinPages();
        var kinds=pages.SelectMany(page=>page).ToArray();
        for(int j=0;j<pages.Length;j++)EmblemContact(pages[j],j+1);
        var unique=new HashSet<string>();
        foreach(var kind in kinds)
        {
            var skin=new Skin(kind);
            const int n=56;
            byte[] Render(double at,bool moving=true,bool header=false)
            {
                double size=skin.BadgeMarkSize;
                var visual=new DrawingVisual();
                using(var dc=visual.RenderOpen())
                {
                    dc.PushTransform(new TranslateTransform((n-size)/2,skin.BadgeMarkY-size/2+4));
                    skin.DrawGlyph(dc,GlyphRole.Logo,new(size,size),0,at,moving,inHeader:header);
                    dc.Pop();
                }
                var image=PaintEmblem(visual,n,n);
                var pixels=new byte[n*n*4];image.CopyPixels(pixels,n*4,0);
                return pixels;
            }
            double period=kind.IsJourney()?JourneyArt.Period:kind.IsBanner()?BannerArt.Period:kind==SkinKind.WingedAce?WingedAceArt.Period:kind.IsHeart()?HeartArt.Period:Skin.EmblemPeriod;
            if(kind==SkinKind.WingedAce)CheckCardRows(skin);
            if(kind==SkinKind.HeartRocket)CheckRocketFlight(skin);
            if(kind.IsBanner())CheckBadgeLayers(skin);
            else if(kind.IsJourney())
            {
                Check(Render(0,false).SequenceEqual(Render(0,false,true))&&
                    Render(period,header:true).SequenceEqual(Render(0,header:true)),
                    kind+" paused and looping header with a quiet folded badge");
            }
            else if(kind is not (SkinKind.HeartRocket or SkinKind.WingedAce))
                Check(Enumerable.Range(0,24).All(i=>Render(i*period/24).SequenceEqual(Render(i*period/24,header:true))),
                    kind+" reflections, motion lines and static details match the header throughout the cycle");
            var zero=Render(0);
            if(kind==SkinKind.Express)
            {
                // A third of a cycle brings the train back to the same horizontal
                // position. Sample inside the glass so carriage motion cannot pass this test.
                var later=Render(period/3);
                int y=(int)(4+skin.BadgeMarkY-skin.BadgeMarkSize*.08);
                int swept=Enumerable.Range(n/2-6,12).Count(x=>Math.Abs(zero[(y*n+x)*4]-later[(y*n+x)*4])>40);
                Check(swept>=3,"train reflections travel across the folded windshield");
            }
            Check(Render(1.9,false).SequenceEqual(Render(0,false))&&Render(period).SequenceEqual(zero),
                kind+" static pose and full period");
            int Step(byte[] a,byte[] b)
            {
                int delta=0;
                for(int i=0;i<a.Length;i++)delta+=Math.Abs(a[i]-b[i]);
                return delta;
            }
            foreach(int fps in new[]{120,300,360})
            {
                double tick=1d/fps;
                var last=Render(period-tick);
                int seam=Step(last,zero);
                int neighbor=Step(Render(period-2*tick),last)+Step(zero,Render(tick));
                Check(seam<=neighbor*1.5+1400,$"{kind} {fps} FPS wrap step {seam}, adjacent steps {neighbor}");
            }
            var signature=new List<int>();
            bool fits=true;
            int x0=n,y0=n,x1=0,y1=0;
            double featherLow=0,featherHigh=n;
            int rigid=0;
            for(int i=0;i<90;i++)
            {
                var data=Render(i*period/90);int changed=0,red=0,sumY=0;
                for(int k=0;k<data.Length;k+=4)
                {
                    int x=k/4%n,y=k/4/n;
                    if(data[k+3]>78)
                    {
                        x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);
                        int edge=skin.Story?25:21;
                        if(x<n/2-edge+1||x>=n/2+edge-1||y<=4||y>=4+skin.BadgeMarkY+skin.BadgeMarkSize*.5+2)fits=false;
                        if(kind==SkinKind.Knight&&x<=17&&data[k+2]>data[k]+72){red++;sumY+=y;}
                    }
                    if(Math.Abs(data[k]-zero[k])>24||Math.Abs(data[k+1]-zero[k+1])>24||
                       Math.Abs(data[k+2]-zero[k+2])>24||Math.Abs(data[k+3]-zero[k+3])>24)
                    {
                        changed++;
                        if(kind==SkinKind.Knight&&x>=30&&y>=24)rigid++;
                    }
                }
                if(red>0)
                {
                    featherHigh=Math.Min(featherHigh,(double)sumY/red);
                    featherLow=Math.Max(featherLow,(double)sumY/red);
                }
                signature.Add(changed);
            }
            Check(fits,$"{kind} visible silhouette ({x0},{y0})..({x1},{y1}) stays inside count clearance");
            Check(signature.Max()>=16&&signature.Distinct().Count()>=9&&unique.Add(string.Join(",",signature)),
                $"{kind} independent motion at badge size, peak changed pixels {signature.Max()}");
            if(kind==SkinKind.Knight)
            {
                Check(featherLow-featherHigh>3,$"plume excursion {featherLow-featherHigh:F2} logical pixels");
                Check(rigid==0,"steel visor stays locked throughout both gusts and lulls");
            }
        }
        if(preview)for(int j=0;j<pages.Length;j++)EmblemMovie(pages[j],j+1);
        app.Shutdown();
        Console.WriteLine("Total "+passed);
    }

    private static void CheckRocketFlight(Skin skin)
    {
        // Track white clouds outside the hull. The side fins and blue speed
        // lines must not count as cloud motion, nor should the header star.
        const int n=96,steps=100;
        foreach(bool header in new[]{false,true})
        {
            int low=n,high=0;
            double?[] last=[null,null];
            int[] moving=[0,0];
            bool downward=true;
            for(int i=0;i<=steps;i++)
            {
                var v=new DrawingVisual();
                using(var dc=v.RenderOpen())
                    skin.DrawGlyph(dc,GlyphRole.Logo,new(n,n),0,i*HeartArt.Period/steps,true,inHeader:header);
                var pixels=new byte[n*n*4];
                PaintEmblem(v,n,n).CopyPixels(pixels,n*4,0);
                int tip=n;
                for(int side=0;side<2;side++)
                {
                    double mass=0,sum=0;
                    for(int y=0;y<n;y++)
                    for(int x=0;x<n/2;x++)
                    {
                        int k=4*(n*y+(side==0?x:n-1-x));
                        int red=pixels[k+2],alpha=pixels[k+3];
                        if(red>150&&red>pixels[k]+75)tip=Math.Min(tip,y);
                        if(x>=n/4||alpha<20||red<alpha*.95||pixels[k]<alpha*.95)continue;
                        mass+=alpha;sum+=y*alpha;
                    }
                    // A pass fades away before the next one enters at the top.
                    double? center=mass>20*255?sum/mass:null;
                    if(center is double current&&last[side] is double previous)
                    {
                        downward&=current>previous;
                        moving[side]++;
                    }
                    last[side]=center;
                }
                low=Math.Min(low,tip);high=Math.Max(high,tip);
            }
            string view=header?"header":"badge";
            Check(downward&&moving.All(count=>count>steps*.75),$"HeartRocket {view} clouds travel downward on both sides across the loop");
            Check(high<n/8&&high-low<=2,$"HeartRocket {view} holds the nose at cruising height ({low}..{high})");
        }
    }

    private static void CheckBadgeLayers(Skin skin)
    {
        // Window fills and the headlamp lens belong to the portrait. Count
        // those separately so a star cannot substitute for a missing window.
        static IEnumerable<Drawing> Layers(Drawing drawing)=>drawing is DrawingGroup group?
            group.Children.SelectMany(Layers):[drawing];
        bool IsLight(Drawing layer)=>skin.Kind switch
        {
            SkinKind.RedCastle=>layer is GeometryDrawing{Brush:LinearGradientBrush,Pen:null},
            SkinKind.GemMole=>layer is GeometryDrawing{Geometry:EllipseGeometry,Pen:null},
            _=>false
        };
        DrawingGroup Frame(double t,bool header)
        {
            var frame=new DrawingGroup();
            using var dc=frame.Open();
            skin.DrawGlyph(dc,GlyphRole.Logo,new(64,64),0,t,true,inHeader:header);
            return frame;
        }
        // Portrait only, plus the carved shield's shadow or the clockwork
        // head's second clip and two strokes for the turning key.
        int baseline=skin.Gilded?2:skin.Kind==SkinKind.ClockFool?4:1;
        bool steady=true,lit=false,matched=false;
        var poses=new HashSet<Rect>();
        var lights=new HashSet<int>();
        for(int i=0;i<84;i++)
        {
            double t=i*BannerArt.Period/84;
            var badge=Frame(t,false);
            var title=Frame(t,true);
            var b=badge.Bounds;
            poses.Add(new Rect(Math.Round(b.X,3),Math.Round(b.Y,3),Math.Round(b.Width,3),Math.Round(b.Height,3)));
            int shared=Layers(badge).Count(IsLight);
            lights.Add(shared);
            steady&=Layers(badge).Count()==baseline+shared&&Layers(title).Count(IsLight)==shared;
            if(Layers(title).Count()>baseline+shared)lit=true;
            else{matched=true;steady&=badge.Bounds==title.Bounds;}
        }
        Check(steady&&lit&&matched,skin.Kind+" only the header adds twinkling stars");
        // Check the entire gesture, including natural rests between hammer strikes.
        if(skin.Kind==SkinKind.RedCastle)
            Check(poses.Count==1&&lights.SetEquals([0,1,2,3]),"castle stays still while its three windows light in sequence");
        else
            Check(poses.Count>=10,skin.Kind+" badge animates independently of its stars");
        if(skin.Kind==SkinKind.GemMole)Check(lights.SetEquals([0,1]),"lamp lens still brightens in the folded badge");
    }

    private static void CheckCardRows(Skin skin)
    {
        // The 32 DIP symbol sits at the center of the 55 x 54 DIP row rail.
        const int w=55,h=54;
        int[] Render(int row,double t,bool moving=true)
        {
            var visual=new DrawingVisual();
            using(var dc=visual.RenderOpen())
            {
                dc.PushTransform(new TranslateTransform(12,11));
                skin.DrawGlyph(dc,GlyphRole.Running,new Size(32,32),row,t,moving);
                dc.Pop();
            }
            var data=new int[w*h];
            PaintEmblem(visual,w,h).CopyPixels(data,w*4,0);
            return data;
        }
        var traces=new HashSet<string>();
        for(int row=0;row<3;row++)
        {
            var sides=new List<char>();
            bool inside=true;
            for(int frame=0;frame<100;frame++)
            {
                int white=0,blue=0;
                var pixels=Render(row,frame*WingedAceArt.Period/100);
                for(int i=0;i<pixels.Length;i++)
                {
                    uint color=(uint)pixels[i];
                    if(color>>24<80)continue;
                    if(i%w<6||i%w>53||i/w<1||i/w>52)inside=false;
                    if(color==0xFFFFFFFF)white++;
                    if((color&255)>225&&((color>>16)&255)<50)blue++;
                }
                sides.Add(blue>white?'B':'A');
            }
            var still=Render(row,0);
            Check(inside&&sides[0]==(row<2?'B':'A')&&sides.Count(s=>s=='A') is >30 and <70&&
                traces.Add(new string(sides.ToArray())), $"WingedAce row {row+1} clears the trim and flips on its own beat");
            Check(still.SequenceEqual(Render(row,WingedAceArt.Period))&&still.SequenceEqual(Render(row,.63,false)),
                $"WingedAce row {row+1} loops and returns to the chosen pose when paused");
        }
    }
    private static BitmapSource PaintEmblem(Visual v,int w,int h)
    {
        var image=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
        image.Render(v);image.Freeze();
        return image;
    }
    private static void EmblemPng(BitmapSource image,string name)
    {
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));
        using var stream=File.Create(Path.Combine(Dir,name+".png"));png.Save(stream);
    }
    private static void EmblemContact(SkinKind[] group,int page)
    {
        double[] times=[0,.19,.59,.86,1.27,1.66,2.51,3.23,5.28,6.56];
        const int side=118;
        int w=side*times.Length,h=group.Length*side;
        var chart=new DrawingVisual();
        using(var dc=chart.RenderOpen())
        {
            dc.DrawRectangle(Skin.ColorOf("#E9EEF7"),null,new Rect(0,0,w,h));
            for(int j=0;j<group.Length;j++)
            {
                var s=new Skin(group[j]);
                for(int i=0;i<times.Length;i++)
                {
                    double x=i*side,y=j*side;
                    dc.DrawRoundedRectangle(s.Swatch,null,new Rect(x+2,y+2,side-4,side-4),12,12);
                    dc.PushTransform(new TranslateTransform(x+9,y+9));
                    s.DrawGlyph(dc,GlyphRole.Logo,new Size(100,100),0,times[i],i>0);
                    dc.Pop();
                }
            }
        }
        EmblemPng(PaintEmblem(chart,w,h),"emblem-review-"+page);
    }
    private static void EmblemMovie(SkinKind[] group,int page)
    {
        const int step=108,h=202;
        int w=step*group.Length+16;
        var cfg=new Settings{Pinned=false,Left=true,Position=.5,IconFps=120};
        var themes=group.Select(kind=>new Skin(kind)).ToArray();
        var host=new Grid();
        var docks=themes.Select(s=>
        {
            var dock=new DockSurface(null,s);
            dock.SetBadge(s.HandleFace(2,0,true),true);
            dock.Present(new(0,0,DockSurface.Span,142),1,cfg,false,false);
            host.Children.Add(dock);
            return dock;
        }).ToArray();
        var window=new Window{ShowActivated=false,ShowInTaskbar=false,Opacity=0,WindowStyle=WindowStyle.None,
            AllowsTransparency=true,SizeToContent=SizeToContent.WidthAndHeight,Content=host};
        window.Show();window.UpdateLayout();StepLoop(120);
        // Record actual settled DockSurface instances together. Neither the
        // sample counts nor the demo actions are stored in a desktop journal.
        var board=new DrawingVisual();
        using(var dc=board.RenderOpen())
        {
            dc.DrawRectangle(Skin.ColorOf("#EAF0F8"),null,new Rect(0,0,w,h));
            for(int j=0;j<group.Length;j++)
            {
                var dock=docks[j];
                double cx=8+step*(j+.5);
                var box=dock.Outline;
                double x=box.X+box.Width*.5,y=box.Y+box.Height*.5;
                var source=new VisualBrush(dock){ViewboxUnits=BrushMappingMode.Absolute,Viewbox=new Rect(x-33,y-52,66,104),
                    Stretch=Stretch.Fill,AutoLayoutContent=false};
                dc.DrawRectangle(source,null,new Rect(cx-49.5,5,99,156));
                var label=new FormattedText(group[j].Name(),CultureInfo.CurrentCulture,FlowDirection.LeftToRight,
                    new Typeface(Skin.Font,FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal),
                    15,Skin.ColorOf("#263B59"),1);
                dc.DrawText(label,new Point(cx-label.Width/2,174-label.Height/2));
            }
        }
        var frames=new List<(BitmapSource image,double ms)>();
        foreach(var s in themes)s.Icons.Configure(true,cfg);
        if(Motion.Enabled)
        {
            double duration=group.All(k=>k==SkinKind.WingedAce)?3*WingedAceArt.Period:
                group.All(k=>k.IsHeart())?3*HeartArt.Period:Skin.EmblemPeriod;
            double last=0;
            var watch=System.Diagnostics.Stopwatch.StartNew();
            while(frames.Count<Math.Round(duration*25)&&watch.Elapsed.TotalSeconds<duration+2)
            {
                double at=themes[0].Icons.Seconds;
                if(at>=duration)break;
                if(at>=frames.Count*.04)
                {
                    var snapshot=PaintEmblem(board,w,h);
                    if(frames.Count>0)frames[^1]=(frames[^1].image,1000*(at-last));
                    frames.Add((snapshot,40));last=at;
                }
                StepLoop(6);
            }
            frames[^1]=(frames[^1].image,(duration-last)*1000);
            Check(frames.Count>120&&docks.All(s=>s.Icons.FrameCount>120&&s.Logo.Opacity==1&&!s.Moving),
                $"group {page} recorded {frames.Count} frames of settled live badges");
            for(int j=0;j<group.Length;j++)
            {
                int cx=8+step*j+step/2;
                byte[] Pixels(BitmapSource bitmap,int y,int height)
                {
                    var pixels=new byte[88*height*4];
                    bitmap.CopyPixels(new Int32Rect(cx-44,y,88,height),pixels,88*4,0);
                    return pixels;
                }
                var top=Pixels(frames[0].image,12,73);
                var bottom=Pixels(frames[0].image,96,47);
                Check(frames.Any(f=>!Pixels(f.image,12,73).SequenceEqual(top))&&
                      frames.All(f=>Pixels(f.image,96,47).SequenceEqual(bottom)),
                    $"{group[j]} live emblem moves, number and lower trim remain locked");
            }
        }
        window.Close();foreach(var d in docks)d.Dispose();
        if(frames.Count>0)
        {
            EmblemPng(frames[14].image,"emblem-"+page);
            SaveAnimation(frames,"emblem-"+page+".gif");
        }
    }
}
