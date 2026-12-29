// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static partial class Program
{
    private static BitmapSource WheelShot(DockSurface dock)
    {
        dock.UpdateLayout();
        var shape=dock.Outline;
        var source=new Rect(shape.X+(shape.Width-68)/2,shape.Y+(shape.Height-120)/2,68,120);
        var visual=new DrawingVisual();
        using(var dc=visual.RenderOpen())
        {
            var target=new Rect(0,0,204,360);
            dc.DrawRectangle(Skin.ColorOf("#1F2022"),null,target);
            dc.DrawRectangle(new VisualBrush(dock){ViewboxUnits=BrushMappingMode.Absolute,
                Viewbox=source,Stretch=Stretch.Fill,AutoLayoutContent=false},null,target);
        }
        return PaintEmblem(visual,204,360);
    }
    private static byte[] WheelPixels(BitmapSource shot)
    {
        var pixels=new byte[shot.PixelWidth*shot.PixelHeight*4];
        shot.CopyPixels(pixels,shot.PixelWidth*4,0);return pixels;
    }
    private static void WheelChecks(bool preview)
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var host=new Window{ShowActivated=false,ShowInTaskbar=false,Opacity=0,
            WindowStyle=WindowStyle.None,AllowsTransparency=true,SizeToContent=SizeToContent.WidthAndHeight};
        var settings=new Settings{Left=true,Pinned=false,Position=.5,Palette=SkinKind.Knight};
        var skin=Skin.From(settings);
        using var dock=new DockSurface(null,skin);
        host.Content=dock;host.Show();
        void Show(int n,int unread=0,bool animate=true,bool open=false)
        {
            dock.SetBadge(skin.HandleFace(n,unread,true),n>0);
            dock.Present(new(0,0,DockSurface.Span,164),1,settings,open,animate);
            host.UpdateLayout();
        }
        RunningWheel Wheel()=>Nodes<RunningWheel>(dock).Single();
        void Tick(double dt){dock.Advance(dt);host.UpdateLayout();}
        byte[] Image()=>WheelPixels(WheelShot(dock));
        Show(2);
        Check(!dock.Rolling&&Wheel().Value==2,"first count is static");
        settings.IconsPaused=true;Show(3);
        Check(!dock.Rolling,"pause skips all digit motion");
        settings.IconsPaused=false;Show(2,0,false);
        Check(!dock.Rolling,"nonanimated presentation is immediate");
        if(Motion.Enabled)
        {
            var initial=Image();
            var box=dock.Outline;
            Show(3);
            Check(dock.Rolling&&!dock.Moving&&Wheel().Direction==1,"increment starts upward without a dock spring");
            Tick(.075);
            var moving=Image();
            Check(!initial.SequenceEqual(moving)&&dock.Outline==box&&Math.Abs(Wheel().Progress-.25)<.001,
                "first quarter changes pixels without moving the shell");
            Show(3,1);
            Check(dock.Rolling&&Math.Abs(Wheel().Progress-.25)<.001,"unread arrival keeps the phase");
            Tick(.12);
            var mixed=Image();
            Tick(.104);
            Check(dock.Rolling,"not cut short at 299 ms");
            Tick(.001);
            var final=Image();
            Check(!dock.Rolling&&mixed.Skip(273*204*4).SequenceEqual(final.Skip(273*204*4))&&
                !mixed.SequenceEqual(final),"only the white count moves and settles at 300 ms");
            Show(2,1);
            Check(Wheel().Direction==-1,"decrement rolls downward");
            Tick(.09);var before=Image();
            Show(3,1);
            Check(before.SequenceEqual(Image()),"interrupting with the starting value keeps the visible frame");
            Tick(.091);Check(!dock.Rolling&&Image().SequenceEqual(final),"reverse goes back to original pixels");
            Show(4,1);Tick(.08);Show(6,1);Tick(.03);Show(7,1);Tick(.09);Tick(.30);
            var burst=Image();Show(7,1,false);
            Check(!dock.Rolling&&burst.SequenceEqual(Image()),"rapid changes converge to latest value without replaying the queue");
            Show(8,1);Tick(.09);Show(8,1,true,true);
            Check(!dock.Rolling,"opening cancels the wheel");
            Show(4);Check(!dock.Rolling,"closing does not play stale counts");
            Show(3);Tick(.075);dock.Stop(true);Show(4);
            Check(!dock.Rolling,"withdrawal clears the count history");
            Show(0,7);Show(0,8);Show(2,8);
            Check(!dock.Rolling,"unread-only and re-entry do not manufacture a zero");
            Show(2,9);Check(!dock.Rolling,"unread-only update leaves the running row still");
            Show(3,9);Tick(.09);settings.IconsPaused=true;Show(4,9);
            Check(!dock.Rolling,"disabling animations settles an active wheel");
            settings.IconsPaused=false;
            foreach(var kind in SkinCatalog.All)
            {
                skin=new Skin(kind);dock.Restyle(skin);
                Show(9,2);var start=Image();var bounds=dock.Outline;
                Show(10,2);Tick(.12);var half=Image();
                Tick(.18);var end=Image();
                Show(10,2,false);
                Check(!dock.Rolling&&bounds==dock.Outline&&!half.SequenceEqual(start)&&!half.SequenceEqual(end)
                    &&end.SequenceEqual(Image()),kind+" 9 to 10, exact landing");
                Show(11,2);Tick(.13);
                static int Singles(Drawing d)=>d switch
                {
                    GlyphRunDrawing {GlyphRun.GlyphIndices.Count:1}=>1,
                    DrawingGroup group=>group.Children.Sum(Singles),
                    _=>0
                };
                Check(dock.Rolling&&Wheel().Value==11&&dock.Outline==bounds&&
                    Singles(VisualTreeHelper.GetDrawing(Wheel()))==3,kind+" one tens glyph plus incoming and outgoing units");
                Tick(.17);Show(99,2,false);Show(100,2);Tick(.09);
                bool capped=dock.Rolling&&Wheel().Value==100;
                Tick(.21);Show(104,2);
                Check(capped&&!dock.Rolling&&Nodes<TextBlock>(Wheel()).First().Text=="99+",kind+" 99+ does not retrigger");
            }
            if(preview)
            {
                skin=new Skin(SkinKind.Knight);dock.Restyle(skin);
                List<(BitmapSource image,double ms)> frames=[];
                var strip=Skin.Stack();
                Show(2);
                foreach(int n in new[]{3,2,9,10,9,2})
                {
                    var row=Skin.Line();
                    var start=WheelShot(dock);
                    frames.Add((start,700));
                    row.Children.Add(new Image{Source=start,Width=108,Height=360*108d/204});
                    Show(n);
                    for(int i=1;i<=15;i++)
                    {
                        Tick(.02);var frame=WheelShot(dock);
                        frames.Add((frame,20));
                        if(i is 1 or 3 or 5 or 7 or 9 or 11 or 13 or 15)
                            row.Children.Add(new Image{Source=frame,Width=108,Height=360*108d/204});
                    }
                    strip.Children.Add(row);
                }
                SaveAnimation(frames,"running-wheel.gif");
                SaveImage(strip,"running-wheel.png");
            }
        }
        host.Close();
        // Exercise the normal Tracker -> Overlay -> DockSurface path and its
        // actual composition callback, independent of the icon refresh cap.
        var model=Model();var opt=model.Options;
        opt.Palette=SkinKind.Knight;opt.IconFps=1;opt.Pinned=false;opt.Position=AwayFromPointer(opt);
        var one=TaskAt(0);var two=TaskAt(1);
        model.Apply(Snap([one]));
        using(var overlay=new Overlay(model,Skin.From(opt)))
        {
            overlay.Refresh();StepLoop(670);
            var live=Nodes<DockSurface>(app.Windows.OfType<Flyout>().Single()).Single();
            var logo=live.Logo;
            model.Apply(Snap([one,two],Clock.Now));overlay.Refresh();overlay.Refresh(true);
            Check(live.Rolling==Motion.Enabled&&!live.Moving&&logo==live.Logo,"live handle reuses its logo");
            StepLoop(125);
            Check(live.Rolling==Motion.Enabled,"composition progresses even at 1 FPS icon setting");
            StepLoop(370);
            Check(!live.Rolling&&!live.Moving&&Nodes<RunningWheel>(live).Single().Value==2,"composition settles on live handle");
        }
        app.Shutdown();
        Console.WriteLine("Total "+passed);
    }
}
