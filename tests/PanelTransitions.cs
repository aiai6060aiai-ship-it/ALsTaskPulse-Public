// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static partial class Program
{
    // Step the actual production surface at known sample times, independently
    // of monitor refresh rate. All tasks and settings here are test fixtures.
    private static void PanelTransitionChecks(bool preview,bool continuous=false)
    {
        _=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        const int width=DockSurface.Span,height=436;
        var work=new System.Drawing.Rectangle(0,0,width,height);
        var stage=StudioTasks();
        Chat[] example=[stage[0],stage[1],TaskAt(6) with{Name="校对目录页",Project="开发者手册",Start=now-265000},
            TaskAt(7) with{Name="整理会议纪要",Project="团队日历",Start=now-138000},
            TaskAt(8) with{Name="检查页面布局",Project="每周简报",Start=now-39000},stage[3]];
        DockSurface Make(Settings opt,Chat[] data,bool expanded=false)
        {
            var tracker=new Tracker(opt,new Journal{FirstSeen=now-50000});
            tracker.Apply(Snap(data));
            var skin=Skin.From(opt);
            var ui=new Views(tracker,skin);
            var dock=new DockSurface(null,skin);
            var page=ui.CreateDrawer(true);
            page.Update(expanded,height-16);
            dock.SetList(page,skin);
            dock.SetBadge(ui.Handle(true),tracker.Running.Count>0);
            dock.Present(work,1,opt,false,false);
            dock.Measure(new Size(width,height));
            dock.Arrange(new Rect(0,0,width,height));
            dock.UpdateLayout();
            return dock;
        }
        static BitmapSource RenderDock(DockSurface dock)
        {
            dock.UpdateLayout();
            var image=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
            image.Render(dock);
            image.Freeze();
            return image;
        }
        int Coverage(BitmapSource image,int x)
        {
            var col=new int[height];
            image.CopyPixels(new Int32Rect(x,0,1,height),col,4,0);
            return col.Count(v=>(uint)v>>24>160);
        }
        if(continuous)
        {
            ContinuousChecks(preview,work,example,(o,c,e)=>Make(o,c,e),RenderDock);
            Console.WriteLine("Total "+passed);
            return;
        }
        foreach(var mode in new[]{MotionPreset.Pixel,MotionPreset.Funnel})
        {
            var opt=new Settings{Rows=3,Pinned=false,Animation=mode,Palette=SkinKind.Cloud,Position=.5};
            opt.SetRate(1.35);
            var dir=Path.Combine(Dir,"roundtrip-"+mode);
            var store=new Store(dir);
            store.Save("settings.json",opt);store.Flush();
            var read=new Store(dir).Load<Settings>("settings.json");read.Validate();
            Check(read.Animation==mode&&(int)mode==(mode==MotionPreset.Pixel?15:16)&&read.Palette==SkinKind.Cloud&&read.Rate==1.35,
                $"{mode}: stable id and settings survive a fresh disk load");
            foreach(var palette in Enum.GetValues<SkinKind>())
            {
                opt.Palette=palette;
                bool ok=true;
                foreach(bool left in new[]{false,true})
                {
                    opt.Left=left;
                    using var dock=Make(opt,example);
                    dock.Present(work,1,opt,true,true);
                    dock.Advance(.16);
                    var frame=RenderDock(dock);
                    int near=Coverage(frame,left?58:width-59),far=Coverage(frame,left?229:width-230);
                    if(Motion.Enabled)
                        ok&=mode==MotionPreset.Pixel?near>far+60:far>near+60;
                    var before=(dock.Progress,dock.Velocity,dock.Outline);
                    dock.Present(work,1,opt,false,true);
                    if(Motion.Enabled)ok&=before==(dock.Progress,dock.Velocity,dock.Outline);
                    dock.Advance(.032);
                    dock.Present(work,1,opt,true,true);
                    for(int j=0;j<90&&dock.Moving;j++)dock.Advance(1d/60);
                    ok&=!dock.Moving&&dock.Outline.Size==new Size(300,palette.IsGilded()||palette is SkinKind.Ghost or SkinKind.RoyalSeal?420:395)&&Coverage(RenderDock(dock),width/2)>380;
                    dock.Present(work,1,opt,false,false);
                    ok&=!dock.Moving&&dock.Outline.Width==BadgeWidth(dock)&&Coverage(RenderDock(dock),width/2)==0;
                    if(!ok)Console.WriteLine($"mode={mode}, palette={palette}, left={left}, alpha spans={near}/{far}, outline={dock.Outline}");
                }
                Check(ok,$"{mode} / {palette}: mirrored shape, reversal, full panel and immediate close");
            }
            foreach(bool unread in new[]{true,false})
            {
                opt.Position=unread?0:1;opt.Left=unread;
                using var dock=Make(opt,unread?[stage[3]]:Enumerable.Range(10,140).Select(i=>TaskAt(i)).ToArray(),true);
                var handle=dock.Outline;
                bool stable=(!unread||handle.Height==40)&&Nodes<Views.LiveRow>(dock).Count()<15;
                foreach(bool open in new[]{true,false})
                {
                    dock.Present(work,1,opt,open,true);
                    for(int j=0;j<90&&dock.Moving;j++)
                    {
                        dock.Advance(1d/60);
                        var box=dock.Outline;
                        stable&=box.Left>=0&&box.Right<=width&&box.Top>=0&&box.Bottom<=height;
                        if(j==9)RenderDock(dock);
                    }
                }
                Check(stable&&!dock.Moving&&dock.Outline==handle,$"{mode}: {(unread?"40 DIP unread-only handle at top":"140 tasks at bottom with virtualized rows")} stays inside the work area");
            }
        }
        if(preview&&Motion.Enabled)
        {
            var a=new Settings{Animation=MotionPreset.Pixel,Palette=SkinKind.Cloud,Position=.5,Rows=3,Pinned=false};
            var b=new Settings{Animation=MotionPreset.Funnel,Palette=SkinKind.Cloud,Position=.5,Rows=3,Pinned=false};
            using var o=Make(a,example);
            using var p=Make(b,example);
            List<(BitmapSource image,double ms)> frames=[];
            foreach(bool opening in new[]{true,false})
            {
                o.Present(work,1,a,opening,true);p.Present(work,1,b,opening,true);
                for(int i=1;i<=26;i++)
                {
                    o.Advance(.02);p.Advance(.02);
                    var board=new DrawingVisual();
                    using(var dc=board.RenderOpen())
                    {
                        dc.DrawRectangle(Skin.ColorOf("#DFE8F8"),null,new Rect(0,0,width*2,height+50));
                        dc.DrawLine(new Pen(Brushes.White,1),new Point(width,18),new Point(width,height+28));
                        void Column(int x,string label,DockSurface dock)
                        {
                            var title=new FormattedText(label,System.Globalization.CultureInfo.CurrentCulture,FlowDirection.LeftToRight,
                                new Typeface(Skin.Font,FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal),19,
                                Skin.ColorOf("#172B48"),1);
                            dc.DrawText(title,new Point(x+(width-title.Width)/2,17));
                            dc.DrawImage(RenderDock(dock),new Rect(x,50,width,height));
                        }
                        Column(0,"O   像素拼合",o);Column(width,"P   弧面收放",p);
                    }
                    var shot=new RenderTargetBitmap(width*2,height+50,96,96,PixelFormats.Pbgra32);
                    shot.Render(board);shot.Freeze();
                    frames.Add((shot,i==26?600:40));
                    if(i is 5 or 8 or 11 or 25)
                    {
                        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(shot));
                        using var stream=File.Create(Path.Combine(Dir,$"op-{opening}-{i}.png"));enc.Save(stream);
                    }
                }
            }
            SaveAnimation([..frames.Skip(7),..frames.Take(7)],"dock-op.gif");
        }
        Console.WriteLine("Total "+passed);
    }
}
