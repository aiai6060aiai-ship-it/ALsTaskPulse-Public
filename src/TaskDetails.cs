// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Forms=System.Windows.Forms;
using static ALsTaskPulse.Skin;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    private static SolidColorBrush Alpha(SolidColorBrush ink,byte opacity)
    {
        var c=ink.Color;
        return Motion.Freeze(new SolidColorBrush(Color.FromArgb(opacity,c.R,c.G,c.B)));
    }
    internal FrameworkElement RowHighlight(SolidColorBrush ink)
    {
        var tint=Motion.Freeze(new LinearGradientBrush(Alpha(ink,Dark?(byte)51:(byte)41).Color,
            Alpha(ink,Dark?(byte)19:(byte)15).Color,0));
        int radius=Kind switch{SkinKind.Ink=>5,SkinKind.Jade=>9,_=>12};
        var face=new Border{Background=tint,CornerRadius=new(radius),BorderThickness=new(1),
            BorderBrush=Alpha(ink,Dark?(byte)135:(byte)122)};
        var bar=new Border{Background=ink,Width=3,Height=25,CornerRadius=new(2),
            HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center};
        if(Layout is SkinKind.Mango or SkinKind.Knight)bar.Visibility=Visibility.Collapsed;
        double inset=Kind==SkinKind.Cloud?2:0;
        return Gap(new Grid{Children={face,Gap(bar,2)},IsHitTestVisible=false,Opacity=0},inset,0,inset);
    }

    // Build the full title only once the user pauses on a row. The counter
    // stays in the original layout, so nothing in the row has to move.
    internal Border DetailCard(Chat task,Signal? signal,string? rightHint=null)
    {
        var color=signal switch{Signal.Success=>Green,Signal.Error=>Red,null=>Blue,_=>RequestInk};
        string status=signal switch{Signal.Success=>"已完成 · 未读",Signal.Error=>"执行失败",
            Signal.Approval=>"等待授权",Signal.Input=>"等待回复",_=>"进行中"};
        var marker=signal is Signal.Input or Signal.Approval or Signal.Error
            ?Symbol(signal.Value,still:true):new Border{Background=color,Width=6,Height=6,CornerRadius=new(3)};
        if(marker.Child!=null)marker.Width=marker.Height=18;
        var tag=Box(Line(Gap(marker,right:6),Label(status,11.5,color,true)),Alpha(color,Dark?(byte)37:(byte)26),
            Kind==SkinKind.Ink?4:11,new Thickness(9,0,9,0));
        tag.Height=23;
        var at=signal is Signal.Success or Signal.Error?task.End:task.Start;
        string stamp="";
        if(at>0)
        {
            var time=DateTimeOffset.FromUnixTimeMilliseconds(at).LocalDateTime;
            stamp=time.ToString(time.Date==DateTime.Today?"HH:mm":"MM/dd HH:mm")+
                (signal==Signal.Success?" 完成":signal==Signal.Error?" 结束":" 开始");
        }
        var head=Row(tag,new Grid(),Label(stamp,11.5,Sub));
        var name=Label(task.Name,Kind==SkinKind.Ink?17:16,Text,true);
        if(Kind==SkinKind.Ink)name.FontFamily=Serif;
        name.TextWrapping=TextWrapping.Wrap;name.LineHeight=23;
        name.LineStackingStrategy=LineStackingStrategy.BlockLineHeight;
        name.MaxHeight=23*10;
        var project=Label(string.IsNullOrWhiteSpace(task.Project)?"Codex":task.Project,12.5,Sub);
        var folder=LineIcon("M1,4 Q1,3 2,3 H6 L8,5 H15 Q16,5 16,6 V13 Q16,14 15,14 H2 Q1,14 1,13 Z M1,7 H16",Sub,14,1.2);
        var location=Row(Gap(folder,right:7),project);
        FrameworkElement Instruction(bool right,string text)
        {
            var mouse=LineIcon("M1,6 A5,5 0 0 1 11,6 V11 A5,5 0 0 1 1,11 Z M1,7 H11 M6,1 V7",Sub,15,1.15);
            var key=new Border{Width=3,Height=4,CornerRadius=new(1),Background=color,
                VerticalAlignment=VerticalAlignment.Top,HorizontalAlignment=right?HorizontalAlignment.Right:HorizontalAlignment.Left,
                Margin=new Thickness(2,2,2,0)};
            var icon=new Grid{Width=12,Height=16,Children={mouse,key}};
            return Line(Gap(icon,right:6),Label(text,11.5,Sub));
        }
        var shortcuts=Line(Instruction(false,"单击打开聊天"));
        if(rightHint!=null)
        {
            shortcuts.Children.Add(Gap(new Border{Background=Edge,Width=1,Height=12},13,0,13));
            shortcuts.Children.Add(Instruction(true,rightHint));
        }
        var block=Stack(head,Gap(name,0,9,0,6),location,Gap(new Border{Background=Edge,Height=1},0,13,0,10),shortcuts);
        var card=Surface(block,radius:Kind switch{SkinKind.Cloud=>18,SkinKind.Jade=>13,SkinKind.Ink=>6,_=>15});
        card.Width=304;card.Padding=new Thickness(16,14,16,13);
        card.BorderThickness=new Thickness(1);
        card.BorderBrush=FrameBrush;
        card.IsHitTestVisible=false;
        return card;
    }
}

// A transient, non-activating popup is shared between rows. Only the hovered
// row is retained, and only while it is still mounted and accepting input.
internal sealed class TaskDetails(Skin skin,bool keepCodexUnread,Action<Chat>? acknowledge=null,bool drawer=false)
{
    internal bool KeepCodexUnread {get;}=keepCodexUnread;
    private readonly DispatcherTimer wait=new(DispatcherPriority.Input);
    private Button? anchor;
    private Popup? popup;
    private Chat? task;
    private Signal? signal;
    private string? shortcut;
    private long previous;
    private bool onRight;
    internal Popup? Visible=>popup is {IsOpen:true}?popup:null;

    private string? RightHint(Signal? kind,bool toast)=>kind switch
    {
        Signal.Success=>KeepCodexUnread?"右键仅收起，保留未读":"右键同步 Codex 已读",
        Signal.Error=>toast?"右键收起通知，保留记录":"右键清除失败记录",
        _ when drawer=>"右键收回面板",
        _=>null
    };
    public void Attach(Button row,Chat item,Signal? kind,UIElement? hitArea=null,Action? closeToast=null)
    {
        AutomationProperties.SetName(row,item.Name);
        var hint=RightHint(kind,hitArea!=null);
        AutomationProperties.SetHelpText(row,item.Name+"\n"+item.Project+(hint==null?"":" · "+hint));
        if(kind is Signal.Success or Signal.Error&&acknowledge!=null)
        {
            // Include the padding around the button on a floating notification.
            (hitArea??row).MouseRightButtonUp+=(_,e)=>{
                e.Handled=true;
                Close(row);
                if(closeToast!=null)closeToast();
                else acknowledge(item);
            };
        }
        row.MouseEnter+=(_,_)=>Queue(row,item,kind,hint);
        row.MouseLeave+=(_,_)=>Close(row,true);
        row.PreviewMouseDown+=(_,_)=>Close(row);
        row.PreviewMouseWheel+=(_,_)=>Close(row);
        row.Unloaded+=(_,_)=>Close(row);
        row.IsHitTestVisibleChanged+=(_,_)=>{if(!row.IsHitTestVisible)Close(row);};
        row.IsVisibleChanged+=(_,_)=>{if(!row.IsVisible)Close(row);};
    }
    private void Queue(Button row,Chat item,Signal? kind,string? hint)
    {
        if(Mouse.LeftButton!=MouseButtonState.Released||Mouse.RightButton!=MouseButtonState.Released)return;
        if(anchor!=null)Close(anchor);
        anchor=row;task=item;signal=kind;shortcut=hint;
        wait.Tick+=Show;
        wait.Interval=TimeSpan.FromMilliseconds(previous!=0&&Environment.TickCount64-previous<340?65:225);
        wait.Start();
    }
    private void Show(object? sender,EventArgs args)
    {
        if(anchor is {IsMouseOver:false} outside){Close(outside);return;}
        ShowCurrent();
    }
    internal void ShowCurrent()
    {
        wait.Stop();wait.Tick-=Show;
        if(anchor is not {} row||task==null)return;
        if(!row.IsVisible||!row.IsHitTestVisible||Mouse.LeftButton==MouseButtonState.Pressed||
            Mouse.RightButton==MouseButtonState.Pressed||PresentationSource.FromVisual(row)==null)
        {Close(row);return;}
        if(popup is {IsOpen:true})Dismiss();
        var card=skin.DetailCard(task,signal,shortcut);
        var frame=new Border{Padding=new Thickness(12),Child=card,IsHitTestVisible=false,UseLayoutRounding=true};
        popup??=new Popup{
            AllowsTransparency=true,Focusable=false,IsHitTestVisible=false,StaysOpen=true,
            Placement=PlacementMode.Custom,CustomPopupPlacementCallback=Position,PopupAnimation=PopupAnimation.None
        };
        popup.PlacementTarget=row;
        popup.Child=frame;
        popup.IsOpen=true;
        if(Motion.Enabled)
        {
            var shift=new TranslateTransform();
            card.RenderTransform=shift;
            shift.BeginAnimation(TranslateTransform.XProperty,Motion.Tween(onRight?-7:7,0,150));
            card.BeginAnimation(UIElement.OpacityProperty,Motion.Tween(0,1,119));
        }
    }
    private void Dismiss()
    {
        if(popup==null)return;
        popup.IsOpen=false;popup.Child=null;popup.PlacementTarget=null;
    }
    private void Close(Button row,bool fade=false)
    {
        if(row!=anchor)return;
        wait.Stop();wait.Tick-=Show;
        task=null;anchor=null;
        if(popup is not {IsOpen:true,Child:Border {Child:Border card} frame}||popup.PlacementTarget!=row)return;
        previous=Environment.TickCount64;
        if(!fade||!Motion.Enabled||!row.IsVisible){Dismiss();return;}
        var exit=Motion.Tween(card.Opacity,0,90);
        // A later row may have opened in this same popup before the old
        // animation completes. Only the outgoing card can close itself.
        exit.Completed+=(_,_)=>{if(popup.Child==frame)Dismiss();};
        card.Opacity=0;
        card.BeginAnimation(UIElement.OpacityProperty,exit);
    }

    // Popup's placement callback uses device pixels. Align to the actual
    // shell, not the narrow text area or the transparent desktop viewport.
    private CustomPopupPlacement[] Position(Size size,Size target,Point offset)
    {
        if(anchor is not {} row||PresentationSource.FromVisual(row)==null)return [];
        var origin=row.PointToScreen(new Point());
        double center=origin.Y+target.Height*.5;
        var monitor=Forms.Screen.FromPoint(new((int)(origin.X+target.Width*.5),(int)center));
        var work=monitor.WorkingArea;
        double left=origin.X,right=origin.X+target.Width;
        for(DependencyObject? p=row;p!=null;p=VisualTreeHelper.GetParent(p))
        {
            if(p is DockSurface dock)
            {
                left=dock.PointToScreen(dock.Outline.TopLeft).X;
                right=dock.PointToScreen(dock.Outline.TopRight).X;
                break;
            }
            if(p is ToastSurface toast)
            {
                left=toast.PointToScreen(toast.Outline.TopLeft).X;
                right=toast.PointToScreen(toast.Outline.TopRight).X;
                break;
            }
            if(p is Window win)
            {
                left=win.PointToScreen(new()).X;
                right=win.PointToScreen(new Point(win.ActualWidth,0)).X;
                break;
            }
        }
        onRight=work.Right-right>=left-work.Left;
        double x=onRight?right:left-size.Width;
        double y=Math.Clamp(center-size.Height*.5,work.Top,Math.Max(work.Top,work.Bottom-size.Height));
        if(x<work.Left||x+size.Width>work.Right)
        {
            // A centered dialog on a small monitor may not have side room.
            x=Math.Clamp(origin.X,work.Left,Math.Max(work.Left,work.Right-size.Width));
            y=work.Bottom-center>=center-work.Top?origin.Y+target.Height:origin.Y-size.Height;
        }
        return [new CustomPopupPlacement(new Point(x-origin.X,y-origin.Y),PopupPrimaryAxis.Vertical)];
    }
}
