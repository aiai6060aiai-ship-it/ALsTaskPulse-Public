// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;

namespace ALsTaskPulse;

internal sealed partial class TaskArt
{
    // Leave room for the pin to turn upright inside its original button.
    private void Tool(SkinKind kind,Mark mark,SkinKind identity)
    {
        (Brush edge,Brush face,Brush enamel)=kind switch
        {
            SkinKind.Cloud=>(C("334B93"),Shade("FFFFFF","A2CBFF"),Blue),
            SkinKind.Jade=>(Mint,C("0D3332"),Mint),
            SkinKind.Ink=>(C("4D362B"),Cream,C("BC3423")),
            SkinKind.Silver=>(C("3C3F46"),Shade("FFFFFF","CDCED4"),C("F35109")),
            SkinKind.Carbon=>(C("F7D28D"),C("27242A"),C("E1B671")),
            SkinKind.Robot=>(Navy,Ice,C("FF8B3D")),
            SkinKind.Orbit=>(Navy,C("BBAAFF"),Gold),
            SkinKind.Mango=>(Navy,Gold,C("3472F9")),
            SkinKind.Sand=>(Navy,Mint,C("FFD855")),
            SkinKind.Vinyl=>(C("701634"),C("FFDCE5"),C("CA224A")),
            SkinKind.Cinema=>(Navy,Cream,Red),
            SkinKind.Express=>(Navy,White,Red),
            SkinKind.Calico=>(C("401326"),Cream,C("FF7398")),
            SkinKind.Honey=>(Navy,Gold,C("FFFAE5")),
            SkinKind.Polar=>(C("0B3174"),Ice,Blue),
            SkinKind.Knight=>(Navy,Shade("F8FFFF","829DD0"),Gold),
            SkinKind.Jester=>(Plum,Gold,Red),
            SkinKind.Lion=>(Cream,Brass,Wine),
            SkinKind.Wizard=>(Plum,Moon,Gold),
            SkinKind.Ghost=>(GhostLight,C("355479"),Cream),
            SkinKind.RoyalSeal=>(C("FFEBB2"),Wine,Brass),
            _=>throw new ArgumentOutOfRangeException(nameof(kind))
        };
        if(identity.IsGilded())(edge,face,enamel)=(C("FFD575"),BannerArt.Catalog[identity].Flag,Brass);
        if(identity.IsJourney())
        {
            var paint=JourneyCatalog.Get(identity).Paint;
            (edge,face,enamel)=(paint.Dark?paint.Border:Navy,paint.Night,paint.Tool);
        }
        bool fine=kind is SkinKind.Cloud or SkinKind.Jade or SkinKind.Ink or SkinKind.Carbon or SkinKind.Silver;
        double w=fine?1.9:2.3;
        if(mark==Mark.History)
        {
            // The arrow wraps the clock, leaving the hands legible at 21 DIP.
            Path("M5,14 A12,12 0 1 1 6,21 L5,18",face);
            Line("M5,14 A12,12 0 1 1 6,21",edge,w+.35);
            var hands=kind==SkinKind.Lion?Wine:edge;
            Line("M17,9 V16 L22,19",hands,w+.4);
            Circle(17,16,1.9,hands);
            Path("M1.8,8 L5,16 12,10Z",enamel,edge,w*.88);
            return;
        }
        if(mark==Mark.Pin)
        {
            if(kind==SkinKind.Sand)
            {
                Path("M8,2 H24 V8 H22 V14 H25 V17 H28 V21 H18 V29 H14 V21 H4 V17 H7 V14 H10 V8 H8Z",face,edge,2);
                Box(10,4,12,3,0,enamel);Line("M9,17 H23",edge,2);return;
            }
            Line("M16,18 V30",edge,3);
            Path("M10,6 H22 L21,14 Q26,16 26.5,21 H5.5 Q6,16 11,14Z",face,edge,w);
            var head=kind switch
            {
                SkinKind.Knight=>identity.IsBanner()?BannerArt.Catalog[identity].Flag:Ruby,SkinKind.Honey=>edge,
                SkinKind.Jade or SkinKind.Ghost or SkinKind.Carbon=>face,
                _=>enamel
            };
            if(kind==SkinKind.Calico)
                Path("M7,10 L7,2 13,5 Q16,4 19,5 L25,2 V10Z",enamel,edge,w);
            else if(kind is SkinKind.Jester or SkinKind.Wizard)
                Path("M6,7 L16,1.5 26,7 16,12Z",head,edge,w);
            else if(kind==SkinKind.Lion)Crown(16,6,1.38,edge);
            else if(kind==SkinKind.Orbit)
            {
                Circle(16,7,6,enamel,edge,w);
                Tilt(-16,16,7);Oval(16,7,10.5,2.6,null,edge,1.7);dc.Pop();
            }
            else Box(6.8,3,18.4,6.4,fine?1.4:3.1,head,edge,w);
            if(kind is SkinKind.Robot or SkinKind.Knight or SkinKind.Vinyl)
                Line("M10.5,5.6 H16",White,1.55);
            if(kind==SkinKind.Honey)Line("M13,4 V8 M19,4 V8",Gold,2.7);
            if(kind==SkinKind.Cinema)Line("M9,4.5 L12,8 M14.5,4.5 L17.5,8 M20,4.5 L23,8",Cream,1.9);
            if(kind==SkinKind.Polar)Line("M11,4.5 L9,8 M17,4.5 L15,8 M23,4.5 L21,8",White,2.1);
            if(kind==SkinKind.Ghost)Spark(16,12,5.5,GhostLight);
            else if(kind==SkinKind.Knight)Circle(16,15.2,3.35,Brass,Navy,1.55);
            else if(kind==SkinKind.Express)Line("M10,17 H22",enamel,2.8);
            else if(kind==SkinKind.Mango)Line("M13,12 L18,15 13,18",edge,2.1);
            else if(fine)Line("M11,15 H21",enamel,1.6);
            else Line("M10,18 H22",White,1.5);
            return;
        }

        if(kind==SkinKind.Sand)
            Path("M12,2 H20 V6 H25 V11 H30 V21 H25 V26 H20 V30 H12 V26 H7 V21 H2 V11 H7 V6 H12Z",face,edge,w);
        else
        {
            int teeth=kind is SkinKind.Honey or SkinKind.Jade or SkinKind.Ghost or SkinKind.Robot?6:8;
            var gear=new StreamGeometry();
            using(var g=gear.Open())
            {
                for(int i=0;i<teeth;i++)
                {
                    Point At(double offset,double radius)
                    {
                        double a=Math.Tau*(i+offset)/teeth;
                        return new(16+Math.Cos(a)*radius,16+Math.Sin(a)*radius);
                    }
                    var flank=At(-.29,10.9);
                    if(i==0)g.BeginFigure(flank,true,true);
                    else g.LineTo(flank,true,false);
                    g.LineTo(At(-.18,14),true,false);g.LineTo(At(.18,14),true,false);
                    g.LineTo(At(.29,10.9),true,false);
                }
            }
            dc.DrawGeometry(face,Stroke(edge,w),gear);
        }
        switch(kind)
        {
            case SkinKind.Ink:case SkinKind.Sand:
                Box(11,11,10,10,0,enamel,edge,1.75);Box(14,14,4,4,0,face);break;
            case SkinKind.Jester:
                Path("M16,8 L22,16 16,24 10,16Z",enamel,edge,2);break;
            case SkinKind.Vinyl:case SkinKind.Cinema:
                Circle(16,16,7.7,edge);Circle(16,16,4.5,enamel);Circle(16,16,1.65,White);break;
            case SkinKind.Wizard:case SkinKind.Orbit:case SkinKind.Ghost:
                Spark(16,16,8,enamel,edge);break;
            case SkinKind.Calico:
                Circle(16,18.8,4.8,enamel);Circle(10.5,14,2.2,edge);
                Circle(16,11,2.2,edge);Circle(21.5,14,2.2,edge);break;
            case SkinKind.Lion:
                Circle(16,16,7.7,Wine);Crown(16,16,.96,Wine);break;
            case SkinKind.Silver:case SkinKind.Carbon:case SkinKind.Jade:case SkinKind.Cloud:
                Circle(16,16,5.3,null,edge,2);Circle(16,16,2.3,enamel);break;
            default:
                Circle(16,16,6,enamel,edge,2.1);
                if(kind==SkinKind.Knight)Line("M14,18 L18,14",Bronze,2.4);
                else if(kind==SkinKind.Express)Line("M13,16 H19",face,2.2);
                else Circle(16,16,2.25,edge);
                break;
        }
    }
}
