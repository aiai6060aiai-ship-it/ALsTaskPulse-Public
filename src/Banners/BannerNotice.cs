// SPDX-License-Identifier: MPL-2.0
using System.Windows;
using System.Windows.Media;

namespace ALsTaskPulse;

internal sealed partial class TaskArt
{
    // A matching seal identifies the sender even on the compact hover card.
    // Keep the lock and failure cross clear of the seal and its animation.
    private void BannerNotice(BannerArt.Theme theme,Mark mark)
    {
        void Seal(double x,double y,double radius)
        {
            Circle(x,y,radius,theme.Flag,Navy,1.34);
            Circle(x,y,radius-.79,null,Gold,1.06);
            double k=(radius-1.05)/(theme.Gilded?37:25);
            dc.PushTransform(new MatrixTransform(k,0,0,k,x,y));
            theme.Paint(dc,theme.Index,0,BannerArt.Cover);
            dc.Pop();
        }
        switch(mark)
        {
            case Mark.Reply:
                Tilt(-7);
                FoldedLetter(Vellum,Cream,Navy,Bronze);
                Part(1,()=>
                {
                    Path("M11 21 L9 30 15 27 19 30 21 21Z",theme.Flag,Navy,1.42);
                    Seal(16,18,7.86);
                });
                dc.Pop();break;
            case Mark.Authorize:
                Shackle(Steel,Navy);
                Box(4,12,23,16,4,Brass,Navy,1.85);
                Line("M7 15 H24",Cream,1.15);
                Keyhole(Navy,11.7,20.5,2.4);
                Seal(23.5,22,7.49);
                break;
            case Mark.Failure:
                Part(1,()=>Seal(13.27,13.44,11.86));
                Part(2,()=>
                {
                    Circle(22.24,22.14,8.14,Ruby,Navy,1.48);
                    Cross(White,22.24,22.14,3.33,2.48);
                });
                break;
            default: throw new ArgumentOutOfRangeException(nameof(mark));
        }
    }
}
