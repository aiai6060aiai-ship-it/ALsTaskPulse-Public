// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using static ALsTaskPulse.Skin;

namespace ALsTaskPulse;

// Both previews use the production dock and the same clock, with a private
// tracker so the sample cannot mark a real task read or open a conversation.
internal sealed class SkinSample:Grid,IDisposable
{
    private readonly Settings options=new(){Rows=3,Position=.5,Pinned=false,Left=true};
    private readonly Tracker tasks,examples;
    private readonly Grid stage=new(){Width=396,Height=450};
    private readonly DockSurface panel,handle;
    private readonly long now=Clock.Now;
    public SkinSample(Settings preferences)
    {
        Width=396;Height=450;ClipToBounds=true;IsHitTestVisible=false;
        KeyboardNavigation.SetTabNavigation(this,KeyboardNavigationMode.None);
        options.SetRate(preferences.Rate);
        options.IconSize=preferences.IconSize;
        options.Screen=preferences.Screen;options.FollowScreenRate=preferences.FollowScreenRate;
        options.IconFps=preferences.IconFps;options.IconsPaused=preferences.IconsPaused;
        tasks=new(options,new Journal{FirstSeen=now-3600000});
        tasks.Apply(new([
            new("1","检查页面布局","每周简报","1",Phase.Running,now-39000,0),
            new("2","整理会议纪要","团队日历","2",Phase.Running,now-138000,0),
            new("3","校对目录页","开发者手册","3",Phase.Running,now-265000,0),
            new("4","同步预览","每周简报","4",Phase.Running,now-333000,0),
            new("5","校对日期","团队日历","5",Phase.Running,now-453000,0),
            new("6","更新导航图标","DemoBoard","6",Phase.Completed,now-300000,now-60000,false)
        ],now,true,6));
        // The icon demo supplies its own failure toast below the drawer.
        examples=new(options,new Journal{FirstSeen=now-3600000,FailureSince=now,Pending={
            ["reply"]=new("reply",Signal.Input,"r",now-5000,["r"],"r"),
            ["approve"]=new("approve",Signal.Approval,"a",now-2000,["a"],"a")
        }});
        examples.Apply(new([
            new("r","确认展示尺寸","简报","r",Phase.Running,now-60000,0),
            new("a","允许写入文件","简报","a",Phase.Running,now-40000,0),
            new("live","检查页面布局","每周简报","live",Phase.Running,now-39000,0),
            new("done","更新导航图标","DemoBoard","done",Phase.Completed,now-300000,now-60000,false),
            new("err","导出预览图","团队日历","err",Phase.Failed,now-50000,now-10000)
        ],now,true,5));
        var skin=new Skin();
        panel=new(null,skin){HorizontalAlignment=HorizontalAlignment.Left,RenderTransform=new TranslateTransform(-4,0)};
        handle=new(null,skin){HorizontalAlignment=HorizontalAlignment.Left,RenderTransform=new TranslateTransform(327,0)};
        panel.VerticalAlignment=handle.VerticalAlignment=VerticalAlignment.Top;
        stage.Children.Add(panel);stage.Children.Add(handle);
        Children.Add(new Viewbox{Child=stage,StretchDirection=StretchDirection.DownOnly});
    }
    public void ShowSkin(SkinKind kind,bool icons=false)
    {
        options.Palette=kind;
        var skin=From(options);
        skin.Icons.Demo=icons;
        panel.Restyle(skin);handle.Restyle(skin);
        var views=new Views(icons?examples:tasks,skin);
        var drawer=views.CreateDrawer(true);
        drawer.Update(false,440);drawer.UpdateTime(now);
        panel.SetList(drawer,skin);
        panel.SetBadge(views.Handle(true),true);
        handle.SetBadge(views.Handle(true),true);
        if(stage.Children.Count>2)stage.Children.RemoveAt(2);
        int h=icons?(int)Math.Ceiling(drawer.Root.Height)+20:450;
        stage.Height=h;
        if(icons)
        {
            var toast=views.Toast(new("failure",Signal.Error,"err",now-10000,["err"],"err"));
            toast.HorizontalAlignment=HorizontalAlignment.Left;
            stage.Children.Add(Gap(toast,20,h));
            stage.Height+=Views.ToastHeight+10;
        }
        var rect=new System.Drawing.Rectangle(0,0,DockSurface.Span,h);
        panel.Present(rect,1,options,true,false);
        handle.Present(rect,1,options,false,false);
        skin.Icons.Configure(true,options);
        if(icons)panel.Notify(Signal.Input);
    }
    public void Dispose(){panel.Dispose();handle.Dispose();}
}

// The form keeps its own draft until Save, including any permanent
// removals already confirmed while the gallery was open.
internal sealed class SkinField:Border
{
    private readonly TextBlock name;
    private readonly Border mark=new(){Width=37,Height=30,CornerRadius=new(8)};
    public SkinSelection Value {get;private set;}
    public event Action? Changed;
    public SkinField(Skin skin,Settings options,Action browse)
    {
        Value=new(options);
        name=skin.Label("",13,skin.Text,true);
        Child=Row(Gap(mark,right:10),name,skin.Pill("管理皮肤",browse));
        Accept(Value);
    }
    public void Accept(SkinSelection selection)
    {
        Value=selection;
        var theme=new Skin(selection.Selected);
        name.Text=selection.Selected.Name();
        mark.Background=theme.Swatch;
        mark.Child=theme.Mark(26);
        Changed?.Invoke();
    }
}

internal sealed class SkinGallery:GalleryWindow<SkinKind>
{
    private readonly SkinSample sample;
    private readonly TextBlock previewTitle,state;
    private SkinKind previewKind;
    private bool icons;
    internal SkinGallery(Settings preferences,SkinSelection draft,bool nested,Action<SkinSelection> submit,
        Func<SkinKind,SkinKind,bool> savePurge)
        :base(draft,nested,"皮肤","简约","插画","中世纪","小丑","漫游","太空")
    {
        sample=new SkinSample(preferences);
        previewTitle=ui.Label("",15,ui.Text,true);
        state=ui.Label("",12,Muted);
        var mode=ui.Label("图标预览",12.5,ui.Blue,true);
        var replay=ui.Action(ui.Box(Line(ui.Icon("\uE72C",ui.Blue,13),Gap(ui.Label("重播",12.5,ui.Blue,true),5)),
            ui.Tint,8,new Thickness(10,6,10,6)),()=>sample.ShowSkin(previewKind,true),"重播图标动效");
        replay.Visibility=Visibility.Collapsed;
        replay.IsEnabled=!preferences.IconsPaused&&Motion.Enabled;
        ToolTipService.SetShowOnDisabled(replay,true);
        if(!replay.IsEnabled)replay.ToolTip=Motion.Enabled?"设置中的图标动画已关闭":"Windows 动画已关闭";
        var toggle=new Button();
        ui.Action(ui.Box(mode,ui.Tint,8,new Thickness(12,6,12,6)),ToggleMode,mode.Text,existing:toggle);
        void ToggleMode()
        {
            icons=!icons;
            replay.Visibility=icons?Visibility.Visible:Visibility.Collapsed;
            mode.Text=icons?"返回面板":"图标预览";
            toggle.ToolTip=mode.Text;
            System.Windows.Automation.AutomationProperties.SetName(toggle,mode.Text);
            sample.ShowSkin(previewKind,icons);
        }
        var caption=Row(previewTitle,new Grid(),Line(state,Gap(replay,10),Gap(toggle,8)));caption.Height=36;
        var right=Stack(Gap(caption,3,0,3,5),ui.Box(sample,ColorOf("#E7ECF4"),15));
        right.Width=396;
        Compose("\uE790",496,450,right,()=>submit(draft),savePurge:savePurge);
        Closed+=(_,_)=>sample.Dispose();
    }
    protected override string LabelFor(SkinKind id)=>id.Name();
    protected override string GroupFor(SkinKind id)=>id.Group();
    protected override UIElement BuildTiles(SkinKind[] shown)
    {
        // Keep the preview fixed while scrolling larger collections.
        int columns=shown.Length>24?5:4;
        var cards=new UniformGrid{Columns=columns,VerticalAlignment=VerticalAlignment.Top};
        bool compact=shown.Length>columns*5;
        foreach(var kind in shown)
        {
            var skin=new Skin(kind);
            var icon=skin.Box(skin.Mark(compact?34:39),skin.Swatch,12);icon.Width=52;icon.Height=compact?39:44;
            if(skin.Journey?.Paint.Dark==false||kind is SkinKind.Express or SkinKind.Polar or SkinKind.Silver or SkinKind.Cloud or SkinKind.Ink)
            {icon.BorderBrush=BorderColor;icon.BorderThickness=new(1);}
            var name=ui.Label(kind.Name(),13,ui.Text,true);name.HorizontalAlignment=HorizontalAlignment.Center;
            var label=new Viewbox{Child=name,Height=18,StretchDirection=StretchDirection.DownOnly};
            var card=Tile(kind,Stack(icon,Gap(label,top:compact?2:4)),compact?67:82);
            cards.Children.Add(card);
        }
        if(shown.Length<=columns*(compact?6:5))return cards;
        var scroll=new ScrollViewer{Content=cards,Height=450,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,CanContentScroll=false,Focusable=false};
        int selected=Array.IndexOf(shown,Selected);
        if(selected>=columns*6)scroll.Loaded+=(_,_)=>((FrameworkElement)cards.Children[selected]).BringIntoView();
        return scroll;
    }
    protected override void Preview(SkinKind id,bool deleted,bool play)
    {
        previewTitle.Text=id.Name();
        state.Text=deleted?"已删除 · 仅预览":IsOriginal(id)?"当前皮肤":"模拟任务预览";
        previewKind=id;
        sample.ShowSkin(id,icons);
    }
}
