// SPDX-License-Identifier: MPL-2.0
using ALsTaskPulse;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static partial class Program
{
    private static void HoverChecks()
    {
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var data=Model();
        var opt=data.Options;opt.Rows=4;opt.Position=.39;
        var rowA=TaskAt(1) with{Name="为首页设计四组不同的图标方案",Project="ALsTaskPulse",Start=Clock.Now-4577000};
        var rowB=TaskAt(2) with{Name="检查列表展开、收起和切换标签时的过渡效果是否连贯",Project="ALsTaskPulse",Start=Clock.Now-352000};
        var done=TaskAt(3,Phase.Completed,false) with{Name="完成导航图标的细节调整",Project="DemoBoard",End=Clock.Now-137000};
        data.Apply(Snap([rowA,rowB,done]));
        static void Enter(Button row)=>row.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice,Environment.TickCount){RoutedEvent=UIElement.MouseEnterEvent});
        static void Leave(Button row)=>row.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice,Environment.TickCount){RoutedEvent=UIElement.MouseLeaveEvent});
        foreach(var kind in Enum.GetValues<SkinKind>())
        {
            var tag=kind.ToString().ToLowerInvariant();
            bool left=kind is SkinKind.Jade or SkinKind.Orbit or SkinKind.Carbon or SkinKind.Sand;
            opt.Palette=kind;opt.Left=left;
            var skin=Skin.From(opt);var ui=new Views(data,skin);
            skin.Icons.Configure(true,opt);
            var host=new Flyout();
            IsolateSyntheticHover(host);
            using var dock=new DockSurface(host,skin);
            var view=ui.CreateDrawer(true);view.Update(false,800);
            var monitor=Desktop.ScreenFor(opt);double scale=Desktop.Scale(monitor);
            dock.SetList(view,skin);dock.Present(monitor.WorkingArea,scale,opt,true,false);
            StepLoop(120);
            var a=Nodes<Views.LiveRow>(host).Single(b=>Equals(b.Tag,rowA.Id));
            var b=Nodes<Views.LiveRow>(host).Single(b=>Equals(b.Tag,rowB.Id));
            var c=Nodes<Views.TaskButton>(host).Single(b=>b.Tag is Notice);
            bool Clear(Views.TaskButton row)
            {
                for(DependencyObject? t=row.Time;t!=null&&t!=row;t=VisualTreeHelper.GetParent(t))
                    if(t is UIElement e&&(!e.IsVisible||e.Opacity!=1))return false;
                return !Nodes<TextBlock>(row).Any(x=>x.Text=="\uE76C");
            }
            var edge=a.Time.TranslatePoint(new Point(a.Time.ActualWidth,0),host);
            Enter(a);StepLoop(15);Leave(a);StepLoop(24);
            Check(ui.Details.Visible==null&&a.ToolTip==null&&Clear(a),$"{tag}: a quick pass does not create a popup or change the timer");
            void Open(Views.TaskButton row)
            {
                // The desktop is shared. Production hover deliberately ignores
                // enter events while either physical mouse button is down.
                long until=Environment.TickCount64+5000;
                while(Mouse.LeftButton==MouseButtonState.Pressed||Mouse.RightButton==MouseButtonState.Pressed)
                {
                    if(Environment.TickCount64>until)throw new TimeoutException($"{tag}: waiting for mouse release");
                    StepLoop(20);
                }
                Enter(row);
                ui.Details.ShowCurrent();
                bool opened=ui.Details.Visible?.PlacementTarget==row;
                StepLoop(195);
                if(!opened||ui.Details.Visible?.PlacementTarget!=row)
                    throw new InvalidOperationException($"{tag}: missing hover for {row.GetType().Name}, opened={opened}, "+
                        $"visible={row.IsVisible}, enabled={row.IsHitTestVisible}, pointerOver={row.IsMouseOver}");
            }
            Open(a);
            var end=a.Time.TranslatePoint(new Point(a.Time.ActualWidth,0),host);
            Check(a.Highlight.Opacity==1&&Clear(a)&&Math.Abs(edge.X-end.X)<.01&&a.Time.Text.Count(x=>x==':')==2,
                $"{tag}: highlighted row keeps its original hours, minutes and seconds at the same position "+
                $"(opacity {a.Highlight.Opacity:F5}, clear {Clear(a)}, x {edge.X:F3} -> {end.X:F3}, time {a.Time.Text})");
            var before=a.Time.Text;a.UpdateTime(Clock.Now+4100);StepLoop(35);
            Check(a.Time.Text!=before&&Clear(a),$"{tag}: elapsed time still advances while highlighted");
            var popup=ui.Details.Visible!;
            bool Contains(string name)=>Nodes<TextBlock>(popup.Child).Any(t=>t.Text==name);
            Check(popup.IsOpen&&!popup.IsHitTestVisible&&!popup.Focusable&&Contains(rowA.Name)&&Contains(rowA.Project)&&Contains("进行中")&&
                Contains("单击打开聊天")&&Contains("右键收回面板"),
                $"{tag}: running detail card explains how to retract the drawer");
            Rect Panel()=>new(dock.PointToScreen(dock.Outline.TopLeft),dock.PointToScreen(dock.Outline.BottomRight));
            Rect Card()
            {
                if(popup.Child is not Border{Child:Border card})throw new Exception("Missing detail surface");
                return new Rect(card.PointToScreen(new()),card.PointToScreen(new(card.ActualWidth,card.ActualHeight)));
            }
            void Sample(string suffix)
            {
                var panel=Panel();var card=Card();
                var bounds=Rect.Union(panel,card);bounds.Inflate(26*scale,28*scale);
                var visual=new DrawingVisual();
                using(var dc=visual.RenderOpen())
                {
                    var bg=Skin.ColorOf(skin.Dark?"#334252":kind==SkinKind.Ink?"#E3DFDD":"#D6E3F4");
                    dc.DrawRectangle(bg,null,new Rect(0,0,bounds.Width/scale,bounds.Height/scale));
                    void Add(FrameworkElement content)
                    {
                        var size=content.RenderSize;
                        var surface=new RenderTargetBitmap((int)Math.Ceiling(size.Width*2),(int)Math.Ceiling(size.Height*2),192,192,PixelFormats.Pbgra32);
                        surface.Render(content);
                        var pt=content.PointToScreen(new Point());
                        dc.DrawImage(surface,new Rect((pt.X-bounds.X)/scale,(pt.Y-bounds.Y)/scale,surface.Width,surface.Height));
                    }
                    Add(host);Add((FrameworkElement)popup.Child);
                }
                var target=new RenderTargetBitmap((int)Math.Ceiling(bounds.Width/scale*1.5),(int)Math.Ceiling(bounds.Height/scale*1.5),144,144,PixelFormats.Pbgra32);
                target.Render(visual);
                var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(target));
                using var file=File.Create(Path.Combine(Dir,$"task-{tag}{suffix}.png"));enc.Save(file);
            }
            Console.WriteLine($"{tag} | panel {Panel()} | details {Card()}");
            Check(left?Card().Left>Panel().Right:Card().Right<Panel().Left,$"{tag}: details on the free side clear the entire panel");
            Sample("");
            Leave(a);Open(b);
            Check(ui.Details.Visible==popup&&Contains(rowB.Name)&&!Contains(rowA.Name)&&Clear(b)&&a.Highlight.Opacity==0,
                $"{tag}: switching rows reveals the full title of a truncated task");
            if(kind==SkinKind.Cloud)Sample("-long");
            Leave(b);Open(c);
            Check(Clear(c)&&c.Time.Text.Contains(':')&&Contains("已完成 · 未读")&&Contains(done.Name)&&Contains("右键同步 Codex 已读")&&data.Unread.Count==1,
                $"{tag}: completed row offers right-click without acknowledging on hover");
            if(kind is SkinKind.Cloud or SkinKind.Orbit||kind>=SkinKind.Mango)Sample("-done");
            Leave(c);StepLoop(180);
            Check(ui.Details.Visible==null&&popup.Child==null&&popup.PlacementTarget==null&&c.Highlight.Opacity==0,
                $"{tag}: mouse leave drops the card and restores the row");
            if(kind==SkinKind.Cloud)
            {
                foreach(double pos in new[]{0d,1d})
                {
                    opt.Position=pos;dock.Present(monitor.WorkingArea,scale,opt,true,false);StepLoop(80);
                    Views.TaskButton row=pos==0?b:c;
                    Open(row);
                    Check(Card().Top>=monitor.WorkingArea.Top&&Card().Bottom<=monitor.WorkingArea.Bottom&&Card().Right<Panel().Left,
                        $"clamp to work area at dock position {pos}");
                    Leave(row);
                }
                opt.Position=.39;
                Open(a);
                a.RaiseEvent(new MouseWheelEventArgs(Mouse.PrimaryDevice,Environment.TickCount,-120){RoutedEvent=UIElement.PreviewMouseWheelEvent});
                Check(ui.Details.Visible==null,"scrolling closes details");
                Leave(a);Open(b);b.IsHitTestVisible=false;
                Check(ui.Details.Visible==null,"retiring a row hides its popup");
            }
            host.Close();StepLoop(40);
        }
        Check(app.Windows.Count==0,"all hover test windows released");
        Console.WriteLine("Total "+passed);
    }
}
