// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ALsTaskPulse;

// The badge and result cards own their entrance. Whole-window transitions
// cover a direct drawer appearance and the dock's final disappearance.
internal sealed class Flyout:Window
{
    private readonly TranslateTransform slide=new();
    private readonly Grid host;
    private readonly nint hwnd;
    private int motion;
    private (int x,int y,int w,int h) placement;
    public const int Gutter=12;
    public string Kind {get;private set;}="";
    public double BodyWidth {get;private set;}
    public double BodyHeight {get;private set;}
    public Flyout()
    {
        Title="ALsTaskPulse";
        WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brushes.Transparent;
        ResizeMode=ResizeMode.NoResize;ShowActivated=false;ShowInTaskbar=false;Topmost=true;Focusable=false;
        UseLayoutRounding=true;SizeToContent=SizeToContent.Manual;
        host=new Grid{RenderTransform=slide,Margin=new Thickness(Gutter)};
        Content=host;FontFamily=Skin.Font;
        hwnd=new WindowInteropHelper(this).EnsureHandle();
        Desktop.SetWindowLongW(hwnd,-20,Desktop.GetWindowLongW(hwnd,-20)|0x08000080);
    }
    public void Fill(FrameworkElement child)
    {
        if(child is DockSurface dock)
        {
            // The transparent part of the layered window must not collect
            // input. The dock draws its shadow inside its own fixed bounds.
            if(host.Children.Count==0)
            {
                Background=null;
                host.Margin=new Thickness(0);
                host.Children.Add(dock);
            }
            BodyWidth=dock.Width;BodyHeight=dock.Height;
            if(!IsVisible){Width=BodyWidth;Height=BodyHeight;}
            return;
        }
        if(host.Children.Count==0||!ReferenceEquals(host.Children[0],child))
        {
            host.Children.Clear();host.Children.Add(child);
        }
        if(child is ToastSurface)
        {
            // Flush with the selected display, including on a shared edge
            // between two monitors. Only the vertical shadow needs a margin.
            Background=null;
            host.Margin=new Thickness(0,Gutter,0,Gutter);
        }
        child.Measure(new Size(child is ToastSurface?child.Width:420,double.PositiveInfinity));
        // Setting Width can remeasure the child against the old HWND height.
        var desired=child.DesiredSize;
        BodyWidth=Math.Ceiling(desired.Width);
        BodyHeight=Math.Ceiling(desired.Height);
        if(!IsVisible)
        {
            Width=BodyWidth+host.Margin.Left+host.Margin.Right;
            Height=BodyHeight+host.Margin.Top+host.Margin.Bottom;
        }
    }
    public void At(int x,int y,double scale,bool left,string kind,bool animate)
    {
        var m=host.Margin;
        var next=((int)Math.Round(x-m.Left*scale),(int)Math.Round(y-m.Top*scale),
            (int)Math.Ceiling((BodyWidth+m.Left+m.Right)*scale),(int)Math.Ceiling((BodyHeight+m.Top+m.Bottom)*scale));
        bool show=!IsVisible;
        bool enter=show||Kind!=kind;
        bool reshape=!show&&(Kind is "handle" or "drawer")&&(kind is "handle" or "drawer");
        Kind=kind;
        if(enter&&!reshape)
        {
            host.IsHitTestVisible=true;
            if(kind!="toast")Transition(true,left,animate&&!(show&&kind=="handle"),show);
        }
        if(show||placement!=next)
        {
            placement=next;
            void Place()=>Desktop.SetWindowPos(hwnd,-1,placement.x,placement.y,placement.w,placement.h,0x0010);
            Place();
            if(show){Show();Place();}
        }
    }
    private void Transition(bool enter,bool left,bool animate,bool start=false,Action? after=null)
    {
        int ticket=++motion;
        bool compact=host.Children.Count>0&&host.Children[0] is DockSurface {Outline.Width:<80};
        double distance=(left?-1:1)*(compact?10:24);
        double fromX=start?distance:slide.X,fromAlpha=start?0:host.Opacity;
        double endX=enter?0:distance,endAlpha=enter?1:0;
        void End()
        {
            if(ticket!=motion||enter)return;
            Hide();Kind="";after?.Invoke();
        }
        if(!animate||!Motion.Enabled||Math.Abs(fromAlpha-endAlpha)<.001)
        {
            slide.BeginAnimation(TranslateTransform.XProperty,null);
            host.BeginAnimation(OpacityProperty,null);
            slide.X=endX;host.Opacity=endAlpha;End();return;
        }
        double duration=(enter?164:116)*Math.Max(.5,Math.Abs(endAlpha-fromAlpha));
        var opacity=Motion.Tween(fromAlpha,endAlpha,duration);
        if(!enter)
        {
            opacity.EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseInOut};
            opacity.Completed+=(_,_)=>End();
        }
        slide.X=endX;host.Opacity=endAlpha;
        slide.BeginAnimation(TranslateTransform.XProperty,Motion.Tween(fromX,endX,duration));
        host.BeginAnimation(OpacityProperty,opacity);
    }
    public void Withdraw(bool left,Action? after=null)
    {
        if(!IsVisible){after?.Invoke();return;}
        if(Kind=="leaving")return;
        Kind="leaving";host.IsHitTestVisible=false;
        Transition(false,left,true,after:after);
    }
    protected override void OnClosed(EventArgs e)
    {
        motion++;
        host.BeginAnimation(OpacityProperty,null);
        slide.BeginAnimation(TranslateTransform.XProperty,null);
        base.OnClosed(e);
    }
}
