// SPDX-License-Identifier: MPL-2.0
namespace ALsTaskPulse;

internal sealed partial class TaskArt
{
    private void Illustration(SkinKind kind,Mark mark)
    {
        bool reply=mark==Mark.Reply,lockup=mark==Mark.Authorize;
        switch(kind.LayoutKind())
        {
            case SkinKind.Robot:
                if(lockup)
                {
                    Shackle(Ice,Navy);Box(4,12,24,17,4,Blue,Navy,2);Box(7,15,18,11,2.5,Navy);
                    Keyhole(Ice);Circle(26,12,2.5,Gold,Navy,1.4);
                }
                else
                {
                    if(!reply)Tilt(9);
                    Line("M16,10 V5",Navy,2.6);Circle(16,4,2.4,reply?Gold:Red,Navy,1.7);
                    Box(1.5,13,29,8,2,reply?Blue:Red,Navy);
                    Path("M9,7 H23 Q27,7 27,12 V22 Q27,25 23,25 H15 L9,29 V25 Q5,25 5,21 V12 Q5,7 9,7Z",White,Navy,2);
                    Box(7.5,10,17,12,3,Navy);
                    if(reply)Dots(16,Ice,16,5,1.55,true);
                    else { Cross(C("FF816C"),12,16,2,1.95);Cross(C("FF816C"),20,16,2,1.95);dc.Pop(); }
                }
                break;
            case SkinKind.Orbit:
                if(reply)
                {
                    Tilt(-10);Bubble(Shade("9B8CFF","6151D4"),Navy);
                    Dots(14.5,White);
                    Tilt(-11);Line("M3,12 C-8,22 14,26 28,17",Navy,3.3);Line("M3,12 C-8,22 14,26 28,17",White,1.5);
                    Part(1,()=>Circle(27.3,17.4,3,Red,Navy,1.5));dc.Pop();dc.Pop();
                    Part(2,()=>Spark(24,4.4,3.4,Gold,Navy));
                }
                else if(lockup)
                {
                    Shackle(C("CCBFFF"),Navy);Circle(16,19.5,10,Blue,Navy,2);
                    Part(3,()=>
                    {
                        Tilt(-22);Line("M6,13 C-5,17 13,26 26,21 Q31,19 26,16",Navy,4);
                        Line("M6,13 C-5,17 13,26 26,21 Q31,19 26,16",Moon,2);dc.Pop();
                    });
                    Keyhole(White,16,18,2.45);Spark(27,8,3.5,Gold,Navy);
                }
                else
                {
                    Part(1,()=>Path("M6,13 L17,4 16,9 30,2 24,15 29,14 20,25Z",Gold,Navy));
                    Circle(12.5,19,10.5,Shade("FF8556","FA3755"),Navy,2.2);
                    Cross(White,12.5,19,3.9,2.9);
                }
                break;
            case SkinKind.Mango:
                if(reply)
                {
                    Tilt(-10);
                    Part(1,()=>Line("M1.7,14 H11 M3,18 H10 M4,22 H12",Navy,1.85));
                    Box(7,7,22.6,18,2.4,White,Navy,2.05);
                    Path("M8,8 L18,18 29,8Z",Blue,Navy,1.65);
                    Line("M9,23 L15,17 M27,23 L21,17",Navy,1.65);dc.Pop();
                    Part(2,()=>Spark(25.4,4.7,3.5,White,Navy));
                }
                else if(lockup)
                {
                    Shackle(Blue,Navy);Box(4,12,24,17,2,Shade("FFD765","FAAE33"),Navy,2);
                    Part(3,()=>Path("M12,13 H20 V28 H12Z",White));
                    Keyhole(Navy,16,20,2.5);
                }
                else
                {
                    Path("M3,10 L16,4 29,10 V24 L16,30 3,24Z",Gold,Navy);
                    Path("M3,10 L16,15 29,10 V23 L16,29 3,23Z",C("FFA327"),Navy);
                    Line("M9,8 L22,13 V19 M16,15 V27",Navy,1.5);
                    Part(1,()=>Circle(23,21,8.2,Red,Navy));Alert(White,23,21,8.5);
                }
                break;
            case SkinKind.Sand:
                if(reply)
                {
                    Path("M2,7 H30 V26 H2Z",Mint,Navy,2);
                    Part(1,()=>Path("M3,8 H29 V11 H25 V14 H21 V17 H18 V20 H14 V17 H11 V14 H7 V11 H3Z",White,Navy,2));
                    Line("M4,23 H7 V20 H10 M28,23 H25 V20 H22",Blue,2.2);
                }
                else if(lockup)
                {
                    Part(1,()=>Path("M7,13 V6 H10 V3 H22 V6 H25 V13 H21 V8 H11 V13Z",Blue,Navy,2));
                    Path("M4,12 H28 V26 H25 V29 H7 V26 H4Z",Mint,Navy,2.1);
                    Path("M13,16 H19 V21 H18 V25 H14 V21 H13Z",Navy);
                }
                else
                {
                    Path("M9,3 H23 V6 H26 V9 H29 V23 H26 V26 H23 V29 H9 V26 H6 V23 H3 V9 H6 V6 H9Z",C("FA5346"),Navy,2);
                    Part(1,()=>Path("M8,8 H12 V11 H14 V14 H18 V11 H20 V8 H24 V12 H21 V15 H19 V17 H21 V20 H24 V24 H20 V21 H18 V18 H14 V21 H12 V24 H8 V20 H11 V17 H13 V15 H11 V12 H8Z",Cream));
                }
                break;

            case SkinKind.Vinyl:
                var cherry=C("471529");var rose=C("FEB3C0");
                if(reply)
                {
                    Bubble(cherry,null);
                    Part(1,()=>
                    {
                        Line("M14,17 V11 L22,9 V16",Cream,1.8);
                        Oval(11.8,18,3,2.5,Cream);Oval(19.8,17,3,2.5,Cream);
                    });
                    Line("M5.5,12 Q6,8 10,8",rose,1.2);
                }
                else
                {
                    if(lockup)Line("M10,12 V8 A6,6 0 0 1 22,8 V12",cherry,3);
                    double y=lockup?19:16;
                    Circle(16,y,lockup?11:14,cherry);
                    foreach(double radius in new[]{9.3,11.4,12.8})if(!lockup||radius<11)Circle(16,y,radius,null,C("99536C"),.75);
                    Circle(16,y,lockup?7.5:8,Red);
                    if(lockup)Keyhole(Cream,16,19,2.5);
                    else
                    {
                        Part(1,()=>Cross(White,16,16,3,2.4));
                        Line("M22,2 L20,5 23,7 21,10 M7,28 L11,25 10,23",Cream,1.6);
                    }
                }
                break;
            case SkinKind.Cinema:
                if(reply)
                {
                    Path("M4,12 H28 V23 Q28,25 25,25 H16 L10,29 V25 H6 Q4,25 4,23Z",C("FF7553"),Navy,2);
                    Box(4,10,24,5,1,Navy);
                    Part(1,()=>
                    {
                        Tilt(-13,4,10);Box(4,6,24,5,1,Navy);
                        Line("M9,7 L12,10 M16,7 L19,10 M23,7 L26,10",Cream,2.4);dc.Pop();
                    });
                    Dots(20,Navy);
                }
                else if(lockup)
                {
                    Shackle(Gold,Navy);Box(3,12,26,17,2,Navy);
                    Box(8,14,16,13,1,Gold);Keyhole(Navy,16,20,2.3);
                    for(int i=0;i<3;i++)foreach(int x in new[]{5,25})Box(x,14+i*4.7,2,3,.5,Cream);
                }
                else
                {
                    Tilt(-9);Box(3,6,26,20,2,Navy);Box(5,10,22,12,1,Red);
                    for(int i=0;i<4;i++)foreach(int y in new[]{7,23})Box(6+i*5.5,y,3.4,2,.5,Cream);
                    Part(1,()=>Cross(White,16,16,3.4,2.6));dc.Pop();
                }
                break;
            case SkinKind.Express:
                var theme=kind.IsJourney()?JourneyCatalog.Get(kind).Paint:null;
                var outline=theme?.Border??Navy;
                var paint=theme?.Cool??Red;
                var paper=theme?.Night??White;
                if(reply)
                {
                    Tilt(-6);
                    Path("M3,6 H29 V12 A3.7,3.7 0 0 0 29,19 V24 H14 L8,29 V24 H3 V19 A3.7,3.7 0 0 0 3,12Z",paint,outline,2);
                    Line("M20,8 V10 M20,14 V16 M20,20 V22",theme?.Night??Cream,1.45);
                    Part(1,()=>Path("M7,14 L12,9 V12 Q17,12 17,19 Q15,15 12,16 V19Z",paper));
                    dc.Pop();
                }
                else if(lockup)
                {
                    Shackle(C("BBCDE5"),outline);Box(4,12,24,16,3,paint,outline);
                    Box(5,17,22,6,0,paper);Circle(16,20,6,Gold,Navy,1.5);Keyhole(Navy,16,20,2);
                }
                else
                {
                    Line("M16,14 V30",outline,3);Circle(16,14,12.5,Red,outline,2);
                    Circle(16,14,10.3,null,White,1);
                    Part(1,()=>Cross(White,16,14,4.4,3));Line("M9,29 H23",outline,2.2);
                }
                break;
            case SkinKind.Calico:
                var fur=C("41192A");var pink=C("FF93B2");
                if(lockup)
                {
                    Shackle(pink,fur);
                    Path("M5,17 L4,9 Q5,7 12,12 H20 Q27,7 28,9 L27,18 Q31,29 16,29 Q1,29 5,17Z",pink,fur,2);
                    Keyhole(fur,16,20);Line("M7,21 H9 M23,21 H25",White,2.4);
                }
                else
                {
                    Path("M4,14 L5,5 Q6,2 13,8 Q16,7 19,8 Q26,2 27,5 L28,14 Q33,26 17,25 L10,29 V25 Q-.5,24 4,14Z",White,fur,2);
                    Path("M6,12 L7,6 11.5,9Z",pink);Path("M19,9 L25,6 26,13 22,16Z",C("FFB14C"));
                    if(reply)
                    {
                        Dots(17,fur,16,5.8,1.8);
                        Part(1,()=>Line("M3,18 L1,17 M4,20 L1,21 M29,18 L31,17 M28,20 L31,21",fur,1.6));
                    }
                    else
                    {
                        Cross(fur,11,15,2,1.9);Cross(fur,21,15,2,1.9);
                        Part(1,()=>Oval(16,21,2.5,2.2,Red,fur,1.4));
                    }
                }
                break;

            case SkinKind.Honey:
                var ink=C("2E1A13");
                if(reply)
                {
                    Part(1,()=>Path("M8,15 C-6,6 6,-1 10,12 C12,1 22,6 11,15Z",C("BCEBFF"),ink,1.75));
                    Path("M4,19 Q4,12 11,12 H23 Q30,12 30,19 Q30,26 23,26 H16 L10,30 V26 Q4,25 4,19Z",Gold,ink,2);
                    Dots(19,ink,17);Part(2,()=>Line("M23,7 L25,4 M26,9 L29,8",ink,1.85));
                }
                else if(lockup)
                {
                    Shackle(Gold,ink);
                    Path("M5,14 L16,9 27,14 V24 L16,30 5,24Z",Shade("FFE77F","FFA300"),ink,2);
                    Line("M8,16 L16,12 24,16",White,1.45);Keyhole(ink);
                }
                else
                {
                    Path("M16,2 L28,9 V23 L16,30 4,23 V9Z",Gold,ink,2);
                    Path("M5,12 L9,10 V22 L5,20Z M27,12 L23,10 V22 L27,20Z",ink);
                    Alert(C("AC3016"),16,16,13);
                }
                break;
            case SkinKind.Polar:
                if(reply)
                {
                    Path("M3,13 L16,4 29,13 V27 H3Z",Blue,Navy);
                    Part(1,()=>
                    {
                        Box(7,3,18,20,1,White,Navy,1.7);
                        Path("M10,10 L16,5 V8 C20,8 22,10 22,14 Q20,11 16,12 V15Z",Red);
                    });
                    Path("M3,13 L16,21 29,13 V26 Q29,28 27,28 H5 Q3,28 3,26Z",C("BEE5FF"),Navy,2);
                    Line("M5,26 L12,19 M27,26 L20,19",Navy,1.65);
                    Line("M13,26 L15,23 M17,26 L19,23",Red,2.2);
                }
                else if(lockup)
                {
                    Shackle(Blue,Navy);Box(4,12,24,17,2.6,White,Navy,2);
                    for(int i=0;i<6;i++)dc.DrawLine(Stroke(i%2==0?Red:Blue,2.2),new(6+i*3.5,16),new(8+i*3.5,13.5));
                    Keyhole(Navy,16,22,2.5);
                }
                else
                {
                    Tilt(-8);Box(2,5,26,19,2,C("DAF2FF"),Navy,2);
                    Line("M4,7 L15,16 26,7 M4,22 L11,14",Blue,2);dc.Pop();
                    Part(1,()=>{Circle(22,21,8.9,Red,Navy,2);Cross(White,22,21,3.5,2.4);});
                }
                break;
            default: throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }
}
