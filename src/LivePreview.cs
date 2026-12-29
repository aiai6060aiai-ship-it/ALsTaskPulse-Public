// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using static ALsTaskPulse.Skin;

namespace ALsTaskPulse;

// A separate, in-memory model drives the same controls and springs as the
// desktop. No native flyout, notification subscription or persistence.
internal sealed class LivePreview:Grid,IDisposable
{
    private const int StageHeight=492,StageWidth=DockSurface.Span+2*DockSurface.PreviewMargin;
    private readonly Settings sample=new(){Rows=2,Pinned=false,Position=.47};
    private readonly Tracker tasks;
    private readonly Chat[] chats;
    private readonly DockSurface surface;
    private readonly ToastSurface toast=new(StageWidth){VerticalAlignment=VerticalAlignment.Bottom,
        HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,0,0,16)};
    private readonly TextBlock selection;
    private readonly Border? badgeExample;
    private readonly Skin chrome;
    private readonly DispatcherTimer delay=new(DispatcherPriority.Background);
    private Skin palette;
    private Views views=null!;
    private Views.DrawerView drawer=null!;
    private Action? next;
    private bool expanded,removed,disposed,preferToast;
    internal bool Playing=>surface.Moving||toast.Moving||delay.IsEnabled;
    internal bool Disposed=>disposed;
    internal int Count=>tasks.Running.Count;

    public LivePreview(Skin chrome,Settings saved,double available,bool showBadge=false)
    {
        this.chrome=chrome;
        Width=364;VerticalAlignment=VerticalAlignment.Center;
        sample.Left=saved.Left;sample.Palette=saved.Palette;
        sample.IconSize=saved.IconSize;
        if(showBadge)
        {
            sample.Position=.42;
            badgeExample=new Border{VerticalAlignment=VerticalAlignment.Bottom,Height=100,Margin=new(17,0,17,0)};
        }
        sample.Animation=saved.Animation;sample.SetRate(saved.Rate);
        sample.Screen=saved.Screen;sample.IconsPaused=saved.IconsPaused;
        sample.IconFps=saved.TargetFps(DisplayRefresh.Read(Desktop.ScreenFor(saved)));
        var now=Clock.Now;
        tasks=new(sample,new Journal{FirstSeen=now-3600000});
        chats=[
            new("01","检查页面布局","每周简报","1",Phase.Running,now-42000,0),
            new("02","整理会议纪要","团队日历","2",Phase.Running,now-125000,0),
            new("03","校对目录页","开发者手册","3",Phase.Running,now-156000,0),
            new("04","更新导航图标","DemoBoard","4",Phase.Completed,now-970000,now-180000,false)
        ];
        tasks.Apply(new([..chats],now,true,4));
        palette=From(sample);
        surface=new DockSurface(null,palette){IsHitTestVisible=false,Focusable=false};
        KeyboardNavigation.SetTabNavigation(surface,KeyboardNavigationMode.None);
        surface.Settled=OnRest;
        toast.Settled=OnRest;
        delay.Tick+=Resume;
        Compose();

        var heading=Line(Gap(new Border{Background=chrome.Green,CornerRadius=new(4),Width=7,Height=7},right:8),
            chrome.Label("实时预览",13.5,chrome.Text,true));
        var tag=chrome.Label(Motion.Enabled?"模拟任务":"Windows 动画已关闭",12,chrome.Sub);
        var replay=Line(chrome.Icon("\uE768",chrome.Blue,12),Gap(chrome.Label("图标入场",12.5,chrome.Blue,true),left:5));
        var entry=chrome.Action(chrome.Box(replay,chrome.Tint,8,new Thickness(10,5,10,5)),PlayEntry,"图标入场");
        selection=chrome.Label("",12.5,chrome.Text,true);
        selection.HorizontalAlignment=HorizontalAlignment.Center;
        var scene=new Grid{IsHitTestVisible=false,Children={surface,toast},
            Clip=new RectangleGeometry(new Rect(0,0,StageWidth,StageHeight),15,15)};
        if(badgeExample!=null)scene.Children.Add(badgeExample);
        KeyboardNavigation.SetTabNavigation(scene,KeyboardNavigationMode.None);
        var background=new Border{
            CornerRadius=new(16),BorderThickness=new(1),BorderBrush=chrome.Edge,
            Background=Backdrop(chrome),Child=scene,Width=StageWidth+2,Height=StageHeight+2
        };
        var stage=new Viewbox{StretchDirection=StretchDirection.DownOnly,MaxHeight=Math.Clamp(available-125,160,StageHeight+2),
            Child=background,Stretch=Stretch.Uniform};
        var controls=new UniformGrid{Rows=1,Columns=4,Margin=new Thickness(-4,0,-4,0)};
        void Add(string label,string glyph,Action action)
        {
            FrameworkElement icon=glyph==""?LineIcon("M0,4 L8,4 M4,0 L4,8 M7,12 L15,12",chrome.Blue,14,1.6)
                :chrome.Icon(glyph,chrome.Blue,13);
            var face=Line(icon,Gap(chrome.Label(label,12.5,chrome.Blue,true),left:6));
            face.HorizontalAlignment=HorizontalAlignment.Center;
            var box=chrome.Box(face,chrome.Tint,9);box.Height=35;
            controls.Children.Add(Gap(chrome.Action(box,action,label),4,0,4,0));
        }
        Add("贴边开合","\uE8AB",PlayDock);
        Add("列表收放","\uE8FD",()=>PlayList(false));
        Add("任务增减","",()=>PlayList(true));
        Add("完成通知","\uEA8F",PlayToast);
        Children.Add(Stack(Gap(Row(Line(heading,Gap(tag,left:12)),new Grid(),entry),2,0,2,9),
            stage,Gap(selection,0,13,0,12),controls));
        AutomationProperties.SetName(this,"实时预览");
        Present(true,false);
    }
    private static Brush Backdrop(Skin chrome)
    {
        var background=new DrawingGroup();
        var baseColor=ColorOf(chrome.Dark?"#283344":chrome.Kind==SkinKind.Ink?"#E8E4DE":"#E3EAF6");
        var dot=ColorOf(chrome.Dark?"#326A94AA":"#26556892");
        using(var dc=background.Open())
        {
            dc.DrawRectangle(baseColor,null,new Rect(0,0,18,18));
            dc.DrawEllipse(dot,null,new Point(9,9),.82,.82);
        }
        return Motion.Freeze(new DrawingBrush(background){TileMode=TileMode.Tile,ViewportUnits=BrushMappingMode.Absolute,
            Viewport=new Rect(0,0,18,18)});
    }
    private void Compose()
    {
        palette.Icons.Configure(tasks.Running.Count>0,sample);
        var previous=drawer;
        views=new(tasks,palette);
        drawer=views.CreateDrawer(true);
        drawer.Update(expanded,StageHeight-30);
        if(previous!=null)drawer.Body.ContinueFrom(previous.Body);
        RefreshBadge();
        surface.SetList(drawer,palette);
        if(toast.Open)SetResult();
    }
    private void RefreshBadge()
    {
        surface.SetBadge(views.Handle(true),true);
        if(badgeExample==null)return;
        var face=palette.HandleFace(3,0);
        var label=chrome.Label($"贴边图标  {sample.IconSize} px",12,chrome.Dark?chrome.Sub:ColorOf("#485D79"));
        badgeExample.HorizontalAlignment=sample.Left?HorizontalAlignment.Left:HorizontalAlignment.Right;
        badgeExample.Child=sample.Left?Line(face,Gap(label,12)):Line(Gap(label,right:12),face);
    }
    public void SetIconSize(int size)
    {
        if(disposed||sample.IconSize==size)return;
        sample.IconSize=size;
        palette.IconSize=sample.IconSize;
        RefreshBadge();
        Present(surface.Open);
    }
    private void Present(bool open,bool animate=true,bool replayEntry=false)
    {
        if(badgeExample!=null)badgeExample.Visibility=Visibility.Hidden;
        surface.Present(new(0,0,DockSurface.Span,StageHeight),1,sample,open,animate,replayEntry);
        if(!surface.Moving)OnRest();
    }
    public void SetIcons(bool enabled,int fps)
    {
        if(disposed)return;
        sample.IconsPaused=!enabled;sample.IconFps=fps;
        palette.Icons.Configure(tasks.Running.Count>0,sample);
    }
    public void Update(MotionPreset motion,SkinKind kind,double rate,bool left,string label,bool animate)
    {
        if(disposed)return;
        bool repaint=sample.Palette!=kind,mirror=sample.Left!=left;
        sample.Animation=motion;sample.Palette=kind;sample.SetRate(rate);sample.Left=left;
        selection.Text=label+"   ·   "+sample.Rate.ToString("0.00")+"×";
        bool open=surface.Open;
        if(repaint)
        {
            palette=From(sample);
            surface.Restyle(palette);Compose();
        }
        else
        {
            palette.Icons.RowSpeed=sample.Rate;
            if(mirror)RefreshBadge();
        }
        // Retiming or changing the curve mid-flight continues from this
        // exact frame. A stationary sample gets one demonstration.
        toast.Present(toast.Open,sample);
        if(animate&&!Playing&&Motion.Enabled)
        {
            if(preferToast){Present(true);PlayToast();}
            else PlayDock();
        }
        else Present(open);
    }
    private void OnRest()
    {
        if(badgeExample!=null)
            badgeExample.Visibility=next==null&&!Playing&&!toast.Open&&surface.Open&&!expanded&&!removed?
                Visibility.Visible:Visibility.Hidden;
        if(next==null||Playing||disposed)return;
        delay.Interval=TimeSpan.FromMilliseconds(toast.Open?900:Math.Clamp(225/sample.Rate,145,380));
        delay.Start();
    }
    private void Resume(object? sender,EventArgs args)
    {
        delay.Stop();
        var step=next;next=null;
        if(!disposed)step?.Invoke();
    }
    private void PlayToast()
    {
        delay.Stop();next=null;preferToast=true;
        if(toast.Open){HideToast();return;}
        if(expanded||removed||!surface.Open||surface.Moving)
        {
            next=ShowToast;Restore();
        }
        else ShowToast();
    }
    private void ShowToast()
    {
        next=HideToast;
        SetResult();
        toast.Present(true,sample);
        surface.Notify(Signal.Success);
        OnRest();
    }
    private void SetResult()
    {
        var result=chats[3];
        toast.SetView(views.Toast(new(result.Key,Signal.Success,result.Id,result.End,[result.Id],result.Turn)));
    }
    private void HideToast()
    {
        surface.ClearNotification();
        toast.Present(false,sample);
        if(!toast.Moving)OnRest();
    }
    private void ResetDemo()
    {
        delay.Stop();next=null;preferToast=false;
        if(toast.Open)HideToast();
    }
    private void PlayEntry()
    {
        ResetDemo();
        next=Restore;
        Present(false,replayEntry:true);
    }
    private void PlayDock()
    {
        ResetDemo();
        if(!surface.Open)
        {
            next=null;Restore();return;
        }
        next=Restore;
        Present(false);
    }
    private void Restore()
    {
        if(expanded||removed)ChangeRows(false,false);
        else Present(true);
    }
    private void ChangeRows(bool unfold,bool fewer)
    {
        if(removed!=fewer)
        {
            removed=fewer;
            tasks.Apply(new([..chats.Skip(removed?1:0)],Clock.Now,true,4));
            surface.SetBadge(views.Handle(true),true);
        }
        expanded=unfold;
        drawer.Update(expanded,StageHeight-30,true);
        Present(true);
    }
    private void PlayList(bool count)
    {
        ResetDemo();
        if(count?removed:expanded){Restore();return;}
        next=Restore;
        ChangeRows(!count,count);
    }
    public void Dispose()
    {
        if(disposed)return;
        disposed=true;delay.Stop();delay.Tick-=Resume;next=null;
        surface.Dispose();toast.Dispose();
    }
}
