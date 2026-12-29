// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Input;
using static ALsTaskPulse.Skin;

namespace ALsTaskPulse;

internal sealed class Dialogs(Tracker tracker,CodexNotifications notifications)
{
    private const double SettingsColumnWidth=487;
    private static readonly Uri SupportPage=new("https://www.ifdian.net/a/AL1001");
    private readonly Settings options=tracker.Options;
    public Action Apply=delegate{};
    public Action? ApplyAppearance;
    public Func<Settings,bool> TrySaveSettings {get;init;}=_=>false;
    public Func<string,Task<bool>> Open=_=>Task.FromResult(false);
    public Func<Uri,bool> Launch {get;init;}=WindowsServices.Launch;
    public Action<Chat> Acknowledge=delegate{};
    public HistoryMarks Marks {get;init;}=new();
    public Func<string> Status=()=>"正在连接 Codex";
    private Skin s=Skin.From(tracker.Options);
    private Window? current,history;
    private readonly List<Window> galleries=[];
    private Action? editSkins,editMotions;
    private Action? update;
    public void Refresh()=>update?.Invoke();
    public void Close()
    {
        history?.Close();
        foreach(var window in galleries.ToArray())window.Close();
        current?.Close();
    }
    public void Skins()
    {
        if(editSkins!=null){editSkins();return;}
        ShowGallery(null,()=>new SkinGallery(options,new(options),false,draft=>{
            draft.Commit(options);(ApplyAppearance??Apply)();
        },(id,fallback)=>PurgeSkin(id,fallback)));
    }
    private bool PurgeSkin(SkinKind id,SkinKind fallback,SkinField? parent=null)
    {
        // Save just this ID against the live preferences. The rest of the
        // gallery and Settings edits must remain independently cancellable.
        var saved=new SkinSelection(options).WithPermanentDeletion(id,fallback);
        if(!TrySaveSettings(options.WithSkins(saved)))return false;
        bool changed=saved.Selected!=options.Palette;
        saved.Commit(options);
        if(parent!=null)parent.Accept(parent.Value.WithPermanentDeletion(id,fallback));
        if(changed)(ApplyAppearance??Apply)();
        return true;
    }
    public void Motions()
    {
        if(editMotions!=null){editMotions();return;}
        ShowGallery(null,()=>new MotionGallery(options,new(options.Animation,options.DeletedMotions),false,(draft,rate)=>{
            draft.Commit(options);options.SetRate(rate);(ApplyAppearance??Apply)();
        }));
    }
    private void ShowGallery<T>(Window? owner,Func<T> create) where T:Window
    {
        // Settings has a single pending child. Tray editors can coexist since
        // each commits only its own choices, never the other's draft.
        var existing=galleries.FirstOrDefault(w=>w is T||owner!=null&&w.Owner==owner);
        if(existing!=null){existing.Activate();return;}
        var window=create();
        galleries.Add(window);
        if(owner!=null)
        {
            window.Owner=owner;
            window.WindowStartupLocation=WindowStartupLocation.CenterOwner;
            owner.IsEnabled=false;
        }
        window.Closed+=(_,_)=>{
            galleries.Remove(window);
            if(owner is {IsVisible:true}){owner.IsEnabled=true;owner.Activate();}
        };
        window.Show();
    }
    private static double Capacity=>Math.Max(185,SystemParameters.WorkArea.Height-158);
    private static double SettingsHeight=>Capacity-32;

    private static Window CreateWindow(Skin s,string title,double width,FrameworkElement content)
    {
        var window=new Window{
            Title=title+" · ALsTaskPulse",ShowInTaskbar=true,WindowStyle=WindowStyle.None,AllowsTransparency=true,
            Background=Brushes.Transparent,ResizeMode=ResizeMode.NoResize,WindowStartupLocation=WindowStartupLocation.CenterScreen,
            SizeToContent=SizeToContent.Height,Width=width+28,FontFamily=Font,Topmost=true,UseLayoutRounding=true
        };
        var close=s.HeaderButton("\uE8BB","关闭",window.Close);
        var header=s.Banner(title,close,64,true);
        header.MouseLeftButtonDown+=(_,e)=>{if(e.LeftButton==MouseButtonState.Pressed)window.DragMove();};
        var surface=s.Surface(Stack(header,Gap(content,22,10,22,18)));
        var widthLimit=SystemParameters.WorkArea.Width-44;
        if(width>widthLimit)
        {
            window.Width=widthLimit+28;surface.Width=width;
            window.Content=Gap(new Viewbox{Child=surface,StretchDirection=StretchDirection.DownOnly},14,12,14,16);
        }
        else window.Content=Gap(surface,14,12,14,16);
        window.PreviewKeyDown+=(_,e)=>{
            if(e.Key!=Key.Escape)return;
            e.Handled=true;
            if(content is HistoryView history&&history.CloseProjects())return;
            window.Close();
        };
        window.Loaded+=(_,_)=>Motion.Appear(surface);
        window.Closed+=(_,_)=>s.Icons.Pause();
        return window;
    }
    private (Window window,StackPanel body) Start(string title,int width=400,bool scroll=true,
        StackPanel? side=null,StackPanel? footer=null)
    {
        Close();
        s=Skin.From(options);
        var body=Stack();
        double limit=side==null?Capacity:SettingsHeight;
        var content=scroll?(FrameworkElement)Scroll(body,limit):body;
        if(side!=null&&footer!=null)
        {
            side.VerticalAlignment=VerticalAlignment.Center;
            var divider=new Border{Width=1,Background=s.Edge};
            var columns=Row(Gap(content,right:17),divider,Gap(side,left:22));
            content.Width=SettingsColumnWidth;
            content=Stack(columns,Gap(new Border{Height=1,Background=s.Edge},0,9,0,12),footer);
        }
        var window=current=CreateWindow(s,title,width,content);
        window.Closed+=(_,_)=>{if(current==window){current=null;update=null;editSkins=editMotions=null;}};
        return (window,body);
    }
    public void History()
    {
        if(history!=null){history.Activate();return;}
        var skin=Skin.From(options);
        var view=new HistoryView(skin,Capacity,Open,Marks);
        var window=history=CreateWindow(skin,"历史聊天记录",506,view);
        window.Closed+=(_,_)=>history=null;
        window.Show();
    }
    private TextBlock Help(string text)
    {
        var l=s.Label(text,12,s.Sub);l.TextWrapping=TextWrapping.Wrap;l.LineHeight=19;return l;
    }
    private Border Rule()=>Gap(new Border{Height=1,Background=s.Edge},0,8,0,6);
    private FrameworkElement Heading(string icon,string text)
    {
        var row=Line(Gap(s.Icon(icon,s.Blue,15),right:8),s.Label(text,13.5,s.Text,true));
        return Gap(row,0,4,0,5);
    }
    private Button Primary(string title,Action action)=>s.Pill(title,action,s.ButtonFill,Brushes.White);

    public void List(Notice? choice=null)
    {
        var (window,body)=Start(choice==null?"任务与未读结果":"选择要打开的聊天",446,false);
        var hover=new TaskDetails(s,options.KeepCodexUnread,t=>{Acknowledge(t);Refresh();});
        var hint=Help("");
        var empty=s.Box(hint,s.Soft,10,new Thickness(14,12,14,12));
        body.Children.Add(Gap(empty,0,8,0,4));
        var footer=Help("");
        FrameworkElement MakeRow(TaskRows.Item item)
        {
            if(item.Heading!=null)
            {
                var color=item.Heading.StartsWith("执行失败")?s.Red:item.Done?s.Green:item.Heading.StartsWith("进行中")?s.Blue:s.RequestInk;
                var line=new Border{Background=s.Edge,Height=1,VerticalAlignment=VerticalAlignment.Center};
                return Gap(Row(Gap(s.Label(item.Heading,13,color,true),right:12),line),5,3,4);
            }
            var t=item.Chat;
            var n=item.Request;
            var name=t==null?"选择要打开的聊天":options.Label(t);
            var details=t==null?$"{s.Style(n!.Type).desc}  ·  {n.Candidates.Length} 条候选":
                string.Join("  ·  ",new[]{t.Project,n!=null?s.Style(n.Type).desc:null,t.Name==name?null:t.Name}
                    .Where(x=>!string.IsNullOrWhiteSpace(x)));
            if(n?.Type==Signal.Approval)details=DateTimeOffset.FromUnixTimeMilliseconds(n.At).LocalDateTime.ToString("HH:mm:ss")+"  ·  "+details;
            var info=Stack(s.Label(name,14,s.Text,true),Gap(s.Label(details,12,s.Sub),top:2));
            var resultKind=t?.Phase==Phase.Failed?Signal.Error:Signal.Success;
            var symbol=n!=null?s.Symbol(n.Type,stagger:(uint)n.Key.GetHashCode()%1000/1000d):item.Done?s.Symbol(resultKind):s.Activity();
            var lineContent=Row(Gap(symbol,right:11),info,Gap(s.Icon("\uE76C",s.Sub,12),left:10));
            var face=s.Box(lineContent,null,9,new Thickness(7,0,9,0));face.Height=52;
            var btn=s.Action(face,async ()=>{
                if(t==null){List(n);return;}
                if(!await Open(t.Id))return;
                if(item.Done)tracker.Opened(t.Key);
                if(current==window)window.Close();
            },t==null?"查看候选聊天":null);
            if(item.Done&&symbol.Child is StatusGlyph result)btn.MouseEnter+=(_,_)=>s.Icons.Replay(result);
            if(t!=null)hover.Attach(btn,t,n?.Type??(item.Done?resultKind:null));
            return btn;
        }
        var rows=new TaskRows(options.Label,MakeRow);
        body.Children.Add(rows.Scroll);
        if(choice==null)
        {
            body.Children.Add(Rule());
            body.Children.Add(Gap(Row(null,footer,Gap(s.Pill("设置",Settings),10)),top:4));
        }
        int revision=-1;
        update=()=>
        {
            footer.Text=Status();
            s.Icons.Configure(tracker.Running.Count>0,options);
            if(revision==tracker.ContentRevision)return;
            revision=tracker.ContentRevision;
            var items=new List<TaskRows.Item>();
            void Section(string name,IEnumerable<TaskRows.Item> source,bool done=false)
            {
                var entries=source.ToList();
                if(entries.Count==0)return;
                items.Add(new(null,Done:done,Heading:$"{name}  {entries.Count}"));
                items.AddRange(entries);
            }
            if(choice!=null)
            {
                var n=tracker.Log.Pending.GetValueOrDefault(choice.Key);
                if(n==null){window.Close();return;}
                Section("候选任务",n.Candidates.Where(tracker.Chats.ContainsKey).Select(id=>new TaskRows.Item(tracker.Chats[id])));
                hint.Text=items.Count>0?"通知里没有明确的聊天名称，请根据项目和完整标题选择。":"暂时没有匹配的任务，正在等待 Codex 更新。";
            }
            else
            {
                Section("执行失败",tracker.Failures.Select(t=>new TaskRows.Item(t,Done:true)),true);
                Section("已完成 · 未读",tracker.Unread.Values.OrderByDescending(t=>t.End).Select(t=>new TaskRows.Item(t,Done:true)),true);
                Section("待处理",tracker.Requests.Select(n=>new TaskRows.Item(n.ChatId==null?null:tracker.Chats.GetValueOrDefault(n.ChatId),n)));
                Section("进行中",tracker.Running.Select(t=>new TaskRows.Item(t)));
                hint.Text="当前没有任务或未读结果。\n新任务开始时，悬浮条会自动出现。";
            }
            empty.Visibility=items.Count==0||choice!=null?Visibility.Visible:Visibility.Collapsed;
            rows.Set(items,Math.Min(Capacity-80,TaskRows.Pitch*10));
        };
        update();if(current==window)window.Show();
    }
    public void Settings()
    {
        var side=Stack();var footer=Stack();
        var (window,body)=Start("ALsTaskPulse 设置",935,side:side,footer:footer);
        var preview=new LivePreview(s,options,SettingsHeight,showBadge:true);
        side.Children.Add(preview);
        window.Closed+=(_,_)=>preview.Dispose();
        Action<bool>? sync=null;
        body.Children.Add(Heading("\uE7F4","显示与停靠"));
        const double trackWidth=345;
        Func<int> Select(string title,string[] values,int selected,Action? change=null)
        {
            var cells=new UniformGrid{Rows=1,Columns=values.Length};
            var buttons=values.Select((text,i)=>new RadioButton{
                Content=text,Template=Control("Segment"),FontSize=12.5,IsChecked=i==Math.Max(0,selected),
                GroupName=title,Cursor=Cursors.Hand,Height=30,FocusVisualStyle=null
            }).ToArray();
            foreach(var button in buttons)cells.Children.Add(button);
            for(int i=0;i<buttons.Length;i++)
            {
                var b=buttons[i];
                AutomationProperties.SetName(b,values[i]);
                b.Checked+=(_,_)=>{
                    change?.Invoke();
                    if(Motion.Enabled&&b.Template.FindName("Bg",b) is Border face)
                        face.BeginAnimation(UIElement.OpacityProperty,Motion.Tween(.45,1,100));
                };
            }
            var strip=s.Box(cells,s.Soft,10,new Thickness(3));strip.Width=trackWidth;
            body.Children.Add(Gap(Row(null,s.Label(title),strip),0,3,0,3));
            return ()=>Array.FindIndex(buttons,b=>b.IsChecked==true);
        }
        var mode=Select("有任务时",["固定展开","自动贴边"],options.Pinned?0:1);
        var edge=Select("停靠位置",["屏幕左侧","屏幕右侧"],options.Left?0:1,()=>sync?.Invoke(true));
        body.Children.Add(Rule());
        body.Children.Add(Heading("\uE9D9","任务与提醒"));
        Slider Range(string title,int min,int max,int start,string unit)
        {
            var value=s.Label($"{start} {unit}",12.5,s.Blue,true);
            value.TextAlignment=TextAlignment.Center;
            var badge=s.Box(value,s.Tint,7);badge.Width=75;badge.Height=25;
            var control=new Slider{Template=Control("Range"),Minimum=min,Maximum=max,Value=start,TickFrequency=1,
                IsSnapToTickEnabled=true,IsMoveToPointEnabled=true,Width=trackWidth-88,Cursor=Cursors.Hand,VerticalAlignment=VerticalAlignment.Center};
            AutomationProperties.SetName(control,title);
            control.ValueChanged+=(_,_)=>value.Text=$"{(int)control.Value} {unit}";
            body.Children.Add(Gap(Row(null,s.Label(title),Line(control,Gap(badge,13))),0,2,0,2));return control;
        }
        var letters=Range("标题显示长度",1,40,options.Letters,"字");
        var rows=Range("折叠时显示",1,12,options.Rows,"项");
        var seconds=Range("完成卡停留",2,30,options.Seconds,"秒");
        var rightClick=Select("右键完成消息",["收起并同步 Codex 已读","仅收起，保留 Codex 未读"],options.KeepCodexUnread?1:0);
        body.Children.Add(Rule());
        body.Children.Add(Heading("\uE790","动效与皮肤"));
        var motionField=new MotionField(s,options,Motions){Width=trackWidth};
        var speed=new MotionSpeed(s,trackWidth,options.Rate);
        body.Children.Add(Gap(Row(null,s.Label("动效"),motionField),0,4,0,4));
        body.Children.Add(Gap(Row(null,s.Label("动画速率"),speed),0,5,0,5));
        bool confirming=false;
        speed.Changed+=()=>{if(!confirming)sync?.Invoke(true);};
        motionField.Changed+=()=>sync?.Invoke(true);
        var skinField=new SkinField(s,options,Skins){Width=trackWidth};
        body.Children.Add(Gap(Row(null,s.Label("皮肤"),skinField),0,6,0,6));
        skinField.Changed+=()=>sync?.Invoke(false);
        sync=animate=>{
            var m=motionField.Value.Selected;
            var p=skinField.Value.Selected;
            preview.Update(m,p,speed.Value,edge()==0,p.Name()+"   ·   "+m.Name(),animate);
        };
        sync(false);
        var size=new IconNumber(s,trackWidth,"图标大小","px",ALsTaskPulse.Settings.MinIconSize,
            ALsTaskPulse.Settings.MaxIconSize,options.IconSize,
            "所有皮肤共用同一尺寸，贴边条和面板标题图标随之缩放。可直接输入整数，方向键每次调整 1 像素。",
            preview.SetIconSize,ALsTaskPulse.Settings.DefaultIconSize);
        body.Children.Add(Gap(size,0,3,0,3));
        var icons=Check("有任务时播放图标动画",!options.IconsPaused);
        var fps=new IconRateControl(s,trackWidth,options,preview.SetIcons);
        icons.Checked+=(_,_)=>fps.Enable(true);
        icons.Unchecked+=(_,_)=>fps.Enable(false);
        icons.ToolTip="同时控制贴边条、面板标题和任务行的小图标。关闭后，面板开合与通知动效不变。";
        fps.Enable(icons.IsChecked==true);
        Settings PreviewPreferences()
        {
            var preferences=new Settings{IconsPaused=icons.IsChecked!=true,IconFps=fps.ManualFps,IconSize=size.Value,
                FollowScreenRate=fps.Follow,Screen=options.Screen,Left=edge()==0,
                Animation=motionField.Value.Selected,Palette=skinField.Value.Selected};
            preferences.SetRate(speed.Value);
            return preferences;
        }
        editSkins=()=>ShowGallery(window,()=>new SkinGallery(PreviewPreferences(),new(skinField.Value),true,skinField.Accept,
            (id,fallback)=>PurgeSkin(id,fallback,skinField)));
        editMotions=()=>ShowGallery(window,()=>new MotionGallery(PreviewPreferences(),motionField.Value,true,(draft,rate)=>{
            confirming=true;
            try{speed.Value=rate;}finally{confirming=false;}
            motionField.Accept(draft);
        }));
        body.Children.Add(Gap(fps,0,2,0,3));
        body.Children.Add(Rule());
        body.Children.Add(Heading("\uE770","系统"));
        CheckBox Check(string text,bool on)
        {
            var c=new CheckBox{Template=Control("Switch"),Content=text,IsChecked=on,Foreground=s.Text,FontSize=13,
                HorizontalAlignment=HorizontalAlignment.Stretch,Cursor=Cursors.Hand,FocusVisualStyle=null};
            void Slide(object sender,RoutedEventArgs args)
            {
                if(!Motion.Enabled||c.Template.FindName("Dot",c) is not FrameworkElement dot)return;
                var shift=dot.RenderTransform as TranslateTransform??new TranslateTransform();
                dot.RenderTransform=shift;
                shift.BeginAnimation(TranslateTransform.XProperty,Motion.Tween(shift.X+(c.IsChecked==true?-17:17),0,130));
            }
            c.Checked+=Slide;c.Unchecked+=Slide;
            body.Children.Add(c);return c;
        }
        var startup=Check("随 Windows 登录启动",options.Startup);
        var listen=Check("监听 Codex 的 Windows 通知",options.Listen&&WindowsServices.Packaged);
        listen.IsEnabled=WindowsServices.Packaged;
        var notice=Help(WindowsServices.Packaged?"授权范围涵盖所有应用。仅解析 Codex 的操作请求，不保存通知正文。":"便携版使用本地追踪。安装 MSIX 版后可开启通知监听。");
        body.Children.Add(Gap(notice,0,2,0,3));
        var status=Help("");
        var dot=new Border{Width=7,Height=7,CornerRadius=new(4),VerticalAlignment=VerticalAlignment.Center};
        update=()=>
        {
            string source=Status();
            dot.Background=source.StartsWith("已连接")?s.Green:s.Orange;
            var state=notifications.Status;
            if(state is "已授权" or "未开启")state="通知"+state;
            status.Text=source+(WindowsServices.Packaged?$"   ·   {state}":"");
        };
        update();
        var actions=Line(s.Pill("取消",window.Close,s.Soft,s.Sub));
        bool saving=false;
        var save=Primary("保存设置",async ()=>{
            if(saving||!size.Commit()||!fps.Commit())return;
            saving=true;
            if(listen.IsChecked==true&&!await notifications.Request())
            {
                saving=false;
                if(current!=window)return;
                listen.IsChecked=false;update?.Invoke();notice.Text=notifications.Status+"。本地追踪仍可使用。";return;
            }
            if(current!=window)return;
            options.Startup=startup.IsChecked==true;
            options.Letters=(int)letters.Value;options.Rows=(int)rows.Value;options.Seconds=(int)seconds.Value;
            options.KeepCodexUnread=rightClick()==1;
            options.Left=edge()==0;options.Pinned=mode()==0;
            if(WindowsServices.Packaged)options.Listen=listen.IsChecked==true;
            skinField.Value.Commit(options);motionField.Value.Commit(options);
            options.IconSize=size.Value;
            options.IconsPaused=icons.IsChecked!=true;options.IconFps=fps.ManualFps;options.FollowScreenRate=fps.Follow;
            options.SetRate(speed.Value);
            window.Close();Apply();
        });
        actions.Children.Add(Gap(save,9));
        var version=typeof(Dialogs).Assembly.GetName().Version?.ToString(3);
        var build=s.Label($"v{version}  ·  "+(WindowsServices.Packaged?"安装版":"便携版"),11.5,s.Sub);
        var connection=Row(Line(build,Gap(new Border{Width=1,Height=14,Background=s.Edge},14,0,14),Gap(dot,right:8)),status);
        var support=s.SupportButton(()=>{
            if(!Launch(SupportPage))
            {
                MessageBox.Show(window,$"无法启动默认浏览器，请手动打开以下网址。\n{SupportPage}","爱发电打赏",MessageBoxButton.OK,MessageBoxImage.Information);
                return;
            }
            // Let the browser cover Settings without closing the user's draft.
            if(!window.Topmost)return;
            window.Topmost=false;
            window.Activated+=RestoreTopmost;
        });
        void RestoreTopmost(object? sender,EventArgs e)
        {
            window.Activated-=RestoreTopmost;
            window.Topmost=true;
        }
        var hint=$"在默认浏览器中打开作者的爱发电主页\n{SupportPage}";
        support.ToolTip=hint;
        AutomationProperties.SetHelpText(support,hint);
        // Align with the settings column, letting longer status messages use the spare space.
        var group=Row(null,connection,Gap(support,16));
        group.MinWidth=SettingsColumnWidth;
        group.HorizontalAlignment=HorizontalAlignment.Left;
        footer.Children.Add(Row(null,Gap(group,right:14),actions));
        window.Show();
    }
}
