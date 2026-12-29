// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static partial class Program
{
    private static void SymbolMotionChecks(bool preview)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var cfg=new Settings{Palette=SkinKind.Knight,IconFps=60};
        var seen=new HashSet<string>();
        foreach(var kind in SkinCatalog.All)
        {
            var skin=new Skin(kind);
            foreach(var state in new[]{Signal.Input,Signal.Approval,Signal.Error,Signal.Success})
            {
                var glyph=(StatusGlyph)skin.Symbol(state,toast:true).Child;
                const int side=48;
                byte[] Render(double phase)
                {
                    var visual=new DrawingVisual();
                    using(var dc=visual.RenderOpen())
                    {
                        dc.PushTransform(new TranslateTransform(8,8));
                        glyph.Paint(dc,new Size(32,32),phase);
                        dc.Pop();
                    }
                    var bitmap=new RenderTargetBitmap(side,side,96,96,PixelFormats.Pbgra32);bitmap.Render(visual);
                    var data=new byte[side*side*4];bitmap.CopyPixels(data,side*4,0);
                    return data;
                }
                var initial=Render(0);var signatures=new List<int>();
                int max=0;bool inside=true;
                for(int i=1;i<16;i++)
                {
                    var data=Render(i/16d);int delta=0;
                    for(int k=0;k<data.Length;k+=4)
                    {
                        if(Math.Abs(data[k+3]-initial[k+3])>25||Math.Abs(data[k]-initial[k])>25||
                            Math.Abs(data[k+1]-initial[k+1])>25||Math.Abs(data[k+2]-initial[k+2])>25)delta++;
                        if(data[k+3]>90&&(k/4%side<2||k/4%side>=side-2||k/4/side<2||k/4/side>=side-2))inside=false;
                    }
                    max=Math.Max(max,delta);signatures.Add(delta);
                }
                Check(inside&&max>=12&&initial.SequenceEqual(Render(1))&&seen.Add(string.Join(",",signatures)),
                    $"{kind} {state} independent pixel motion, contained and returns to rest (max={max}, inside={inside})");
            }
        }

        var theme=new Skin(SkinKind.Knight);
        var clock=theme.Icons;
        var pending=new StatusGlyph(theme,Signal.Input,36);
        var grant=new StatusGlyph(theme,Signal.Approval,36);
        var success=new StatusGlyph(theme,Signal.Success,32);
        var failed=new StatusGlyph(theme,Signal.Error,36,true);
        var holder=Skin.Line(pending,grant,success,failed,theme.Mark());
        var host=new Window{ShowActivated=false,ShowInTaskbar=false,Opacity=0,WindowStyle=WindowStyle.None,
            AllowsTransparency=true,SizeToContent=SizeToContent.WidthAndHeight,Content=holder};
        clock.Configure(false,cfg);host.Show();StepLoop(460);
        Check(!clock.Running&&clock.Playing==Motion.Enabled&&(!Motion.Enabled||pending.Phase>0)&&success.Phase==0,
            "waiting without a running task moves correspondence only, old results stay still");
        if(Motion.Enabled)
        {
            double p=pending.Phase;
            StepLoop(190);
            Check(pending.Phase>p&&grant.Phase>0&&failed.Phase>0,"staggered pending glyphs and one-shot notification");
            cfg.IconsPaused=true;clock.Configure(false,cfg);StepLoop(80);
            Check(!clock.Playing&&Nodes<StatusGlyph>(holder).All(g=>g.Phase==0),"pause immediately restores all symbols");
            cfg.IconsPaused=false;clock.Configure(false,cfg);StepLoop(300);
            Check(pending.Phase>0&&failed.Phase==0,"waiting resumes without replaying expired results");
            StepLoop(1900);
            long still=clock.FrameCount;
            StepLoop(175);
            Check(clock.Resting&&clock.FrameCount==still&&pending.Phase==0&&grant.Phase==0,
                "pending-only drawer sleeps between gestures without producing frames");
            StepLoop(2780);
            Check(!clock.Resting&&pending.Phase>0&&clock.FrameCount>still,"a second letter gesture wakes at the next interval");
            holder.Children.Remove(pending);holder.Children.Remove(grant);StepLoop(80);
            var gear=theme.HeaderButton("\uE713","设置",()=>{});
            holder.Children.Add(gear);StepLoop(80);
            var tool=Nodes<ToolGlyph>(gear).Single();
            clock.Replay(tool);StepLoop(175);
            Check(tool.Phase>0&&!clock.Running,"gear hover uses the status clock independently");
            StepLoop(510);
            Check(!clock.Playing&&tool.Phase==0,"controls are still after their short response");
            clock.Replay(success);StepLoop(220);
            Check(success.Phase>0&&!clock.Running,"hover replays one success without starting the header");
            StepLoop(1100);Check(!clock.Playing&&success.Phase==0,"one-shot drops subscription at the end");
            var old=new StatusGlyph(theme,Signal.Error,36,true);
            holder.Children.Add(old);StepLoop(530);
            Check(old.Phase>0,"a failure-only toast has its own performance interval");
            holder.Children.Remove(old);StepLoop(50);Check(!clock.Playing,"discarding the last toast releases the clock");
        }
        host.Close();clock.Pause();
        var sample=new SkinSample(cfg);
        var stage=new Border{Child=sample,Width=396,Height=450,Background=Skin.ColorOf("#E7ECF4")};
        var gallery=new Window{Width=406,Height=460,WindowStyle=WindowStyle.None,ShowActivated=false,
            ShowInTaskbar=false,AllowsTransparency=true,Opacity=0,Content=stage};
        gallery.Show();
        foreach(var kind in SkinCatalog.All)
        {
            sample.ShowSkin(kind,true);gallery.UpdateLayout();
            var status=Nodes<StatusGlyph>(sample).Where(g=>g.IsVisible).ToArray();
            Check(status.Select(g=>g.State).Distinct().Count()==4&&status.All(g=>g.Awake),
                kind+" demo has a live timeline for every status");
        }
        var last=Nodes<DockSurface>(sample).First().Icons;
        sample.ShowSkin(SkinKind.Knight,false);gallery.UpdateLayout();
        Check(!last.Playing&&!Nodes<StatusGlyph>(sample).Any(g=>g.Awake),"leaving the demo stops all four sample motions");
        if(preview&&Motion.Enabled)
        {
            sample.ShowSkin(SkinKind.Knight,true);gallery.UpdateLayout();
            var frames=new List<(BitmapSource image,double ms)>();
            var active=new HashSet<Signal>();
            var watch=Stopwatch.StartNew();double lastFrame=0;
            while(watch.Elapsed.TotalMilliseconds<6100)
            {
                double stamp=watch.Elapsed.TotalMilliseconds;
                var bitmap=new RenderTargetBitmap(495,563,120,120,PixelFormats.Pbgra32);
                bitmap.Render(stage);bitmap.Freeze();
                if(frames.Count>0)frames[^1]=(frames[^1].image,stamp-lastFrame);
                frames.Add((bitmap,40));lastFrame=stamp;
                foreach(var glyph in Nodes<StatusGlyph>(sample).Where(g=>g.Phase>0))active.Add(glyph.State);
                StepLoop(Math.Max(6,40-(int)(watch.Elapsed.TotalMilliseconds-stamp)));
            }
            Check(active.Count==4,"all sampled motions visible in live gallery playback");
            SaveAnimation(frames,"knight-motion.gif");
        }
        gallery.Close();sample.Dispose();
        if(preview)MotionSheets();
        app.Shutdown();
        Console.WriteLine("Total "+passed);
    }

    private static void MotionSheets()
    {
        int page=0;
        foreach(var group in SkinPages())
        {
            int w=568,h=46+group.Length*64;
            var skins=group.Select(kind=>new Skin(kind)).ToArray();
            var statuses=new[]{Signal.Input,Signal.Approval,Signal.Success,Signal.Error};
            var symbols=skins.Select(skin=>statuses.Select(state=>new StatusGlyph(skin,state,40,true)).ToArray()).ToArray();
            foreach(var skin in skins)skin.Icons.Demo=true;
            var frames=new List<(BitmapSource image,double ms)>();
            for(int frame=0;frame<153;frame++)
            {
                var sheet=new DrawingVisual();
                using(var dc=sheet.RenderOpen())
                {
                    void Text(string text,double x,double y,Brush color,double size=14)
                    {
                        var type=new Typeface(Skin.Font,FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal);
                        var label=new FormattedText(text,CultureInfo.CurrentUICulture,FlowDirection.LeftToRight,type,size,color,1);
                        dc.DrawText(label,new Point(x-label.Width/2,y-label.Height/2));
                    }
                    dc.DrawRectangle(Skin.ColorOf("#DFE8F6"),null,new Rect(0,0,w,h));
                    var labels=new[]{"主题","等待回复","等待授权","进行中","已完成","失败"};
                    for(int i=0;i<labels.Length;i++)Text(labels[i],i==0?79:111+i*82,20,Skin.ColorOf("#3F5377"));
                    for(int row=0;row<group.Length;row++)
                    {
                        var s=skins[row];int y=42+64*row;
                        dc.DrawRoundedRectangle(s.Paper,null,new Rect(6,y,w-12,61),10,10);
                        dc.DrawRoundedRectangle(s.Swatch,null,new Rect(14,y+7,47,47),9,9);
                        dc.PushTransform(new TranslateTransform(19.5,y+12));
                        s.DrawGlyph(dc,GlyphRole.Logo,new(36,36),0,frame*.04,true);dc.Pop();
                        Text(s.Kind.Name(),105,y+30,s.Text,14.5);
                        dc.PushTransform(new TranslateTransform(334,y+7));
                        if(s.Kind==SkinKind.Ink)
                        {
                            Text("01",23,23,s.Blue,23);
                            dc.PushTransform(new TranslateTransform(10,38));
                            s.DrawGlyph(dc,GlyphRole.Underline,new(25,4),0,frame*.04,true);
                            dc.Pop();
                        }
                        else if(s.Kind==SkinKind.Jade)
                        {
                            dc.PushTransform(new ScaleTransform(1.8,1.8));dc.PushTransform(new TranslateTransform(1.8,2.5));
                            s.DrawGlyph(dc,GlyphRole.Running,new(22,20),0,frame*.04,true);dc.Pop();dc.Pop();
                        }
                        else s.DrawGlyph(dc,GlyphRole.Running,new(46,46),0,frame*.04,true);
                        dc.Pop();
                        for(int j=0;j<4;j++)
                        {
                            int x=193+(j>=2?j+1:j)*82;
                            var glyph=symbols[row][j];
                            if(frame>0)glyph.Advance(.04);
                            if(j<2)dc.DrawRoundedRectangle(s.RequestShade,null,new Rect(x-31,y+5,62,51),10,10);
                            dc.PushTransform(new TranslateTransform(x-21,y+9));
                            glyph.Paint(dc,new Size(42,42),glyph.Phase);dc.Pop();
                        }
                    }
                }
                var bitmap=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
                bitmap.Render(sheet);bitmap.Freeze();frames.Add((bitmap,40));
                if(frame is 0 or 8 or 16 or 25 or 52 or 90 or 122)
                {
                    var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bitmap));
                    using var stream=File.Create(Path.Combine(Dir,$"motion-{page+1}-{frame}.png"));png.Save(stream);
                }
            }
            SaveAnimation(frames,$"motion-{++page}.gif");
        }
    }
}
