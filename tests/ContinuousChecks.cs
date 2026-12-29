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
    private static void ContinuousChecks(bool preview,System.Drawing.Rectangle work,Chat[] sample,
        Func<Settings,Chat[],bool,DockSurface> build,Func<DockSurface,BitmapSource> render)
    {
        MotionPreset[] modes=[MotionPreset.ArcLift,MotionPreset.GlidePlane,MotionPreset.PulseBanner,MotionPreset.QuarterTurn];
        foreach(bool left in new[]{false,true})
        foreach(var (smallWidth,smallHeight) in new[]{(42,84),(50,110),(42,40),(50,40)})
        {
            bool ok=true;
            double lastAngle=Math.PI*.5;
            var small=new Rect(left?1:work.Width-smallWidth-1,0,smallWidth,smallHeight);
            var page=new Rect(left?10:work.Width-310,4,300,395);
            for(int step=0;step<=240;step++)
            {
                var f=DockTransition.QuarterFrame(small,page,step/240d,left,work.Height);
                var transform=f.Transform;
                double angle=Math.Atan2(transform.M12,transform.M11);
                var actual=Rect.Transform(new Rect(0,0,f.Length,f.Depth),transform);
                ok&=Math.Abs(transform.Determinant-1)<1e-9&&angle<=lastAngle+1e-9&&angle>=0&&
                    Math.Abs(actual.X-f.Bounds.X)<1e-8&&Math.Abs(actual.Y-f.Bounds.Y)<1e-8&&
                    Math.Abs(actual.Width-f.Bounds.Width)<1e-8&&Math.Abs(actual.Height-f.Bounds.Height)<1e-8&&
                    actual.Left>=-1e-8&&actual.Right<=work.Width+.00001&&actual.Top>=-1e-8&&actual.Bottom<=work.Height;
                if(step==0)ok&=Math.Abs(angle-Math.PI*.5)<1e-8&&Math.Abs(actual.Width-small.Width)<1e-8;
                if(step==96)ok&=angle is >.21 and <.51&&f.Length>232&&f.Depth<75;
                if(step==240)ok&=angle==0&&actual==page;
                lastAngle=angle;
            }
            Check(ok,$"CK {smallWidth}x{smallHeight} left={left}: quarter turn, projected limits and no reverse spin");
        }
        var settings=modes.Select(m=>new Settings{Animation=m,Rows=3,Pinned=false,Position=.5,Palette=SkinKind.Cloud}).ToArray();
        static void Settle(DockSurface dock)
        {
            for(int i=0;dock.Moving&&i<140;i++)dock.Advance(.012);
        }
        static int[] Pixels(BitmapSource bmp)
        {
            int[] pixels=new int[bmp.PixelWidth*bmp.PixelHeight];
            bmp.CopyPixels(pixels,bmp.PixelWidth*4,0);return pixels;
        }
        if(preview&&Motion.Enabled)
        {
            foreach(var skin in new[]{SkinKind.Cloud,SkinKind.Knight,SkinKind.WingedHeart})
            {
                var docks=settings.Select(o=>{o.Palette=skin;return build(o,sample,false);}).ToArray();
                List<(BitmapSource image,double ms)> frames=[];
                foreach(bool open in new[]{true,false})
                {
                    for(int i=0;i<docks.Length;i++)docks[i].Present(work,1,settings[i],open,true);
                    for(int j=1;j<=40;j++)
                    {
                        var board=new DrawingVisual();
                        using(var dc=board.RenderOpen())
                        {
                            dc.DrawRectangle(Skin.ColorOf("#E2EAF6"),null,new Rect(0,0,work.Width*docks.Length,work.Height+44));
                            for(int i=0;i<docks.Length;i++)
                            {
                                var dock=docks[i];
                                dock.Advance(.02);
                                var title=new FormattedText(modes[i].Name(),System.Globalization.CultureInfo.CurrentCulture,
                                    FlowDirection.LeftToRight,new Typeface(Skin.Font,FontStyles.Normal,FontWeights.SemiBold,
                                    FontStretches.Normal),18,Skin.ColorOf("#172B48"),1);
                                dc.DrawText(title,new(i*work.Width+(work.Width-title.Width)/2,15));
                                dc.DrawImage(render(dock),new Rect(i*work.Width,44,work.Width,work.Height));
                            }
                        }
                        var shot=new RenderTargetBitmap(work.Width*docks.Length,work.Height+44,96,96,PixelFormats.Pbgra32);
                        shot.Render(board);shot.Freeze();
                        frames.Add((shot,j==40?550:40));
                        if(open&&j is 3 or 6 or 9 or 11 or 14 or 16 or 19 or 22 or 27 or 40)
                        {
                            var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(shot));
                            using var stream=File.Create(Path.Combine(Dir,$"continuous-{skin}-{j}.png"));enc.Save(stream);
                        }
                    }
                }
                SaveAnimation([..frames.Skip(8),..frames.Take(8)],$"continuous-{skin}.gif");
                foreach(var d in docks)d.Dispose();
            }
        }
        foreach(var o in settings)
        {
            var mode=o.Animation;
            o.SetRate(1.35);o.Palette=SkinKind.Cloud;
            var store=new Store(Path.Combine(Dir,"motion-"+mode));
            o.DeletedMotions=[MotionPreset.Funnel];
            store.Save("settings.json",o);store.Flush();
            var read=new Store(store.DirectoryPath).Load<Settings>("settings.json");read.Validate();
            Check(read.Animation==mode&&read.Rate==1.35&&read.DeletedMotions!.SetEquals([MotionPreset.Funnel]),
                $"{mode}: stable ID, rate and existing hidden preset survive save/load");
            foreach(var palette in Enum.GetValues<SkinKind>())
            {
                o.Palette=palette;
                foreach(bool left in new[]{true,false})
                {
                    o.Left=left;
                    using var dock=build(o,sample,false);
                    var start=dock.Outline;var initial=Pixels(render(dock));
                    dock.Present(work,1,o,true,true);
                    dock.Advance(.2);
                    var midway=dock.Outline;
                    int[] pixels=Pixels(render(dock));
                    int filled=pixels.Count(n=>(uint)n>>24>150);
                    bool ok=!Motion.Enabled||midway.Width is >170 and <297&&filled>14000;
                    var before=(dock.Progress,dock.Velocity,midway);
                    dock.Present(work,1,o,false,true);
                    ok&=!Motion.Enabled||before==(dock.Progress,dock.Velocity,dock.Outline);
                    dock.Advance(.035);
                    dock.Present(work,1,o,true,true);
                    Settle(dock);
                    var final=Pixels(render(dock));
                    ok&=!dock.Moving&&dock.Open&&dock.Outline.Width==300&&
                        Nodes<Views.LiveRow>(dock).Any(r=>r.IsHitTestVisible);
                    dock.Present(work,1,o,true,false);
                    ok&=final.SequenceEqual(Pixels(render(dock)));
                    dock.Present(work,1,o,false,true);
                    Settle(dock);
                    ok&=!dock.Moving&&!dock.Open&&start==dock.Outline&&initial.SequenceEqual(Pixels(render(dock)));
                    Check(ok,$"{mode}/{palette} left={left} active pixels={filled}, reverse, row hits and exact endpoints");
                }
            }
            foreach(bool unread in new[]{false,true})
            {
                o.Palette=SkinKind.Cloud;o.Position=unread?0:1;o.Left=unread;
                using var dock=build(o,unread?[sample[^1]]:Enumerable.Range(20,140).Select(i=>TaskAt(i)).ToArray(),true);
                var a=dock.Outline;
                bool stable=(!unread||a.Height==40)&&Nodes<Views.LiveRow>(dock).Count()<15;
                foreach(bool open in new[]{true,false})
                {
                    dock.Present(work,1,o,open,true);
                    for(int j=0;dock.Moving&&j<95;j++)
                    {
                        dock.Advance(1d/60);var box=dock.Outline;
                        stable&=box.Left>=0&&box.Right<=work.Width&&box.Top>=0&&box.Bottom<=work.Height;
                        if(j%6==0)render(dock);
                    }
                }
                Check(stable&&dock.Outline==a&&!dock.Moving,$"{mode}: unread-only={unread}, 140 tasks or single unread, screen bounds");
            }
        }
    }
}
