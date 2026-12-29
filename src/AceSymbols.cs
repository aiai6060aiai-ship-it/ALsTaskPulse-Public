// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media;

namespace ALsTaskPulse;

internal sealed partial class TaskArt
{
    private void AceSymbol(Mark mark)
    {
        switch(mark)
        {
            case Mark.Complete:
                WingedAceArt.Draw(dc,GlyphRole.Complete,0,0);
                break;
            case Mark.Authorize:
                Shackle(Gold,Navy);
                dc.PushTransform(new MatrixTransform(.60,0,0,.52,16,19.5));
                Path(WingedAceArt.Spade,Navy,Navy,2.5);
                dc.Pop();
                Keyhole(Gold,16,19.2,2.15);
                break;
            case Mark.Reply:
                Tilt(-8);
                Box(5,2.6,21,26.8,3,White,Navy,2);
                Line("M8.5,9.7 L10.4,5.4 12.3,9.7 M9,8.6 H11.8",Navy,1.3);
                dc.Pop();
                Path("M9,11 H26 Q30,11 30,15 V20 Q30,24 26,24 H18 L12,28 V24 H9 Q5,24 5,20 V15 Q5,11 9,11Z",
                    C("0068FF"),Navy,1.8);
                Dots(17.5,White,17.5,5,1.65,true);
                break;
            case Mark.Failure:
                Tilt(9);
                Box(5.5,2.7,21,26.6,3,White,Navy,2);
                Line("M8.4,9.4 L10.3,5.3 12.2,9.4 M9,8.4 H11.6",Red,1.35);
                Line("M19.8,22.6 L21.7,26.7 23.6,22.6 M20.4,23.6 H23",Red,1.35);
                dc.Pop();
                Part(1,()=>{Circle(16,16,8,Red,Navy,1.7);Cross(White,16,16,3,2.55);});
                break;
        }
    }
}
