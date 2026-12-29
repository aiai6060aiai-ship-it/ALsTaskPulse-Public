// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Shape=System.Windows.Shapes.Path;

namespace ALsTaskPulse;

internal sealed partial class Skin
{
    public Button SupportButton(Action click)
    {
        const string title="去爱发电打赏";
        var ink=ColorOf(Dark?"#E9D9FF":"#6034AF");
        var fill=Dark?Fade("#382955","#42283F"):Fade("#F1EDFF","#FFF1F7");
        var rim=Dark?Fade("#7960A0","#8E5677"):Fade("#D6C7FC","#F5C9DE");

        var heart=new Canvas{Width=24,Height=22,VerticalAlignment=VerticalAlignment.Center};
        void Draw(string path,Brush brush)=>heart.Children.Add(new Shape{Data=Motion.Freeze(Geometry.Parse(path)),Fill=brush});
        Draw("M11 20.8 C9.5 19.6 1 14 1 8.4 C1 2.5 7.7 1.1 11 5.4 C14.3 1.1 21 2.5 21 8.4 C21 14 12.5 19.6 11 20.8 Z",
            Fade("#FF6697","#8040F4",53));
        Draw("M12.5 5.6 L7.1 12 H10.5 L9.3 16.9 L15 10 H11.6 Z",Brushes.White);
        Draw("M21 0 Q21.5 2.4 24 3 Q21.5 3.6 21 6 Q20.5 3.6 18 3 Q20.5 2.4 21 0 Z",ColorOf("#B37AFF"));
        var scale=new ScaleTransform();
        heart.RenderTransform=scale;
        heart.RenderTransformOrigin=new(.46,.54);
        var arrow=LineIcon("M1 9 L9 1 M2 1 H9 V8",ink,11,1.5);
        arrow.Opacity=.8;
        var row=Line(heart,Gap(Label(title,13,ink,true),7,0,10),arrow);
        row.HorizontalAlignment=HorizontalAlignment.Center;
        var face=Box(row,fill,9);
        face.Height=34;face.BorderBrush=rim;face.BorderThickness=new(1);
        var button=Action(face,click,title,ink);
        button.Width=154;button.VerticalAlignment=VerticalAlignment.Center;
        button.MouseEnter+=(_,_)=>{
            if(!Motion.Enabled)return;
            var beat=Motion.Tween(1,1.14,125);
            beat.AutoReverse=true;
            scale.BeginAnimation(ScaleTransform.ScaleXProperty,beat);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty,beat);
        };
        return button;
    }
}
