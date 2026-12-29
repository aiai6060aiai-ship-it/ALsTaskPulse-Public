// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Shell;
using System.Windows.Threading;
using static PulsePreview.Stage;

namespace PulsePreview;
internal sealed partial class Desk:Window
{
    public const int TopBar=66,BottomBar=82;
    public const double Total=High+TopBar+BottomBar;
    private const double Side=Wide-Rail;
    private readonly Canvas page=new(){Width=Wide,Height=Total,Background=Brushes.White};
    private readonly Canvas controls=new(){Width=Rail,Height=High,Background=Brushes.White};
    private readonly Canvas comparison=new(){Width=Wide,Height=High};
    private readonly Player model=new();
    private readonly Stage stage;
    private readonly List<UIElement> dynamic=[];
    private readonly Dictionary<string,Tile> actions=[];
    private readonly Stopwatch clock=Stopwatch.StartNew();
    private readonly DispatcherTimer undoMessage=new(){Interval=TimeSpan.FromSeconds(2)};
    private readonly RateSlider rate;
    private readonly Graphic selection;
    private string copyState="";
    private double lastTime;
    private const string TipColor="#475678";

    public Desk(bool preview=true)
    {
        Title="ALsTaskPulse · 动效预览 "+Catalog.Range(Catalog.Latest)+(Catalog.Latest==Catalog.PixelWave?" · 双向拼合版":"");
        Icon=Logo;
        Background=Brushes.White;
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        var work=SystemParameters.WorkArea;
        double k=Math.Min(1,Math.Min((work.Width-66)/Wide,(work.Height-62)/Total));
        Width=Wide*k;Height=Total*k;
        MinWidth=Math.Min(940,Width);MinHeight=Math.Min(586,Height);
        WindowStyle=WindowStyle.None;
        ResizeMode=ResizeMode.CanMinimize;
        WindowChrome.SetWindowChrome(this,new WindowChrome{CornerRadius=new CornerRadius(12),CaptionHeight=0,GlassFrameThickness=new Thickness(0),ResizeBorderThickness=new Thickness(0),UseAeroCaptionButtons=false});
        Content=new Viewbox{Child=page,Stretch=Stretch.Uniform};
        stage=new Stage(model);
        rate=new RateSlider(model);
        var top=Place(page,new Border{Width=Wide,Height=TopBar,Background=Brushes.White},0,0);
        top.MouseLeftButtonDown+=(_,e)=>{if(e.LeftButton==MouseButtonState.Pressed)DragMove();};
        Place(page,new Graphic(Wide,High,(d,w,h)=>d.Backdrop(w,h)),0,TopBar);
        Place(page,stage,0,TopBar);
        Place(page,controls,Side,TopBar);Place(page,comparison,0,TopBar);
        TopControls();
        Inspector();
        CompareControls();
        PlayerControls();
        selection=Place(page,new Graphic(420,50,(d,w,h)=>{
            if(copyState.Length==0)return;
            d.Shadow(2,2,w-4,h-4,14,5);
            d.Box(2,2,w-4,h-4,14,Deep);
            d.Text(copyState,w*.5,h*.5,13.8,"#FFFFFF",550,.5);
        }),Wide*.5-210,Total-BottomBar-65);
        undoMessage.Tick+=(_,_)=>{undoMessage.Stop();copyState="";selection.InvalidateVisual();};
        model.Updated+=Refresh;
        Refresh();
        PreviewKeyDown+=OnKeys;
        if(preview)
        {
            model.Loop=true;
            // Open straight into the same half-speed comparison as the short film.
            if(model.First>=Catalog.Quicksilver&&SystemParameters.ClientAreaAnimation)
            {
                model.DockOnly=true;
                model.Speed=.5;
                foreach(var pose in model.Poses)pose.Reset(Scene.Rest with{Open=false});
            }
            model.Switch(ViewMode.Motion);
            Loaded+=(_,_)=>{lastTime=clock.Elapsed.TotalSeconds;CompositionTarget.Rendering+=Tick;};
            Closed+=(_,_)=>{CompositionTarget.Rendering-=Tick;undoMessage.Stop();};
        }
    }
    private void Tick(object? sender,EventArgs e)
    {
        double current=clock.Elapsed.TotalSeconds;
        double dt=current-lastTime;
        if(WindowState==WindowState.Minimized){lastTime=current;return;}
        if(model.Paused){lastTime=current;return;}
        if(!model.Playing&&model.Poses.All(p=>p.Resting)&&dt<1d/24)return;
        lastTime=current;
        model.Advance(Math.Min(.06,dt));stage.InvalidateVisual();
    }
    private void OnKeys(object sender,KeyEventArgs e)
    {
        if(Keyboard.Modifiers==ModifierKeys.None&&
            (e.Key>=Key.A&&e.Key<=Key.Z||e.Key>=Key.D1&&e.Key<=Key.D4||e.Key>=Key.NumPad1&&e.Key<=Key.NumPad4))
        {
            int id=e.Key>=Key.A&&e.Key<=Key.Z?e.Key-Key.A+1:
                model.First+(e.Key>=Key.NumPad1?e.Key-Key.NumPad1:e.Key-Key.D1);
            model.SelectMotion(id,true);
            model.Switch(ViewMode.Mix);
            e.Handled=true;
        }
        else if(e.Key==Key.Space&&Keyboard.FocusedElement is not Tile){model.Play();e.Handled=true;}
        else if(e.Key==Key.Escape&&model.Playing){model.Reset();e.Handled=true;}
        else if(e.Key==Key.F5||e.Key==Key.R&&Keyboard.Modifiers==ModifierKeys.Control){model.DemoStart();e.Handled=true;}
        else if(e.Key==Key.C&&Keyboard.Modifiers==ModifierKeys.Control){Copy();e.Handled=true;}
    }
    private static T Place<T>(Canvas root,T child,double x,double y) where T:UIElement
    {
        Canvas.SetLeft(child,x);Canvas.SetTop(child,y);root.Children.Add(child);return child;
    }
    private Tile Add(Canvas root,string name,double x,double y,double w,double h,Action handler,Tile.Painter paint,string? hint=null)
    {
        var button=Place(root,new Tile(name,w,h,handler,paint),x,y);
        actions[name]=button;dynamic.Add(button);
        if(hint!=null)button.ToolTip=hint;
        return button;
    }
    private Graphic Label(Canvas root,double x,double y,double w,double h,Action<DrawingContext,double,double> draw)
    {
        var v=Place(root,new Graphic(w,h,draw),x,y);dynamic.Add(v);return v;
    }
    private static void ButtonFace(DrawingContext d,double w,double h,bool hot,string text,string? icon=null,bool solid=false,bool strong=false)
    {
        string fg=solid?"#FFFFFF":Deep;
        string bg=solid?(strong?(hot?"#37435C":Deep):(hot?"#5369FA":Primary)):(hot?"#EDF2FF":"#FFFFFF");
        d.Box(1,1,w-2,h-2,10,bg,solid?null:hot?"#BBC7F7":Rule);
        if(icon!=null)d.Icon(icon,w*.5-Format(text,13.5,fg,600).Width*.5-6,h/2,14.5,fg);
        d.Text(text,w*.5+(icon!=null?11:0),h*.5-.3,13.5,fg,600,.5);
    }
    private void TopControls()
    {
        Place(page,new Graphic(Wide,TopBar,(d,w,h)=>{
            d.Brand(23,17,32);d.Text("ALsTaskPulse",66,32,17,Deep,700);
            d.Box(184,4,426,58,11,"#EFF2F8");
            d.Box(625,11,320,44,13,"#EFF2F8");
            d.Line(0,h-.5,w,h-.5,Rule);
        }),0,0);
        int columns=(Catalog.Groups.Length+1)/2;
        for(int index=0;index<Catalog.Groups.Length;index++)
        {
            int first=Catalog.Groups[index];
            var group=Catalog.Range(first);
            int row=index/columns;
            double span=418d/(row==0?columns:Catalog.Groups.Length-columns);
            Add(page,group,188+(index%columns)*span,7+row*26,span,26,()=>model.SelectGroup(first),(d,w,h,hot)=>{
                bool active=model.First==first;
                if(active||hot)d.Box(0,0,w,h,8,active?"#FFFFFF":"#86FFFFFF",active?"#DDE2EB":null);
                d.Text(group,w/2,h/2,w<33?9.75:w<40?10.9:w<44?11.8:13.1,active?Primary:Muted,650,.5,Mono);
            },"切到 "+group+" 组，同步对比");
        }
        var names=new[]{"自由搭配","对比动效","对比皮肤"};
        var glyphs=new[]{"\uE9E9","\uE9D9","\uE790"};
        for(int i=0;i<3;i++)
        {
            int k=i;
            Add(page,names[i],629+i*104,15,103,36,()=>model.Switch((ViewMode)k),(d,w,h,hot)=>{
                bool selected=(int)model.View==k;
                if(selected)d.Box(0,0,w,h,10,"#FFFFFF","#DBE1ED");
                else if(hot)d.Box(0,0,w,h,10,"#9BFFFFFF");
                var ink=selected?Primary:TipColor;
                d.Icon(glyphs[k],18,18,15,ink);d.Text(names[k],61,17.6,13.8,ink,selected?650:500,.5);
            });
        }
        Add(page,"循环播放",961,14,124,38,()=>{model.Loop=!model.Loop;model.Notify();},(d,w,h,hot)=>{
            var fg=model.Loop?Primary:Muted;
            d.Box(1,1,w-2,h-2,10,hot?"#ECF1FF":"#FFFFFF",model.Loop?"#B5C2FF":Rule);
            d.Text("循环播放",14,19,13,fg,600);
            d.Box(80,10,31,18,9,model.Loop?Primary:"#AFB9CC");
            d.Dot(model.Loop?102:89,19,6.5,"#FFFFFF");
        },"完整演示结束后自动重播");
        Add(page,"只看开合",267,TopBar+12,113,34,()=>{
            model.DockOnly=!model.DockOnly;
            model.DemoStart();
        },(d,w,h,hot)=>{
            d.Box(0,0,w,h,9,model.DockOnly?Primary:hot?"#FFFFFF":"#B2FFFFFF",model.DockOnly?null:"#B6FFFFFF");
            var ink=model.DockOnly?"#FFFFFF":Muted;
            d.Icon(model.DockOnly?"\uE73E":"\uE8C0",19,h/2,13,ink);
            d.Text("只看开合",37,h/2,12.8,ink,600);
        },"仅重播收回和展开。再次点击恢复完整演示");
        Add(page,"复制选择",1103,14,123,38,Copy,(d,w,h,hot)=>ButtonFace(d,w,h,hot,"复制选择","\uE8C8",true,true),"复制动效、皮肤和速率，粘贴到聊天里");
        Add(page,"最小化",1243,13,42,40,()=>WindowState=WindowState.Minimized,(d,w,h,hot)=>{
            if(hot)d.Box(2,1,w-4,h-2,9,"#EBEFF6");d.Icon("\uE921",w/2,h/2,12,Muted);
        });
        Add(page,"关闭",1288,13,42,40,Close,(d,w,h,hot)=>{
            if(hot)d.Box(2,1,w-4,h-2,9,"#FEE5E5");d.Icon("\uE8BB",w/2,h/2,13,hot?"#B02A3C":Muted);
        });
        for(int i=0;i<2;i++)
        {
            int k=i;
            var direction=i==0?"左侧":"右侧";
            Add(page,direction,0,TopBar+16,62,34,()=>{model.Left=k==0;model.Notify();},(d,w,h,hot)=>{
                bool chosen=model.Left==(k==0);
                d.Box(0,0,w-2,h,9,chosen?"#FFFFFF":hot?"#B5FFFFFF":"#6AFFFFFF",chosen?"#C6D1F9":"#85FFFFFF");
                d.Text(direction,w/2-1,h/2,12.3,chosen?Primary:Muted,600,.5);
            },"切换模拟停靠方向");
        }
    }
    private void Copy()
    {
        try
        {
            Clipboard.SetDataObject(model.Selection,true);
            copyState="已复制    "+model.Selection;
        }
        catch(ExternalException){copyState=model.Selection;}
        selection.InvalidateVisual();undoMessage.Stop();undoMessage.Start();
    }
    private void Inspector()
    {
        Label(controls,0,0,Rail,High,(d,w,h)=>{
            d.Line(.5,0,.5,h,Rule);
            d.Text("动效",24,35,18.5,Deep,700);
            d.Text(Catalog.Descriptions[model.Move],24,260,13.2,Muted,500);
            d.Line(24,288,w-24,288,Rule);
            d.Text("皮肤",24,322,18.5,Deep,700);
            d.Text(Catalog.Materials[model.Style],24,557,13.2,Muted,500);
            d.Line(24,586,w-24,586,Rule);
            d.Text("当前搭配",24,611,12.5,Muted,550);
            d.Text(model.Selection.Replace("动效 ","").Replace("皮肤 ","").Replace("速率 ",""),24,640,14.1,Deep,650);
        });
        for(int i=1;i<=4;i++)
        {
            int id=i,row=(i-1)/2,col=(i-1)%2;
            foreach(int motion in Catalog.Groups.Select(first=>first+id-1))
                Add(controls,Catalog.Moves[motion],24+166*col,66+92*row,156,82,()=>model.SelectMotion(motion,true),
                    (d,w,h,hot)=>Cards.Motion(d,motion,model.Move==motion,hot,w,h));
            Add(controls,Catalog.Skins[id],24+166*col,354+96*row,156,86,()=>model.SelectStyle(id),
                (d,w,h,hot)=>Cards.Skin(d,id,model.Style==id,hot,w,h));
        }
    }
    private void CompareControls()
    {
        Add(comparison,"切换共用方案",21,12,233,34,()=>{
            if(model.View==ViewMode.Motion)model.SelectStyle(model.Style%Catalog.Skins.Count+1);
            else model.SelectMotion(model.Move==model.First+3?model.First:model.Move+1,true);
        },(d,w,h,hot)=>{
            bool motion=model.View==ViewMode.Motion;
            d.Box(0,0,w,h,9,hot?"#FFFFFFFF":"#B2FFFFFF","#B6FFFFFF");
            d.Text(motion?"共用皮肤":"共用动效",14,h/2,12.5,Muted,540);
            string current=motion?Catalog.Numbers[model.Style]+"  "+Catalog.Skins[model.Style]:
                Catalog.Letters[model.Move]+"  "+Catalog.Moves[model.Move];
            d.Text(current,85,h/2,13,Deep,650);
            d.Icon("\uE8AB",w-19,h/2,15,Primary);
        },"切换四列共用的皮肤或动效");
        for(int i=1;i<=4;i++)
        {
            int id=i;
            Add(comparison,"选中第"+id+"列",(i-.5)*336-89,57,178,36,()=>{
                if(model.View==ViewMode.Motion)model.SelectMotion(model.First+id-1,false);else model.SelectStyle(id);
            },(d,w,h,hot)=>{
                bool motion=model.View==ViewMode.Motion;
                int index=motion?model.First+id-1:id;
                bool sel=index==(motion?model.Move:model.Style);
                var text=motion?Catalog.Moves[index]:Catalog.Skins[index];
                var no=motion?Catalog.Letters[index]:Catalog.Numbers[index];
                d.Box(1,1,w-2,h-2,12,sel?"#FFFFFF":hot?"#BAFFFFFF":"#60FFFFFF",sel?Primary:"#90FFFFFF",sel?1.5:1);
                d.Text(no,28,17.5,14,sel?Primary:Muted,650,.5,Mono);
                d.Text(text,89,17.5,14.5,Deep,650,.5);
                if(sel)d.Icon("\uE73E",w-20,18,13,Primary);
            },"选择这一列，或按数字键 "+id+" 单独查看该列动效");
        }
    }
    private void PlayerControls()
    {
        var y=TopBar+High+20;
        Label(page,0,y-20,Wide,BottomBar,(d,w,h)=>{
            d.Line(0,.5,w,.5,Rule);
            d.Line(229,24,229,58,Rule);d.Line(873,24,873,58,Rule);
            d.Text("动画速率",914,41,14,Deep,620);
        });
        Add(page,"演示",26,y,135,42,model.Play,(d,w,h,hot)=>{
            string caption=model.Playing?model.Paused?"继续播放":"暂停演示":model.DockOnly?"开合演示":"完整演示";
            ButtonFace(d,w,h,hot,caption,model.Playing&&!model.Paused?"\uE769":"\uE768",true);
        },"贴边开合、列表收放、增减任务，播放中可随时暂停");
        Add(page,"重播",169,y,42,42,model.DemoStart,(d,w,h,hot)=>{
            d.Box(1,1,w-2,h-2,10,hot?"#EDF2FF":"#FFFFFF",Rule);
            d.Icon("\uE72C",21,21,16,Deep);
        },"从头播放  F5 / Ctrl+R");
        Add(page,"贴边开合",248,y,135,42,model.Dock,
            (d,w,h,hot)=>ButtonFace(d,w,h,hot,model.Target.Open?"收回贴边条":"展开面板",model.Left?"\uE76B":"\uE76C"));
        Add(page,"列表收放",393,y,135,42,model.Expand,
            (d,w,h,hot)=>ButtonFace(d,w,h,hot,model.Target.Expanded?"收起列表":"展开列表",model.Target.Expanded?"\uE70E":"\uE70D"));
        Add(page,"减一项",538,y,115,42,()=>model.Change(-1),(d,w,h,hot)=>ButtonFace(d,w,h,hot,"减一项","\uE738"));
        Add(page,"加一项",663,y,115,42,()=>model.Change(1),(d,w,h,hot)=>ButtonFace(d,w,h,hot,"加一项","\uE710"));
        Add(page,"复位",787,y,66,42,model.Reset,(d,w,h,hot)=>{
            d.Text("复位",w/2,h/2,13.7,hot?Primary:Muted,550,.5);
        },"恢复 5 项任务、右侧停靠和 1.00× 速率");
        Place(page,rate,999,y);
        Add(page,"恢复正常速度",1200,y+2,111,38,()=>rate.Value=1,(d,w,h,hot)=>{
            d.Box(1,1,w-2,h-2,10,hot?"#DCE6FF":"#EEF2FF");
            d.Text($"{model.Speed:0.00}×",w/2-7,h/2,15.5,Primary,650,.5,Mono);
            d.Icon("\uE777",w-16,h/2,11.5,Primary);
        },"点击恢复 1.00×，滑杆范围 0.25× 到 2.00×");
    }
    private void Refresh()
    {
        bool mix=model.View==ViewMode.Mix;
        for(int i=1;i<=Catalog.Moves.Count;i++)
            actions[Catalog.Moves[i]].Visibility=i>=model.First&&i<model.First+4?Visibility.Visible:Visibility.Collapsed;
        controls.Visibility=mix?Visibility.Visible:Visibility.Collapsed;
        comparison.Visibility=mix?Visibility.Collapsed:Visibility.Visible;
        Canvas.SetLeft(actions["左侧"],(mix?Side:Wide)-150);
        Canvas.SetLeft(actions["右侧"],(mix?Side:Wide)-84);
        actions["加一项"].IsEnabled=model.Target.Count<6;
        actions["减一项"].IsEnabled=model.Target.Count>1;
        if(Math.Abs(rate.Value-model.Speed)>.0001)rate.Value=model.Speed;
        foreach(var item in dynamic)item.InvalidateVisual();
        stage.InvalidateVisual();
    }
    internal BitmapSource Snapshot(ViewMode view)
    {
        model.Switch(view);
        model.Loop=true;
        model.Paused=model.Playing=false;
        foreach(var p in model.Poses)p.Reset(Scene.Rest);
        model.Notify();
        page.Measure(new(Wide,Total));page.Arrange(new(0,0,Wide,Total));
        page.UpdateLayout();
        var result=new RenderTargetBitmap((int)Wide,(int)Total,96,96,PixelFormats.Pbgra32);
        result.Render(page);result.Freeze();return result;
    }
}

