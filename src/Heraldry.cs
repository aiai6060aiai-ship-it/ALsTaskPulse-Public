// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;

namespace ALsTaskPulse;

internal sealed partial class TaskArt
{
    private static readonly Brush Bronze=C("763808"),Wine=C("851126"),Plum=C("301650"),
        Moon=C("E7D7FF"),GhostLight=C("87F8DC"),Steel=C("AFC6E8");
    private static Brush Brass=>Shade("FFE575","DB8118");
    private static Brush Vellum=>Shade("FFFEED","F3C47B");
    private static Brush Ruby=>Shade("FF5550","AC0026");

    private void Heraldry(SkinKind kind,Mark mark)
    {
        switch(mark)
        {
            case Mark.Reply: Letter(kind);break;
            case Mark.Authorize: Warrant(kind);break;
            case Mark.Failure: BrokenEmblem(kind);break;
            default: throw new ArgumentOutOfRangeException(nameof(mark));
        }
    }
    private void FoldedLetter(Brush paper,Brush flap,Brush edge,Brush crease)
    {
        Box(2.5,6.5,27,19.5,2.2,paper,edge,2);
        Line("M3.8,24.6 L13,16 M28.2,24.6 L19,16",crease,1.35);
        Path("M3,8 Q3,6.5 5,6.5 H27 Q29,6.5 29,8 L17.5,17.5 Q16,18.8 14.5,17.5Z",flap,edge,1.65);
        Line("M6.3,8 H25.7",White,1.15);
    }
    private void Crown(double x,double y,double scale,Brush edge)
    {
        dc.PushTransform(new TranslateTransform(x,y));
        dc.PushTransform(new ScaleTransform(scale,scale));
        Path("M-6,-3 L-2.7,-.5 0,-4.7 2.7,-.5 6,-3 4.7,3 H-4.7Z",Brass,edge,1.25);
        Line("M-4,1.3 H4",Cream,1);
        dc.Pop();dc.Pop();
    }
    private void Letter(SkinKind kind)
    {
        switch(kind)
        {
            case SkinKind.Knight:
                Tilt(-7);
                FoldedLetter(Vellum,Cream,Navy,Bronze);
                Part(1,()=>Path("M12.5,20 L11,29 15,26.7 18,29 19.6,19Z",Red,Navy,1.45));
                Circle(16,18,5.4,Ruby,Navy,1.7);
                Circle(16,18,3.8,null,C("FF8E53"),.9);
                Spark(16,18,3.2,Gold);
                dc.Pop();break;
            case SkinKind.Jester:
                Tilt(6);
                FoldedLetter(Cream,C("B693FB"),Plum,Plum);
                Path("M4,9 L8,13 5,17 3.5,15 V10Z M28,9 L24,13 27,17 28.5,15 V10Z",Red);
                Part(1,()=>
                {
                    Path("M16,11.5 L21.4,17.8 16,24 10.6,17.8Z",Gold,Plum,1.7);
                    Path("M16,14 L18.8,17.8 16,21.5 13.2,17.8Z",Red);
                });
                Part(2,()=>Circle(4.5,24,2.3,Gold,Plum,1.3));Part(3,()=>Circle(27.5,24,2.3,Gold,Plum,1.3));
                dc.Pop();break;
            case SkinKind.Lion:
                FoldedLetter(Shade("FFE38A","F3A82C"),Ruby,Wine,Bronze);
                Line("M5,10.5 L16,19 27,10.5",Gold,1.25);
                Part(1,()=>Crown(16,17,1.16,Bronze));
                Path("M12,24.6 L16,22 20,24.6Z",Wine);
                break;
            case SkinKind.Wizard:
                Path("M3,13 L14,4 Q16,2 18,4 L29,13 V26 H3Z",Violet,Moon,1.4);
                Part(1,()=>
                {
                    Tilt(-9);Box(7,7,17,16,1,Cream,Plum,1.5);
                    Line("M10,10 H21 M10,13 H17",C("B275A8"),1.45);dc.Pop();
                });
                Path("M3,12 L16,19 29,12 V25 Q29,27 27,27 H5 Q3,27 3,25Z",Shade("DDBFFF","9370FF"),Plum);
                Line("M4,25 L12,18 M28,25 L20,18",Violet,1.55);
                Part(2,()=>Spark(16,19,6.1,Gold,Plum));Part(3,()=>Spark(26.5,6.5,3.9,Cream));Spark(5,5,2.5,Gold);
                break;
            case SkinKind.Ghost:
                Part(1,()=>Path("M6,12 Q-1,9 1.8,4 Q5,7 12,6 M26,12 Q33,9 30.2,4 Q27,7 20,6",GhostLight,Navy,1.25));
                Box(3,8,26,19,3,Shade("E7FFF9","73C9D2"),Navy);
                Line("M5,25 L13,17 M27,25 L19,17",C("36718A"),1.5);
                Path("M4,9 H28 L16,20Z",GhostLight,Navy,1.6);
                Part(2,()=>
                {
                    Path("M8,15 Q11,14 14,17 L15,14 16,16 18,14 19,17 Q22,14 25,15 Q23,16 23,20 Q19,18 16,23 Q13,18 9,20 Q10,17 8,15Z",Navy);
                    Circle(15,18, .8,Cream);Circle(18,18,.8,Cream);
                });
                break;
            case SkinKind.RoyalSeal:
                Tilt(-5);
                FoldedLetter(Shade("F6DAA0","D7903C"),Vellum,Bronze,C("9C5628"));
                Line("M4.5,11 L16,20 27.5,11 M4,24 H28",Cream,1);
                Path("M12,18 L9,29 14.5,26 16,23 20.5,29 22.8,27 20,18Z",Wine,Bronze,1.2);
                Part(1,()=>
                {
                    Circle(16,18,6.6,Shade("EF5242","840B19"),Bronze,1.4);
                    Circle(16,18,5.15,null,C("FFAB55"),.9);
                    Crown(16,18.4,.75,Wine);
                });dc.Pop();
                break;
        }
    }

    private void Warrant(SkinKind kind)
    {
        switch(kind)
        {
            case SkinKind.Knight:
                Shackle(Steel,Navy);
                Path("M5,12 H27 V21 Q26,27 16,30 Q6,27 5,21Z",Brass,Navy,2);
                Line("M7.4,14.2 H24.6 M9,23 Q10,25 15,27",Cream,1.4);
                Circle(8.5,18,1.15,Bronze);Circle(23.5,18,1.15,Bronze);
                Keyhole(Navy,16,20.2);break;
            case SkinKind.Jester:
                Shackle(Gold,Plum);
                Path("M16,8 L29,18 16,30 3,18Z",Ruby,Gold,2);
                Path("M16,11 L24,18 16,26 8,18Z",Cream,Plum,1.4);
                Keyhole(Plum,16,18,2.2);
                Circle(4,18,2.6,Gold,Plum,1.4);Circle(28,18,2.6,Gold,Plum,1.4);break;
            case SkinKind.Lion:
                Shackle(Brass,Wine);
                Box(5,12,22,16,3,Ruby,Wine);
                Line("M7.4,14 H24.6 M7.4,25.7 H24.6",Gold,1.3);
                Part(3,()=>Crown(16,9,1.1,Bronze));Keyhole(Cream);break;
            case SkinKind.Wizard:
                Tilt(42);
                Line("M16,13 V30 M16,27 H21 M16,22.5 H20",Plum,5.8);
                Line("M16,13 V30 M16,27 H21 M16,22.5 H20",Gold,2.9);
                Path("M16,1 L23,8 16,16 9,8Z",C("8856D3"),Gold,2);
                Part(1,()=>Spark(16,8,4,Moon));dc.Pop();
                Spark(6,8,3.1,Moon);Spark(26,22,3,Cream);break;
            case SkinKind.Ghost:
                Shackle(GhostLight,Navy);
                Path("M5,27 V16 Q5,10 16,8 Q27,10 27,16 V27 Q16,31 5,27Z",Shade("92B8DD","445C83"),Navy,2);
                Path("M9,26 V17 Q9,13 16,11 Q23,13 23,17 V26Z",C("1C334F"),GhostLight,1.3);
                Keyhole(GhostLight,16,19,2.8);break;
            case SkinKind.RoyalSeal:
                Tilt(44);
                Path("M14,12 H18 V22 H23 V25 H20 V27 H23 V30 H14Z",Brass,Bronze,1.5);
                Line("M16,15 V27",Cream,1.2);
                Circle(16,9,7.3,Brass,Bronze,1.5);Circle(16,9,5,null,Cream,1.2);
                Part(1,()=>{Circle(16,9,4,Ruby,Bronze,1.15);Spark(16,9,3.3,Gold);});
                Line("M12.8,17 H19.2",Bronze,2.6);Line("M13,16.5 H19",Gold,1.25);dc.Pop();
                Spark(7,6.4,3,C("DA941E"));break;
        }
    }

    private void BrokenEmblem(SkinKind kind)
    {
        switch(kind)
        {
            case SkinKind.Knight:
                Part(1,()=>
                {
                    Path("M3,8 L14,3 11,12 15,16 11,19 14,29 Q3,24 3,15Z",Ruby,Navy,2);
                    Line("M5,10 L10,8 M6,15 Q6,21 10,23",Gold,1.6);
                });
                Part(2,()=>
                {
                    Path("M19,3 L29,7 V15 Q29,24 18,29 L16,21 21,17 16,11Z",C("CC1530"),Navy,2);
                    Line("M21,7 L26.5,9 V15",Gold,1.6);
                });break;
            case SkinKind.Jester:
                Part(1,()=>{Tilt(-14);Box(4,5,16,22,2.4,Gold,Plum,1.7);dc.Pop();});
                Tilt(11);Box(9,3,18,24,2.4,Cream,Plum,1.7);
                Path("M13,5 L15,8 13,11 11,8Z M23,19 L25,22 23,25 21,22Z",Red);
                Cross(Red,18,15,3.9,3.4);dc.Pop();break;
            case SkinKind.Lion:
                Line("M6,5 V29",Bronze,3);Circle(6,4,2.6,Gold,Bronze,1.5);
                Part(1,()=>
                {
                    Path("M8,6 Q13,4 18,6 T29,6 L24,11 29,15 25,17 28,22 Q23,24 18,22 T8,22Z",Ruby,Wine);
                    Cross(Cream,17,14,3.5,2.6);
                });break;
            case SkinKind.Wizard:
                Tilt(12);
                Path("M11,6 H21 V11 Q31,17 25,26 Q21,31 11,28 Q1,22 11,11Z",Moon,Plum,2);
                Part(1,()=>Path("M8,17 Q12,14 17,17 Q22,20 25,17 Q26,28 16,28 Q6,27 8,17Z",C("F54775")));
                Part(2,()=>Box(9,3,14,4,1.4,Gold,Plum,1.6));Cross(White,16,21,3,2.1);dc.Pop();
                Part(3,()=>Circle(5,9,2,Red));Spark(26,7,3.3,Gold);break;
            case SkinKind.Ghost:
                Path("M5,27 V15 Q5,5 16,5 Q27,5 27,15 V28 L21,25 16,29 11,25Z",Shade("FFE5D2","FF7889"),Navy);
                Cross(Navy,11.5,15,2.1,1.7);Cross(Navy,20.5,15,2.1,1.7);
                Part(1,()=>Oval(16,21,2.1,2.8,Navy));break;
            case SkinKind.RoyalSeal:
                Part(1,()=>Path("M9,19 L5,30 11,27 14,30 16,19 M18,19 L21,30 24,27 28,29 24,17",Wine,Bronze,1.2));
                Circle(16,14.5,12,Shade("FFCF72","A6581E"),Bronze,1.5);
                Circle(16,14.5,9.7,Shade("DD3942","830B18"),Gold,1.25);
                Circle(16,14.5,8.2,null,Wine,1.2);
                Part(2,()=>Cross(Cream,16,14.5,4.1,2.7));break;
        }
    }
}
