// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media;

namespace ALsTaskPulse;

internal sealed partial class TaskArt
{
    private const string HeartWing="M3,11 C.5,9 .5,3 5,5 L11,9 V19 Q4,20 3,16 Q0,15 2,11Z";
    private const string HeartStar="M16,1.7 L20.4,10.4 30,11.8 23,18.6 24.7,28.4 16,23.9 7.3,28.4 9,18.6 2,11.8 11.6,10.4Z";
    private const string MailSeal="M16,20 C10,16 9,13 11,11 Q13,9 16,11.7 Q19,9 21,11 C23,13 22,16 16,20Z";
    private void Wings()
    {
        Part(1,()=>Path(HeartWing,White,Navy,1.55));
        Part(2,()=>
        {
            dc.PushTransform(new ScaleTransform(-1,1,16,16));
            Path(HeartWing,White,Navy,1.55);
            dc.Pop();
        });
    }
    private void HeartSymbol(SkinKind kind,Mark mark)
    {
        if(mark==Mark.Complete)
        {
            HeartArt.Draw(dc,kind,GlyphRole.Complete,0,0);
            return;
        }
        if(mark==Mark.Reply)
        {
            switch(kind)
            {
                case SkinKind.WingedHeart:
                    Wings();
                    Path("M11,7 H21 Q26,7 26,13 V18 Q26,23 21,23 H16 L10,28 V23 Q6,22 6,18 V13 Q6,7 11,7Z",Blue,Navy,2);
                    Part(3,()=>Dots(15,White,16,5,1.6));break;
                case SkinKind.HeartRocket:
                    Line("M1.8,15 H8 M4,20 H8",Blue,2.2);
                    Path("M12,6 H23 Q29,6 29,12 V18 Q29,23 24,23 H17 L10,28 V23 Q6,23 6,17 V12 Q6,6 12,6Z",White,Navy,2);
                    Dots(15,Navy,17,4.4,1.5,true);
                    Spark(26,5,4.6,Gold,Navy);break;
                case SkinKind.LoveLetter:
                    Path("M2,13 L16,2 30,13 V27 H2Z",Blue,Navy,2);
                    Part(1,()=>
                    {
                        Box(6,6,20,15,2,White,Navy,1.7);
                        Line("M10,10 H22 M10,14 H18",Blue,1.6);
                    });
                    Path("M2,13 L16,21 30,13 V27 H2Z",White,Navy,1.9);
                    Part(2,()=>
                    {
                        dc.PushTransform(new TranslateTransform(0,6));
                        Path(MailSeal,Red,Navy,1.6);dc.Pop();
                    });break;
            }
            return;
        }
        if(mark==Mark.Authorize)
        {
            Shackle(Blue,Navy);
            switch(kind)
            {
                case SkinKind.WingedHeart:
                    Path("M16,29 C10,25 3,21 3,15 C3,9 10,7 16,12 C22,7 29,9 29,15 C29,21 22,25 16,29Z",Red,Navy,2);
                    Keyhole(White,16,18.4,2.5);break;
                case SkinKind.HeartRocket:
                    Path(HeartStar,Gold,Navy,1.9);
                    Keyhole(Navy,16,16.6,2.5);break;
                case SkinKind.LoveLetter:
                    Box(3,12,26,17,2.3,White,Navy,2);
                    Path("M4,13 H28 L16,23Z",Blue,Navy,1.6);
                    Circle(16,20,6.4,Gold,Navy,1.6);
                    Keyhole(Navy,16,20,2.1);break;
            }
            return;
        }
        switch(kind)
        {
            case SkinKind.WingedHeart:
                Wings();
                Path("M16,28 C10,24 5,18 5,13 C5,7 11,5 16,10 C21,5 27,7 27,13 C27,18 22,24 16,28Z",Red,Navy,1.9);
                Part(3,()=>Line("M17,8 L14,14 18,16 14,22",White,2.3));break;
            case SkinKind.HeartRocket:
                Path(HeartStar,Red,Navy,1.9);
                Part(1,()=>Cross(White,16,16.5,3.3,2.75));break;
            case SkinKind.LoveLetter:
                Tilt(-9);
                Box(2,6,26,19,2.5,White,Navy,2);
                Path("M3,7 H27 L15,17Z",C("D3E4FF"),Navy,1.8);dc.Pop();
                Part(1,()=>{Circle(23,22,7.6,Red,Navy);Cross(White,23,22,2.7,2.4);});break;
        }
    }
}
