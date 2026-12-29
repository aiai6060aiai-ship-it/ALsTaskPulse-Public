// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static ALsTaskPulse.Skin;

namespace ALsTaskPulse;

// The skin and motion libraries share the chrome, selection and trash behavior.
// Each supplies its own card layout and a preview with a private task model.
internal abstract class GalleryWindow<T>:Window where T:struct,Enum
{
    protected readonly Skin ui=new();
    protected static readonly Brush White=Brushes.White,BorderColor=ColorOf("#DFE5EF"),Muted=ColorOf("#58687F");
    private static readonly Brush Active=ColorOf("#EDF3FF");
    private readonly GallerySelection<T> draft;
    private readonly string noun;
    private readonly string[] groups;
    private readonly bool nested;
    private readonly StackPanel tabs=Line();
    private readonly Border cards=new(){VerticalAlignment=VerticalAlignment.Top};
    private readonly Dictionary<T,(Button button,Border face,Border tick)> tiles=[];
    private readonly TextBlock summary,emptyText,removeIcon,removeText;
    private readonly Button remove;
    private Button? purge;
    private Action? cancelPurge;
    private readonly Border empty;
    private readonly T original;
    private string filter="全部";
    private T focus,previous;
    private bool Trash=>filter=="已删除";
    protected T Selected=>draft.Selected;
    protected IEnumerable<T> Removed=>draft.Deleted;
    protected bool IsOriginal(T id)=>id.Equals(original);
    protected abstract string LabelFor(T id);
    protected abstract string GroupFor(T id);
    protected abstract UIElement BuildTiles(T[] shown);
    protected abstract void Preview(T id,bool deleted,bool play);

    protected GalleryWindow(GallerySelection<T> draft,bool nested,string noun,params string[] groups)
    {
        this.draft=draft;this.nested=nested;this.noun=noun;this.groups=groups;
        original=previous=focus=draft.Selected;
        Title=noun+"管理 · ALsTaskPulse";FontFamily=Skin.Font;ShowInTaskbar=!nested;
        WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brushes.Transparent;
        WindowStartupLocation=WindowStartupLocation.CenterScreen;ResizeMode=ResizeMode.NoResize;Topmost=true;
        UseLayoutRounding=true;ui.Palette(this);
        tabs.Height=36;
        emptyText=ui.Label("",13,Muted);
        empty=ui.Box(Stack(ui.Icon("\uE74D",ui.Sub,26),Gap(emptyText,top:13)));
        empty.VerticalAlignment=VerticalAlignment.Center;empty.HorizontalAlignment=HorizontalAlignment.Center;
        removeIcon=ui.Icon("\uE74D",ui.Red,14);
        removeText=ui.Label("删除"+noun,13,ui.Red,true);
        remove=ui.Action(ui.Box(Line(removeIcon,Gap(removeText,6)),null,8,new Thickness(9,8,9,8)),
            ChangeMembership,"删除"+noun,ui.Red);
        ToolTipService.SetShowOnDisabled(remove,true);
        summary=ui.Label("",12.5,Muted);
        PreviewKeyDown+=(_,e)=>
        {
            if(e.Key==Key.Escape){e.Handled=true;if(cancelPurge!=null)cancelPurge();else Close();}
            if(e.Key==Key.Delete&&!Trash&&remove.IsEnabled){e.Handled=true;ChangeMembership();}
        };
    }
    protected void Compose(string glyph,double listWidth,double cardHeight,FrameworkElement right,
        Action submit,FrameworkElement? below=null,Func<T,T,bool>? savePurge=null)
    {
        double width=listWidth+right.Width+83;
        double height=cardHeight+(below?.Height??0)+203;
        var area=SystemParameters.WorkArea;
        double scale=Math.Min(1,Math.Min((area.Width-12)/width,(area.Height-12)/height));
        Width=Math.Floor(width*scale);Height=Math.Floor(height*scale);
        var heading=Line(ui.Icon(glyph,ui.Blue,19),Gap(ui.Label(noun+"管理",19,ui.Text,true),10),
            Gap(ui.Label("ALsTaskPulse",12,ui.Sub),12,4));
        var title=Row(heading,new Grid(),ui.HeaderButton("\uE8BB","关闭",Close));
        title.Background=Brushes.Transparent;title.Height=58;
        title.MouseLeftButtonDown+=(_,e)=>{if(e.LeftButton==MouseButtonState.Pressed)DragMove();};
        var slot=new Grid{Width=listWidth,Height=cardHeight,Children={cards,empty}};
        var list=Stack(Gap(tabs,4,0,4,5),slot);
        if(below!=null)list.Children.Add(below);
        var columns=Line(list,Gap(right,18));
        var line=new Border{Height=1,Background=BorderColor};
        var save=ui.Pill(nested?"确定":"应用更改",()=>{submit();Close();},ui.Blue,White);
        save.MinWidth=92;
        var cancel=ui.Pill("取消",Close,ui.Soft,Muted);
        var changes=Line(remove);
        var actions=Row(Gap(changes,right:12),summary,Line(cancel,Gap(save,9)));actions.Height=62;
        var body=Stack(Gap(title,23,0,14),Gap(columns,18),Gap(line,22,11,22),Gap(actions,15,0,22));
        var frame=ui.Surface(body,radius:19);frame.Width=width-28;frame.Height=height-28;frame.Background=White;
        frame.BorderThickness=new(1);frame.BorderBrush=BorderColor;
        var canvas=new Grid{Width=width,Height=height,Children={Gap(frame,14,12,14,16)}};
        if(savePurge!=null)
        {
            purge=ui.Pill("永久删除",()=>ConfirmPurge(canvas,frame,savePurge),ui.Blush,ui.Red);
            changes.Children.Add(Gap(purge,left:5));
        }
        Content=new Viewbox{Child=canvas,Stretch=Stretch.Uniform,StretchDirection=StretchDirection.DownOnly};
        Refresh();
    }
    private void ConfirmPurge(Grid canvas,Border frame,Func<T,T,bool> savePurge)
    {
        if(!Trash||cancelPurge!=null||!draft.Deleted.Contains(focus))return;
        var target=focus;
        var heading=Line(ui.Icon("\uE74D",ui.Red,18),Gap(ui.Label($"永久删除「{LabelFor(target)}」？",17,ui.Text,true),10));
        var warning=ui.Label("确认后立即生效，关闭窗口或取消设置都无法恢复。",13,Muted);
        var error=ui.Label("保存失败，皮肤已保留。请检查设置文件后重试。",13,ui.Red);
        error.Visibility=Visibility.Collapsed;
        var shade=new Border{Background=ColorOf("#5913223D"),CornerRadius=frame.CornerRadius,Margin=frame.Margin};
        void Finish(bool confirm)
        {
            if(confirm&&!savePurge(target,draft.Selected))
            {
                error.Visibility=Visibility.Visible;
                return;
            }
            canvas.Children.Remove(shade);
            cancelPurge=null;frame.IsEnabled=true;
            if(confirm)
            {
                draft.Purge(target);
                Refresh();
                summary.Text=$"已永久删除「{LabelFor(target)}」";
                tabs.Children[^1].Focus();
            }
            else purge!.Focus();
        }
        cancelPurge=()=>Finish(false);
        var keep=ui.Pill("保留"+noun,cancelPurge,ui.Soft,Muted);
        var confirm=ui.Pill("确认永久删除",()=>Finish(true),ui.Red,White);
        var buttons=Line(keep,Gap(confirm,9));buttons.HorizontalAlignment=HorizontalAlignment.Right;
        var prompt=ui.Surface(Stack(heading,Gap(warning,top:12),Gap(error,top:8),Gap(buttons,top:22)),23,16);
        prompt.Width=378;prompt.Background=White;prompt.VerticalAlignment=VerticalAlignment.Center;
        KeyboardNavigation.SetTabNavigation(prompt,KeyboardNavigationMode.Cycle);
        shade.Child=prompt;frame.IsEnabled=false;canvas.Children.Add(shade);
        keep.Focus();
    }
    protected Button Tile(T id,FrameworkElement inner,double height)
    {
        inner.VerticalAlignment=VerticalAlignment.Center;
        var tick=ui.Box(ui.Icon("\uE73E",White,10),ui.Blue,9);
        tick.Width=tick.Height=17;tick.VerticalAlignment=VerticalAlignment.Top;tick.HorizontalAlignment=HorizontalAlignment.Right;
        var face=ui.Box(new Grid{Children={inner,Gap(tick,0,5,5)}},White,12);
        face.Height=height;
        var button=ui.Action(face,()=>Select(id,true),LabelFor(id));
        button.Tag=id;tiles[id]=(button,face,tick);
        return Gap(button,4,4,4,4);
    }
    private void ChangeMembership()
    {
        if(Trash)draft.Deleted.Remove(focus);
        else draft.Delete(focus,previous);
        Refresh();
    }
    private void Refresh()
    {
        tabs.Children.Clear();
        string[] filters=["全部",..groups,"已删除"];
        foreach(string name in filters)
        {
            bool active=name==filter;
            string text=name switch{"全部"=>$"全部 {draft.Count}","已删除"=>$"已删除 {draft.Deleted.Count}",_=>name};
            var label=ui.Label(text,13,active?ui.Blue:Muted,active);
            double pad=groups.Length>4?8:13;
            var chip=ui.Box(label,active?Active:White,9,new Thickness(pad,0,pad,0));chip.Height=32;
            var button=ui.Action(chip,()=>{filter=name;Refresh();},name);
            tabs.Children.Add(Gap(button,left:name=="已删除"?(groups.Length>4?8:22):0,right:4));
        }
        var shown=GallerySelection<T>.All.Where(k=>Trash?draft.Deleted.Contains(k):draft.IsAvailable(k)&&
            (filter=="全部"||GroupFor(k)==filter)).ToArray();
        // Browsing a category never changes the desktop selection.
        focus=Trash&&shown.Length>0?shown.Contains(focus)?focus:shown[0]:draft.Selected;
        tiles.Clear();cards.Child=BuildTiles(shown);
        empty.Visibility=shown.Length==0?Visibility.Visible:Visibility.Collapsed;
        emptyText.Text=Trash?"暂无已删除的"+noun:draft.Deleted.Any(id=>GroupFor(id)==filter)?
            "此分类已清空，可在「已删除」中恢复":"此分类暂无可用"+noun;
        removeIcon.Text=Trash?"\uE7A7":"\uE74D";removeText.Text=(Trash?"恢复":"删除")+noun;
        remove.Background=removeIcon.Foreground=removeText.Foreground=Trash?ui.Green:ui.Red;
        AutomationProperties.SetName(remove,removeText.Text);
        Select(focus,false);
    }
    private void Select(T id,bool play)
    {
        focus=id;
        if(!Trash&&tiles.ContainsKey(id)&&!id.Equals(draft.Selected))
        {
            previous=draft.Selected;
            draft.Select(id);
        }
        remove.IsEnabled=tiles.ContainsKey(id)&&(Trash||draft.Count>1);
        if(purge!=null)
        {
            purge.Visibility=Trash&&tiles.Count>0?Visibility.Visible:Visibility.Collapsed;
            purge.IsEnabled=Trash&&tiles.ContainsKey(id);
            purge.ToolTip="永久删除「"+LabelFor(id)+"」";
        }
        foreach(var (kind,(button,face,tick)) in tiles)
        {
            bool selected=id.Equals(kind);
            face.Background=selected?Active:White;face.BorderBrush=selected?ui.Blue:BorderColor;
            face.BorderThickness=new(selected?2:1);
            tick.Visibility=selected?Visibility.Visible:Visibility.Collapsed;
            AutomationProperties.SetItemStatus(button,selected?"已选中":"");
        }
        Preview(id,Trash&&tiles.Count!=0,play);
        remove.ToolTip=!remove.IsEnabled?(draft.Count==1&&!Trash?"至少保留一套"+noun:"请先选择一套"+noun):
            (Trash?"恢复":"删除")+"「"+LabelFor(id)+"」";
        summary.Text=Trash&&tiles.Count>0?$"已选「{LabelFor(id)}」，恢复后可在「全部」中选用":
            $"已选「{LabelFor(draft.Selected)}」"+(nested?"，点击确定并保存设置后生效":"，删除后可在「已删除」中恢复");
    }
}
