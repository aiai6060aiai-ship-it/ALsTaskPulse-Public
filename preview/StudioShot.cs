// SPDX-License-Identifier: MPL-2.0
namespace PulsePreview;

internal static partial class Program
{
    // Independent of the live preview window. The stage never tracks or
    // scales a moving panel. All four columns have the same optical size.
    private static BitmapSource StudioShot(Pose[] poses,double time,bool dockOnly,bool film)
    {
        bool solo=poses.Length==1;
        bool passage=poses[0].Mode is >=Catalog.PixelWing and <=Catalog.PixelRelief;
        bool pixels=passage||poses[0].Mode is >=Catalog.PixelWave and <=Catalog.PixelSwirl;
        // Give each animation half the chat width in the short loop. The
        // widescreen and portrait films retain their native camera positions.
        bool forms=poses[0].Mode is >=Catalog.Facet and <=Catalog.Speech;
        bool grid=(pixels||forms)&&!film&&dockOnly&&!solo;
        double w=grid?720:solo?432:1344,h=grid?1024:solo?540:film||!dockOnly?756:560;
        double scale=grid?1:solo?2.5:film?10d/7:.9375;
        double foot=solo?h-33:h-32;
        return Render(w,h,scale,d=>
        {
            const string paper="#F5F7FA",secondary="#B3BFCD";
            if(film)
            {
                d.Box(0,0,w,h,0,Tint("#243042","#0F141E",78));
                d.DrawEllipse(Glow("#364D6179"),null,new(.19*w,0),w*.65,h*.81);
            }
            else d.Box(0,0,w,h,0,"#1B2533");
            if(grid)
            {
                d.Line(360,22,360,941,"#27D5EBFF",1);
                d.Line(24,480,696,480,"#27D5EBFF",1);
            }
            for(int i=0;i<poses.Length;i++)
            {
                int m=poses[i].Mode;
                double row=480*(i/2);
                double x=grid?180+360*(i%2):solo?w*.5:168+336*i;
                double mid=grid?row+260:solo?270:h*.5+(film||!dockOnly?6:3);
                double title=grid?row+33:solo?35:film||!dockOnly?53:38;
                var (code,light)=m switch
                {
                    Catalog.Facet=>("#B6C4FA","#333E578E"),
                    Catalog.Bridge=>("#A6DDDB","#30276671"),
                    Catalog.HandFan=>("#C7BFE5","#3549527C"),
                    Catalog.PaperRoll=>("#A5CDEA","#34285978"),
                    Catalog.CheckStroke=>("#9CE0D2","#2D297675"),
                    Catalog.LinkedNotes=>("#B5CDFE","#3532538A"),
                    Catalog.InboxLift=>("#D0C6FE","#28485092"),
                    Catalog.WaterClock=>("#9EDFFF","#2D296581"),
                    Catalog.Glider=>("#A9D4F9","#3441749B"),
                    Catalog.TimerTrack=>("#95E0D8","#2B357E81"),
                    Catalog.Concertina=>("#CBCBFF","#35485491"),
                    Catalog.Speech=>("#BBCAFF","#2E3D7398"),
                    Catalog.PixelWing=>("#94CEFF","#395277CB"),
                    Catalog.PixelFrame=>("#8FEDD4","#3031A383"),
                    Catalog.PixelBraid=>("#FFB79D","#32CA7D69"),
                    Catalog.PixelRelief=>("#CBB6FF","#397D61D0"),
                    Catalog.PixelWave=>("#8AC6FF","#384784CA"),
                    Catalog.PixelRain=>("#83E5D5","#3227978A"),
                    Catalog.PixelFlip=>("#FFCA92","#2FAD7748"),
                    Catalog.PixelSwirl=>("#C6AAFF","#358266C8"),
                    Catalog.Quicksilver=>("#B8D8FF","#6389BCF6"),
                    Catalog.Harp=>("#EACAA1","#58D8AC81"),
                    Catalog.Arcade=>("#9DDECA","#5976C3B2"),
                    >=Catalog.ArcLift=>("#C2D2E6","#314F6580"),
                    _=>("#E7BFA7","#6490A3D6")
                };
                if(film)
                    d.DrawEllipse(Glow(light),null,new(x+24,mid-9),solo?284:213,solo?256:316);
                if(i!=0&&!grid)d.Line(336*i,34,336*i,h-84,"#27D5EBFF",.78);
                double tx=solo?31:x-70;
                d.Text(Catalog.Letters[m],tx,title,solo?14.5:17,code,530,0,Mono);
                double divider=tx+(solo?32:37);
                d.Line(divider,title-8,divider,title+8,"#62D4DEEA",.93);
                d.Text(Catalog.Moves[m],divider+(solo?13:16),title-.45,solo?17:21.5,paper,560);
                PanelArt.Draw(d,poses[i],1,x,mid,false,-1,time,darkStage:true);
            }
            if(!solo)d.Line(31,foot-31,w-31,foot-31,"#38CFDBEC",.85);
            d.Brand(31,foot-11,22);
            d.Text("ALsTaskPulse",62,foot,solo?13.1:15,paper,600);
            string series=passage?"像素拼合 · 一镜到底":pixels?"像素拼合 · 双向拼合版":"一镜到底";
            d.Text(series,solo?w-31:w/2,foot,solo?12:14,secondary,500,solo?1:.5);
            string speed=film?(dockOnly?"0.50×   /   60 FPS":"1.00×   /   60 FPS"):"0.50×";
            d.Text(speed,w-31,solo?35:foot,solo?11.3:13,secondary,500,1,Mono);
        });
    }
}
