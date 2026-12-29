// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static ALsTaskPulse.Skin;

namespace ALsTaskPulse;

// Shared slider and numeric editor for the two independent icon preferences.
// Invalid drafts stay editable without changing the last valid preview.
internal sealed class IconNumber:StackPanel
{
    private readonly Slider slider;
    private readonly TextBox input;
    private readonly Border box;
    private readonly TextBlock error;
    private bool syncing;
    public int Value=>(int)slider.Value;

    internal IconNumber(Skin s,double width,string label,string unit,int min,int max,int initial,
        string help,Action<int> changed,int? reset=null)
    {
        slider=new Slider{Template=Control("Range"),Minimum=min,Maximum=max,Value=initial,
            SmallChange=1,LargeChange=reset==null?10:4,TickFrequency=1,IsSnapToTickEnabled=true,
            IsMoveToPointEnabled=true,Width=width-88,Cursor=Cursors.Hand,ToolTip=help};
        AutomationProperties.SetName(slider,label);
        input=new TextBox{Text=initial.ToString(),Width=reset==null?35:25,Padding=new Thickness(0),BorderThickness=new(0),
            TextAlignment=TextAlignment.Center,VerticalContentAlignment=VerticalAlignment.Center,
            Foreground=s.Blue,Background=Brushes.Transparent,CaretBrush=s.Blue,
            FontSize=13,FontWeight=FontWeights.SemiBold,ToolTip=help};
        InputMethod.SetIsInputMethodEnabled(input,false);
        AutomationProperties.SetName(input,"自定义"+label);
        var edit=Line(input,s.Label(unit,11.5,s.Blue,true));
        if(reset is int standard)
        {
            var icon=s.Box(s.Icon("\uE777",s.Blue,11),null,5);
            icon.Width=icon.Height=22;
            var button=s.Action(icon,()=>{SetValue(standard);changed(standard);},"恢复默认"+label);
            button.ToolTip=$"恢复默认大小（{standard} {unit}）";
            edit.Children.Add(Gap(button,3));
        }
        edit.HorizontalAlignment=HorizontalAlignment.Center;
        box=s.Box(edit,s.Tint,7);box.Width=75;box.Height=27;box.BorderThickness=new(1);
        box.ToolTip=help;box.Cursor=Cursors.IBeam;
        box.MouseLeftButtonDown+=(_,_)=>{input.Focus();input.SelectAll();};
        error=s.Label($"请输入 {min} 到 {max} 之间的整数",12,s.Red);
        error.Visibility=Visibility.Collapsed;error.HorizontalAlignment=HorizontalAlignment.Right;
        var title=Line(s.Label(label),Gap(s.Label($"{min}–{max}",11.5,s.Sub),left:9));
        title.ToolTip=help;
        Children.Add(Row(null,title,Line(slider,Gap(box,13))));
        Children.Add(error);
        void Feedback(bool good)
        {
            error.Visibility=good?Visibility.Collapsed:Visibility.Visible;
            box.BorderBrush=!good?s.Red:input.IsKeyboardFocused?s.Blue:null;
        }
        slider.ValueChanged+=(_,_)=>{
            if(syncing)return;
            SetValue(Value);changed(Value);
        };
        input.TextChanged+=(_,_)=>{
            if(syncing)return;
            bool good=TryValue(out int n);
            Feedback(good);
            if(!good)return;
            syncing=true;slider.Value=n;syncing=false;
            changed(n);
        };
        input.GotKeyboardFocus+=(_,_)=>{input.SelectAll();Feedback(TryValue(out _));};
        input.LostKeyboardFocus+=(_,_)=>Feedback(TryValue(out _));
        input.PreviewMouseLeftButtonDown+=(_,e)=>{if(!input.IsKeyboardFocused){e.Handled=true;input.Focus();}};
        input.PreviewKeyDown+=(_,e)=>{
            if(e.Key==Key.Enter){Commit();input.SelectAll();e.Handled=true;}
            if(e.Key is Key.Up or Key.Down)
            {
                input.Text=Math.Clamp(Value+(e.Key==Key.Up?1:-1),min,max).ToString();
                input.SelectAll();e.Handled=true;
            }
        };
    }
    internal void SetValue(int n)
    {
        syncing=true;
        slider.Value=n;input.Text=Value.ToString();
        error.Visibility=Visibility.Collapsed;box.BorderBrush=null;
        syncing=false;
    }
    private bool TryValue(out int n)=>int.TryParse(input.Text,NumberStyles.None,CultureInfo.InvariantCulture,out n)
        &&n>=slider.Minimum&&n<=slider.Maximum;
    internal bool Commit()
    {
        if(!IsEnabled)return true;
        if(TryValue(out var value)){SetValue(value);return true;}
        input.Focus();input.SelectAll();BringIntoView();return false;
    }
}
