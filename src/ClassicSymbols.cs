// SPDX-License-Identifier: MPL-2.0
namespace ALsTaskPulse;

internal sealed partial class TaskArt
{
    private void Classic(SkinKind kind,Mark mark)
    {
        switch(kind)
        {
            case SkinKind.Cloud:
                switch(mark)
                {
                    case Mark.Reply:
                        Path("M12,15 Q12,9 18,9 H24 Q30,9 30,15 V19 Q30,23 27,24 L27,28 21,24 H18 Q12,24 12,19Z",C("92D9FF"),White,1.3);
                        dc.PushTransform(new System.Windows.Media.ScaleTransform(.88,.88));
                        Bubble(Shade("539CFF","4553D9"),White,1.5);Dots(14.5,White,wave:true);dc.Pop();break;
                    case Mark.Authorize:
                        Path("M16,2 Q22,6 28,6 V13 Q28,25 16,30 Q4,25 4,13 V6 Q10,6 16,2Z",Shade("58B8FA","4550DF"));
                        Line("M7,10 Q7,20 12,23",Ice,1.6);
                        Keyhole(White,16,15.5,3.15);break;
                    case Mark.Failure:
                        Circle(16,16,13,Shade("FF897C","DA305E"));
                        Line("M7.5,12 Q10,6.5 15,6.5",C("FFBEAC"),1.65);Alert(White,16,16,13);break;
                    case Mark.Complete:
                        Circle(16,16,13,Shade("32C9A2","008570"));
                        Tick(White,3);break;
                }
                break;
            case SkinKind.Jade:
                switch(mark)
                {
                    case Mark.Reply:
                        Path("M3,5 H25 L29,9 V23 H14 L8,28 V23 H3Z",C("113A35"),Mint,1.75);
                        Part(1,()=>Line("M9,10 L13,14 9,18",Mint,2.3));
                        Part(2,()=>Line("M16,18 H22",Mint,2.3));break;
                    case Mark.Authorize:
                        Line("M10,13 V6 L13,3 H19 L22,6 V13",Mint,2.2);
                        Path("M5,12 H27 V25 L23,29 H9 L5,25Z",Mint);
                        Keyhole(C("092F2A"),16,20);break;
                    case Mark.Failure:
                        var hot=C("FF808D");
                        Line("M10,6 H5 V26 H10 M22,6 H27 V26 H22",hot,1.9);
                        Part(1,()=>Cross(hot,16,16,4.6,2.9));break;
                    case Mark.Complete:
                        Line("M10,5 H4 V27 H10 M22,5 H28 V27 H22",C("46AFC8"),1.8);Tick(Ice,2.9);break;
                }
                break;
            case SkinKind.Ink:
                var vermilion=C("B63425");var sepia=C("59392D");
                switch(mark)
                {
                    case Mark.Reply:
                        Path("M6,3 H21 L26,8 V29 H6Z",C("FFF9E8"),sepia,1.6);
                        Line("M20.8,3 V8 H26 M11,11 H18 M11,15 H21 M11,19 H16",sepia,1.45);
                        Part(1,()=>{Box(18,20,10,10,1,vermilion);Line("M21,23 H25 V27 H21Z",Cream,1);});break;
                    case Mark.Authorize:
                        Path("M8,22 Q8,18 12,17 L11,10 C8,1 24,1 21,10 L20,17 Q24,18 24,22Z",sepia);
                        Circle(16,8,2.25,Cream);Box(4,22,24,4,1,vermilion);
                        Part(1,()=>Line("M6,29 H26",vermilion,1.15));break;
                    case Mark.Failure:
                        Tilt(-6);
                        Path("M6,5 Q14,10 27,27 L23,26 16,20 10,13 4,9Z",vermilion);
                        Part(1,()=>Path("M24,4 L28,8 Q18,17 6,28 L4,27 11,18Z",vermilion));
                        Circle(26,18,1.35,vermilion);Circle(4,22,1,vermilion);dc.Pop();break;
                    case Mark.Complete:
                        Tilt(-5);Box(3.5,3.5,25,25,4,C("346754"));
                        Box(6,6,20,20,2,null,Cream,1.1);
                        Path("M8,16 L10,14 14,18 23,9 24,10 14,23Z",Cream);dc.Pop();break;
                }
                break;
            case SkinKind.Silver:
                var carbon=C("363F4B");var orange=C("EB510F");
                switch(mark)
                {
                    case Mark.Reply:
                        Line("M3,18 V26 H29 V18 M5,18 H11 L13,21 H19 L21,18 H27",carbon,1.8);
                        Part(1,()=>Path("M5,9 L15,2 V7 Q26,7 27,16 Q22,11 15,12 V16Z",orange));break;
                    case Mark.Authorize:
                        Line("M9,13 V9 A7,7 0 0 1 23,9 V13",carbon,2.25);
                        Box(5,13,22,15,3,Shade("FFFFFF","D9DEE5"),carbon,1.7);
                        Circle(16,20.5,4.8,null,carbon,1.4);Part(1,()=>Line("M16,20.5 L19,17",orange,2.4));break;
                    case Mark.Failure:
                        Path("M14.5,5 Q16,2 17.5,5 L29,25 Q30,28 27,28 H5 Q2,28 3,25Z",C("F8E5E1"),C("CE3823"),1.9);
                        Alert(C("B91F15"),16,18,10);break;
                    case Mark.Complete:
                        Line("M16,3 A13,13 0 1 0 29,16 M21,4 L21.7,2 M25,6 L26,4 M28,10 L30,9",carbon,2.4);
                        Tick(orange,3.1);break;
                }
                break;
            case SkinKind.Carbon:
                var brass=C("EECB8B");
                if(mark==Mark.Authorize)
                {
                    Line("M10,12 V8 A6,6 0 0 1 22,8 V12",brass,2.1);
                    Circle(16,19,10.6,C("30261C"),brass,1.6);Circle(16,19,8,null,C("AA7E42"),.9);
                    Keyhole(brass,16,18.5);
                }
                else
                {
                    var color=mark==Mark.Failure?C("FF8775"):brass;
                    Circle(16,16,13.5,C("202128"),color,1.4);
                    Part(1,()=>{for(int i=0;i<12;i++){Tilt(i*30);Line("M16,4.8 V6.2",color,1.1);dc.Pop();}});
                    if(mark==Mark.Reply)
                    {
                        Path("M9,12 H23 V19 H16 L12,22 V19 H9Z",brass);
                        Part(2,()=>Line("M12,15 H20",C("3C2B18"),1.5));
                    }
                    else if(mark==Mark.Failure)Alert(color,16,16,11);
                    else Tick(color,2.1);
                }
                break;
        }
    }
}
