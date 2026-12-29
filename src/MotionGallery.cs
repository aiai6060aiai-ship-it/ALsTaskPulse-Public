// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using static ALsTaskPulse.Skin;

namespace ALsTaskPulse;

internal sealed class MotionField:Border
{
    private readonly TextBlock name;
    private readonly Viewbox diagram=new(){Width=37,Height=30};
    public MotionSelection Value {get;private set;}
    public event Action? Changed;
    public MotionField(Skin skin,Settings options,Action browse)
    {
        Value=new(options.Animation,options.DeletedMotions);
        name=skin.Label("",13,skin.Text,true);
        Child=Row(Gap(diagram,right:10),name,skin.Pill("管理动效",browse));
        Accept(Value);
    }
    public void Accept(MotionSelection selection)
    {
        Value=selection;
        name.Text=selection.Selected.Name();
        diagram.Child=new MotionDiagram(selection.Selected);
        Changed?.Invoke();
    }
}

internal sealed class MotionSpeed:StackPanel
{
    private readonly Slider slider;
    public double Value {get=>slider.Value;set=>slider.Value=value;}
    public event Action? Changed;
    public MotionSpeed(Skin skin,double width,double initial)
    {
        Width=width;Orientation=Orientation.Horizontal;VerticalAlignment=VerticalAlignment.Center;
        slider=new Slider{Template=Control("Range"),Minimum=.25,Maximum=2,Value=initial,TickFrequency=.05,
            SmallChange=.05,LargeChange=.25,IsSnapToTickEnabled=true,IsMoveToPointEnabled=true,Width=width-88,
            VerticalAlignment=VerticalAlignment.Center,Cursor=Cursors.Hand,ToolTip="0.25× 至 2.00×，方向键每次调整 0.05×"};
        AutomationProperties.SetName(slider,"动画速率");
        var value=skin.Label($"{initial:0.00}×",12.5,skin.Blue,true);
        slider.ValueChanged+=(_,_)=>{value.Text=$"{Value:0.00}×";Changed?.Invoke();};
        var readout=Line(value,Gap(skin.Icon("\uE777",skin.Blue,10.5),left:6));
        readout.HorizontalAlignment=HorizontalAlignment.Center;
        var reset=skin.Box(readout,skin.Tint,7);reset.Width=75;reset.Height=26;
        Children.Add(slider);
        Children.Add(Gap(skin.Action(reset,()=>Value=1,"恢复 1.00 倍速"),13));
    }
}

internal sealed class MotionGallery:GalleryWindow<MotionPreset>
{
    private const int ListWidth=462;
    private readonly LivePreview sample;
    private readonly MotionSpeed speed;
    private readonly SkinKind skin;
    private readonly bool left;
    private MotionPreset previewMode;
    private bool previewDeleted;
    internal MotionGallery(Settings preferences,MotionSelection initial,bool nested,Action<MotionSelection,double> submit)
        :base(new MotionSelection(initial.Selected,initial.Deleted),nested,"动效","经典","特效","一镜到底")
    {
        skin=preferences.Palette;left=preferences.Left;
        sample=new(ui,preferences,525);
        speed=new(ui,ListWidth-34,preferences.Rate);
        var stops=new UniformGrid{Rows=1,Columns=5};
        var buttons=new Dictionary<double,Button>();
        foreach(double value in new[]{.5,.75,1,1.5,2})
        {
            var button=ui.Pill(value.ToString("0.##")+"×",()=>speed.Value=value,ui.Soft,Muted);
            stops.Children.Add(Gap(button,3,0,3));buttons.Add(value,button);
        }
        void HighlightRate()
        {
            foreach(var (value,button) in buttons)
            {
                bool active=Math.Abs(value-speed.Value)<.001;
                var box=(Border)button.Content;
                box.Background=active?ui.Tint:ui.Soft;
                ((TextBlock)box.Child).Foreground=active?ui.Blue:Muted;
            }
        }
        HighlightRate();
        speed.Changed+=()=>{HighlightRate();Preview(previewMode,previewDeleted,true);};
        var rateTitle=Row(ui.Label("动画速率",14,ui.Text,true),new Grid(),ui.Label("0.25× – 2.00×",12,Muted));
        var rate=Stack(Gap(new Border{Height=1,Background=BorderColor},4,13,4,16),
            Gap(rateTitle,16,0,16,11),speed,Gap(stops,13,13,13));
        rate.Width=ListWidth;rate.Height=154;
        Compose("\uE768",ListWidth,330,sample,()=>submit(new(Selected,Removed),speed.Value),rate);
        Closed+=(_,_)=>sample.Dispose();
    }
    protected override string LabelFor(MotionPreset id)=>id.Name();
    protected override string GroupFor(MotionPreset id)=>id.Group();
    protected override UIElement BuildTiles(MotionPreset[] shown)
    {
        var rows=Stack();
        bool compact=shown.Length>6;
        // Nine presets fit three equal columns. Give the four-card category
        // two balanced rows without shrinking its captions.
        var groups=shown.Chunk(shown.Length==4?2:3);
        foreach(var row in groups)
        {
            var grid=new UniformGrid{Rows=1,Columns=row.Length==1?2:row.Length};
            foreach(var id in row)
            {
                var diagram=new MotionDiagram(id);
                var name=ui.Label(id.Name(),14,ui.Text,true);
                var hint=ui.Label(id.Description(),11.5,Muted);
                hint.HorizontalAlignment=name.HorizontalAlignment=HorizontalAlignment.Center;
                FrameworkElement picture=compact?new Viewbox{Height=49,Child=diagram}:diagram;
                var tile=Tile(id,Stack(picture,Gap(name,top:compact?2:6),Gap(hint,top:compact?2:5)),compact?102:157);
                tile.MouseEnter+=(_,_)=>diagram.Play(speed.Value);
                grid.Children.Add(tile);
            }
            rows.Children.Add(grid);
        }
        return rows;
    }
    protected override void Preview(MotionPreset id,bool deleted,bool play)
    {
        previewMode=id;previewDeleted=deleted;
        var tag=deleted?"已删除":skin.Name();
        sample.Update(id,skin,speed.Value,left,tag+"   ·   "+id.Name(),play);
    }
}
