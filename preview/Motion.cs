// SPDX-License-Identifier: MPL-2.0
using System;

namespace PulsePreview;

// Preview only. Data and animation clocks never go through the user's Tracker.
internal readonly record struct Scene(bool Open,int Count,bool Expanded)
{
    public static readonly Scene Rest=new(true,5,false);
    public int Visible=>Expanded?Count:Math.Min(3,Count);
    public bool Fold=>Count>3;
}
// The public IDs start at 1 (A–CZ and 01–04).
internal sealed class CatalogItems<T>(params T[] items)
{
    public int Count=>items.Length;
    public T this[int id]=>items[id-1];
}
internal static class Catalog
{
    public const int Slide=5,Scroll=6,Pleat=7,Drop=8;
    public const int Float=9,Deck=10,Focus=11,Wave=12;
    public const int Hinge=13,Split=14,Pixel=15,Funnel=16;
    public const int Louvers=17,Trace=18,Vortex=19,Curl=20;
    public const int Zip=21,Lens=22,Orbit=23,Puzzle=24;
    public const int Satin=25,InkBloom=26,Iris=27,Cube=28;
    public const int Fan=29,Tide=30,Circuit=31,Envelope=32;
    public const int Printer=33,Stardust=34,Vine=35,Flipboard=36;
    public const int Capsule=37,Panorama=38,Parallax=39,Elbow=40;
    public const int Confluence=41,Pendulum=42,Jade=43,Torsion=44;
    public const int Prism=45,Crescent=46,Switchback=47,Elevation=48;
    public const int Folio=49,Vinyl=50,Equalizer=51,Sail=52;
    public const int Infinity=53,Stair=54,Loom=55,Petals=56;
    public const int Quicksilver=57,Harp=58,Arcade=59,Armillary=60;
    public const int ArcLift=61,RoundBloom=62,Sections=63,GlidePlane=64;
    public const int GuideRail=65,Horizon=66,Leaf=67,Frost=68;
    public const int Pearls=69,Diagonal=70,SoftRoll=71,TypeFirst=72;
    public const int Bookmark=73,WindowFrame=74,PulseBanner=75,Columns=76;
    public const int PixelWave=77,PixelRain=78,PixelFlip=79,PixelSwirl=80;
    public const int Catenary=81,WatchHands=82,LogoCradle=83,TypeDrum=84;
    public const int PixelWing=85,PixelFrame=86,PixelBraid=87,PixelRelief=88;
    public const int QuarterTurn=89,TwinTides=90,WaveRows=91,MirrorLift=92;
    public const int Facet=93,Bridge=94,HandFan=95,PaperRoll=96;
    public const int CheckStroke=97,LinkedNotes=98,InboxLift=99,WaterClock=100;
    public const int Glider=101,TimerTrack=102,Concertina=103,Speech=104;
    public static readonly int[] Groups=[1,Slide,Float,Hinge,Louvers,Zip,Satin,Fan,Printer,Capsule,Confluence,Prism,Folio,Infinity,Quicksilver,ArcLift,GuideRail,Pearls,Bookmark,PixelWave,Catenary,PixelWing,QuarterTurn,Facet,CheckStroke,Glider];
    // Publish a focused revision of the earlier BY–CB group without
    // renumbering later designs or changing the default preview build.
#if PREVIEW_BY_CB
    public static int Latest=>PixelWave;
#else
    public static int Latest=>Groups[^1];
#endif
    public static string Range(int first)=>Letters[first]+"–"+Letters[first+3];
    public static readonly CatalogItems<string> Moves=new("柔滑舒展","磁吸快门","果冻回弹","层叠涟漪",
        "侧滑抽屉","垂落卷轴","折纸翻板","水滴聚合",
        "轻弹浮现","叠卡展开","首条速览","脉冲点亮",
        "侧轴翻开","分区展开","像素拼合","弧面收放",
        "百叶翻转","流光描边","旋涡收放","卷角揭页",
        "拉链开合","玻璃透镜","星轨归位","拼图咬合",
        "绸缎飘展","墨迹晕染","光圈开合","立方转面",
        "折扇舒展","潮水漫升","电路唤醒","信笺抽出",
        "小票出纸","星尘汇聚","藤蔓抽芽","机械翻牌",
        "悬浮胶囊","环幕展平","悬层视差","弯轨滑展",
        "双弧合流","悬摆回正","玉环舒展","丝带解旋",
        "棱镜展平","弦月舒展","双弯折返","悬屏抬升",
        "双页对开","黑胶旋展","脉冲起伏","扬帆舒展",
        "双环交叠","悬阶展平","经纬交织","琉璃花开",
        "流银牵引","金弦成幕","青玉回廊","星仪合轨",
        "斜弧舒展","由圆入方","分层轻合","悬面回正",
        "窄栏引页","一线平开","叶形舒展","雾面显影",
        "浮珠凝合","斜边相合","柔卷铺开","浮字成页",
        "书签展平","透窗合拢","脉线舒展","双栏归一",
        "斜浪拼合","像素落雨","棋格翻合","旋流聚合",
        "悬弧展平","双针归位","浮标入栏","字轮展平",
        "像素展翼","方环回填","三带交织","晶格展平",
        "横旋展页","双弧相扣","声纹入列","镜影浮升",
        "菱面舒展","拱桥落页","扇卡归一","侧卷铺页",
        "勾线舒展","双签引页","托盘升页","沙漏流转",
        "纸翼滑展","时码入列","折屏舒展","气泡归行");
    public static readonly CatalogItems<string> Letters=new("A","B","C","D","E","F","G","H","I","J","K","L","M","N","O","P","Q","R","S","T","U","V","W","X","Y","Z","AA","AB","AC","AD","AE","AF","AG","AH","AI","AJ","AK","AL","AM","AN","AO","AP","AQ","AR","AS","AT","AU","AV","AW","AX","AY","AZ","BA","BB","BC","BD","BE","BF","BG","BH","BI","BJ","BK","BL","BM","BN","BO","BP","BQ","BR","BS","BT","BU","BV","BW","BX","BY","BZ","CA","CB","CC","CD","CE","CF","CG","CH","CI","CJ","CK","CL","CM","CN","CO","CP","CQ","CR","CS","CT","CU","CV","CW","CX","CY","CZ");
    public static readonly CatalogItems<string> Descriptions=new("横向先行，柔和地舒展开","纵向先拉开，快速吸附到位","先拉伸再压回，带两次余弹","由近及远，任务逐行跟进",
        "整块侧滑，任务从同侧推入","标题先上提，内容向下铺开","沿横向折痕翻开，收起时叠合","图标拉出水滴，鼓起后铺满",
        "面板整体浮起，轻弹一次停稳","任务卡从一叠散开，铺成列表","先看第一条，再向上下展开","从停靠侧向外逐圈点亮",
        "绕停靠边旋转，正面落定","两个数字分别展开成任务区","像素从停靠侧拼成面板","沿弧面收进贴边条",
        "竖叶依次转正，拼成整页","两束光沿上下边缘描出轮廓","绕中心旋开，向停靠侧收拢","纸角斜向翻过，露出任务",
        "拉头滑过，上下两半逐齿合拢","透镜放大任务，边缘渐渐铺平","图标沿弧线飞入各自的任务行","六块拼图依次对准卡口",
        "波峰从贴边侧传到自由端","墨迹在纸面晕开，显出任务","八片光圈叶片旋开露出列表","任务数字随侧面转向完整列表",
        "山水折扇绕轴打开，铺平为列表","浪尖向上涌，气泡从字间浮起","信号沿线路分流，逐行点亮任务","封口翻开，任务清单从信封抽出",
        "滚轮送纸，清单从出纸口升起","星尘从贴边条飞出，聚成清单","藤蔓分枝，叶片张开露出任务","计数牌沿中轴翻落，换成列表",
        "胶囊横向拉长，底边顺势下沉","窄屏沿弧面舒展，逐渐铺平","玻璃层依次抬起，平稳贴合","图标沿圆角转弯，内弧随之展开",
        "上下两端错位拉开，细腰舒展成面板","从顶端摆出，轻轻回摆后停稳","计数沿环滑行，内圈渐收成面","窄带上下反向扭转，顺势展平",
        "斜角切面向外推开，棱线逐渐展平","上下两端弯成弦月，内弧舒展","长带连续折返两次，缝隙渐合","薄屏从低角度抬起，稳稳朝向正面",
        "两页沿书脊打开，折痕渐渐展平","唱片绕标志旋转，圆边向四角延展","脉冲从贴边侧传开，波峰连成面板","风从帆角鼓起，弧形帆面迎风铺开",
        "双环交叉穿过，环心收拢成面板","三级台阶依次落下，铺成同一平面","经纬缎带交替穿行，逐渐织密","五片琉璃旋开，向四角舒展",
        "标志牵出一线流银，弧面随之铺开","金弦顺着弧线舒展，合成一面薄幕",
        "玉框层层向外推开，内页从深处升起","星环绕轴转正，沿四角收成细边",
        "上沿先展开，下沿沿弧线跟进","圆面向四角舒展，计数顺势落位",
        "标题和两段列表错峰滑出、贴合","面板轻轻侧转，向前靠近并回正",
        "窄栏带出清单，融入左侧留白","细线从中间向上下两侧铺开",
        "两处对角沿叶形弧线舒展","磨砂从上向下退去，文字逐渐清晰",
        "图标与计数分开，再融成一面","两片沿斜边滑动，合缝落定",
        "弯曲的下缘向前送出，逐渐铺平","计数先放大，底板从下方托起",
        "书签轻轻滑出，尾端展平","中间透出背景，清单从侧面铺入",
        "图标里的脉线随面板拉开","两栏并排预览，再滑成上下两行",
        "细小方块沿斜向波峰铺开","方块分列落下，从底部向上堆齐",
        "深浅两组棋格交替翻转，合成整页","像素沿三条旋臂向内聚拢，逐圈归位",
        "两端轻提，弧线随清单展平","两针带着计数滑回各自的标题",
        "图标沿凹口滑向左上角","清单沿弧面向上滚动，轻轻展平",
        "从图标两侧展翅，羽尖拼齐四角","方块撑开一圈窗口，再向中心拼合",
        "三条像素带交错穿过，展成清单","立体方块错落升起，逐排铺平",
        "贴边条横转，顺势向下展开","两弧沿曲线靠拢，合成一页",
        "声纹分成三组，落入任务行","清单向上浮起，倒影渐渐消隐",
        "菱面柔和撑开，四角渐渐铺平","两枚计数撑起拱桥，弧顶向下铺平",
        "三张窄卡轻旋散开，并成一页","卷边贴着桌面滚过，清单随之铺开",
        "对勾两端拉开，转角舒展成页","两条摘要沿细线滑出，上下合拢",
        "清单从托盘升起，前沿融入页底","细流穿过腰间，两侧弧线展平",
        "纸飞机滑出，双翼摊平成页","首项用时沿弧线滑入行尾",
        "三折薄屏展开，折痕随光隐去","气泡轻轻浮起，圆点落进任务行");
    public static readonly CatalogItems<string> Skins=new("浅蓝示例","深绿示例","米白示例","紫色示例");
    public static readonly CatalogItems<string> Numbers=new("01","02","03","04");
    public static readonly CatalogItems<string> Materials=new("轻透瓷面 · 悬浮圆角","深色仪表 · 等宽计时","纸张肌理 · 朱印序号","暮色渐变 · 透明叠层");
    public static readonly (string title,string project,string time)[] Rows=[
        ("整理版本说明","开发者手册","12:43"),
        ("生成周报预览图","每周简报","08:06"),
        ("校对目录页","开发者手册","04:25"),
        ("整理会议纪要","团队日历","02:18"),
        ("检查页面布局","每周简报","00:39"),
        ("优化阅读体验","开发者手册","00:03"),
        ("更新导航图标","DemoBoard","16:40")];
}
internal enum Axis{Width,Height,Content}
internal readonly record struct Response(double Damping,double Frequency)
{
    // These are different trajectories, independent of the time multiplier.
    // Zero frequency is the critically damped limit of the analytic solution.
    public static Response For(int mode,Axis axis,bool opening)=>mode switch
    {
        1=>axis switch
        {
            Axis.Width=>opening?new(29,0):new(16,0),
            Axis.Height=>opening?new(14,0):new(31,0),
            _=>new(15,0)
        },
        2=>axis switch
        {
            Axis.Width=>opening?new(30,25):new(60,20),
            Axis.Height=>opening?new(65,20):new(30,25),
            _=>new(32,26)
        },
        3=>axis switch
        {
            Axis.Width=>new(10.9,23.8),
            Axis.Height=>new(11.7,19.7),
            _=>new(11.3,22.4)
        },
        4=>axis switch
        {
            Axis.Width=>new(15.4,13.6),
            Axis.Height=>new(15.2,15.9),
            _=>new(14,14.1)
        },
        Catalog.Slide=>axis switch
        {
            Axis.Width=>new(16.2,10.4),
            Axis.Height=>new(49,0),
            _=>new(20,9)
        },
        Catalog.Scroll=>axis==Axis.Content?new(13,5):new(9.6,2.8),
        Catalog.Pleat=>axis switch
        {
            Axis.Width=>new(16,6.5),
            Axis.Height=>new(9.9,6.2),
            _=>new(11.3,6.3)
        },
        Catalog.Drop=>axis==Axis.Content?new(13.5,17.2):new(8.4,5.0),
        Catalog.Float=>axis==Axis.Content?new(20.5,12.5):opening?new(14.6,18.6):new(22,8),
        Catalog.Deck=>axis switch
        {
            Axis.Width=>new(17.5,8),
            Axis.Height=>new(8.9,4.6),
            _=>new(14,13.6)
        },
        Catalog.Focus=>axis==Axis.Content?new(16,6):new(9.7,4.6),
        Catalog.Wave=>axis switch
        {
            Axis.Width=>new(19,9),
            Axis.Height=>new(9.5,4.8),
            _=>new(14.5,8.5)
        },
        Catalog.Hinge=>axis==Axis.Content?new(17,12):new(9.8,5.6),
        Catalog.Split=>axis==Axis.Content?new(13.6,11.8):new(8.1,4.1),
        Catalog.Pixel=>axis==Axis.Content?new(12.6,6.5):new(10.1,4.8),
        Catalog.Funnel=>axis==Axis.Content?new(14.3,15.5):new(8.8,4.8),
        Catalog.Louvers=>axis==Axis.Content?new(13.4,8.2):new(9.1,4.8),
        Catalog.Trace=>axis==Axis.Content?new(14.2,6.4):new(8.35,5.1),
        Catalog.Vortex=>axis==Axis.Content?new(13.1,13.8):new(8.6,4.65),
        Catalog.Curl=>axis==Axis.Content?new(12.5,8.1):new(10.2,4.1),
        Catalog.Zip=>axis==Axis.Content?new(14.1,8.5):new(8.5,4.9),
        Catalog.Lens=>axis==Axis.Content?new(13.5,11.9):new(8.65,4.4),
        Catalog.Orbit=>axis==Axis.Content?new(12.9,8.3):new(8.25,4.75),
        Catalog.Puzzle=>axis==Axis.Content?new(13.6,15.2):new(9.45,4.7),
        Catalog.Satin=>axis==Axis.Content?new(12.2,13.1):new(8.9,5.1),
        Catalog.InkBloom=>axis==Axis.Content?new(13.1,6.2):new(8.55,4.55),
        Catalog.Iris=>axis==Axis.Content?new(15.2,8.7):new(8.6,4.7),
        Catalog.Cube=>axis==Axis.Content?new(14.3,12.1):new(9.05,4.85),
        Catalog.Fan=>axis==Axis.Content?new(11.9,9.1):new(8.1,4.55),
        Catalog.Tide=>axis==Axis.Content?new(11.7,6.2):new(8.3,4.65),
        Catalog.Circuit=>axis==Axis.Content?new(14.1,7.8):new(8.65,4.95),
        Catalog.Envelope=>axis==Axis.Content?new(12.5,10.2):new(8.4,4.35),
        Catalog.Printer=>axis==Axis.Content?new(13.4,5.4):new(8.46,4.54),
        Catalog.Stardust=>axis==Axis.Content?new(12.6,7.4):new(8.02,4.53),
        Catalog.Vine=>axis==Axis.Content?new(11.8,7.2):new(8.3,4.46),
        Catalog.Flipboard=>axis==Axis.Content?new(13.1,10.7):new(8.8,4.85),
        Catalog.Capsule=>axis==Axis.Content?new(12.6,6.8):new(7.8,4.38),
        Catalog.Panorama=>axis==Axis.Content?new(11.7,5.3):new(7.44,4.26),
        Catalog.Parallax=>axis==Axis.Content?new(12.1,7.65):new(8.24,4.55),
        Catalog.Elbow=>axis==Axis.Content?new(12.8,6.1):new(7.96,4.34),
        Catalog.Confluence=>axis==Axis.Content?new(11.6,6.3):new(7.32,4.08),
        Catalog.Pendulum=>axis==Axis.Content?new(11.8,8.35):new(7.68,4.16),
        Catalog.Jade=>axis==Axis.Content?new(12.4,5.62):new(7.58,4.25),
        Catalog.Torsion=>axis==Axis.Content?new(11.94,6.51):new(7.15,4.15),
        Catalog.Prism=>axis==Axis.Content?new(12.5,6.95):new(7.39,4.19),
        Catalog.Crescent=>axis==Axis.Content?new(11.45,6.6):new(7.16,4.07),
        Catalog.Switchback=>axis==Axis.Content?new(12.15,7.16):new(7.74,4.25),
        Catalog.Elevation=>axis==Axis.Content?new(12.28,5.64):new(7.23,4.06),
        Catalog.Folio=>axis==Axis.Content?new(11.86,5.61):new(6.87,3.94),
        Catalog.Vinyl=>axis==Axis.Content?new(12.24,6.32):new(6.54,3.85),
        Catalog.Equalizer=>axis==Axis.Content?new(12.16,8.13):new(7.19,4.15),
        Catalog.Sail=>axis==Axis.Content?new(10.98,6.2):new(6.71,3.95),
        Catalog.Infinity=>axis==Axis.Content?new(11.85,6.53):new(6.91,3.95),
        Catalog.Stair=>axis==Axis.Content?new(12.46,6.89):new(6.82,4.14),
        Catalog.Loom=>axis==Axis.Content?new(11.91,6.01):new(7.18,4.01),
        Catalog.Petals=>axis==Axis.Content?new(11.58,6.87):new(6.65,3.99),
        Catalog.Quicksilver=>axis==Axis.Content?new(12.6,5.35):new(5.03,3.27),
        Catalog.Harp=>axis==Axis.Content?new(11.9,5.11):new(4.75,3.25),
        Catalog.Arcade=>axis==Axis.Content?new(12.1,5.82):new(4.95,3.09),
        Catalog.Armillary=>axis==Axis.Content?new(11.43,5.28):new(4.63,3.17),
        Catalog.ArcLift=>axis==Axis.Content?new(13.5,3.26):new(6.11,3.83),
        Catalog.RoundBloom=>axis==Axis.Content?new(13.1,4.75):new(5.61,3.61),
        Catalog.Sections=>axis==Axis.Content?new(13.31,4.12):new(5.69,3.48),
        Catalog.GlidePlane=>axis==Axis.Content?new(12.92,4.6):new(5.78,3.78),
        Catalog.GuideRail=>axis==Axis.Content?new(13.7,3.4):new(5.64,3.58),
        Catalog.Horizon=>axis==Axis.Content?new(12.4,4.1):new(5.21,3.48),
        Catalog.Leaf=>axis==Axis.Content?new(12.3,4.3):new(5.47,3.64),
        Catalog.Frost=>axis==Axis.Content?new(12.05,2.8):new(5.27,3.31),
        Catalog.Pearls=>axis==Axis.Content?new(13.2,4.4):new(5.22,3.37),
        Catalog.Diagonal=>axis==Axis.Content?new(13.8,3.61):new(5.65,3.49),
        Catalog.SoftRoll=>axis==Axis.Content?new(12.75,4.03):new(5.54,3.43),
        Catalog.TypeFirst=>axis==Axis.Content?new(13.7,3.26):new(5.15,3.24),
        Catalog.Bookmark=>axis==Axis.Content?new(13.3,3.48):new(5.51,3.52),
        Catalog.WindowFrame=>axis==Axis.Content?new(13.05,4.08):new(5.37,3.67),
        Catalog.PulseBanner=>axis==Axis.Content?new(13.31,3.26):new(5.48,3.39),
        Catalog.Columns=>axis==Axis.Content?new(12.53,4.48):new(5.47,3.60),
        Catalog.PixelWave=>axis==Axis.Content?new(11.8,5.2):new(4.44,3.29),
        Catalog.PixelRain=>axis==Axis.Content?new(11.3,4.9):new(4.50,3.14),
        Catalog.PixelFlip=>axis==Axis.Content?new(11.65,5.4):new(4.25,3.25),
        Catalog.PixelSwirl=>axis==Axis.Content?new(10.95,5.1):new(4.40,3.07),
        Catalog.Catenary=>axis==Axis.Content?new(12.7,3.36):new(5.41,3.42),
        Catalog.WatchHands=>axis==Axis.Content?new(13.3,3.86):new(5.27,3.51),
        Catalog.LogoCradle=>axis==Axis.Content?new(13.0,3.64):new(5.6,3.28),
        Catalog.TypeDrum=>axis==Axis.Content?new(12.2,3.72):new(5.16,3.63),
        Catalog.PixelWing=>axis==Axis.Content?new(11.6,4.2):new(4.75,3.30),
        Catalog.PixelFrame=>axis==Axis.Content?new(11.9,4.6):new(4.55,3.16),
        Catalog.PixelBraid=>axis==Axis.Content?new(11.1,4.4):new(4.62,3.38),
        Catalog.PixelRelief=>axis==Axis.Content?new(11.3,4.0):new(4.50,3.17),
        Catalog.QuarterTurn=>axis==Axis.Content?new(12.9,3.6):new(5.22,3.32),
        Catalog.TwinTides=>axis==Axis.Content?new(12.46,4.15):new(5.34,3.33),
        Catalog.WaveRows=>axis==Axis.Content?new(13.5,3.9):new(5.5,3.36),
        Catalog.MirrorLift=>axis==Axis.Content?new(12.73,3.85):new(5.25,3.49),
        Catalog.Facet=>new(13.3,3.65),
        Catalog.Bridge=>new(12.7,3.85),
        Catalog.HandFan=>new(13.2,3.94),
        Catalog.PaperRoll=>new(13.1,3.52),
        Catalog.CheckStroke=>new(13.6,3.8),
        Catalog.LinkedNotes=>new(13.1,4.1),
        Catalog.InboxLift=>new(13.5,4.3),
        Catalog.WaterClock=>new(12.9,3.6),
        Catalog.Glider=>new(13.48,4.02),
        Catalog.TimerTrack=>new(13,3.44),
        Catalog.Concertina=>new(12.72,3.56),
        Catalog.Speech=>new(13.42,4.18),
        _=>throw new ArgumentOutOfRangeException(nameof(mode))
    };
}

internal sealed class Spring
{
    public double Value,Velocity;
    private double goal;
    private bool rising;
    public void Snap(double value){Value=goal=value;Velocity=0;}
    public void Step(double target,double dt,int mode,Axis axis)
    {
        if(target!=goal){rising=target>=Value;goal=target;}
        Integrate(target,dt,Response.For(mode,axis,rising));
    }
    public void Integrate(double target,double dt,Response curve)
    {
        var x=Value-target;
        if(x==0&&Velocity==0)return;
        var (d,w)=curve;
        double damp=Math.Exp(-d*dt),q=Velocity+d*x;
        double y,v;
        if(w==0)
        {
            y=damp*(x+q*dt);
            v=damp*q-d*y;
        }
        else
        {
            var (sin,cos)=Math.SinCos(w*dt);
            y=damp*(x*cos+q/w*sin);
            v=damp*(q*cos-w*x*sin)-d*y;
        }
        if(Math.Abs(y)<.00065&&Math.Abs(v)<.033){Snap(target);return;}
        Value=target+y;Velocity=v;
    }
}
internal sealed class Pose
{
    public readonly Spring X=new(),Y=new(),Lines=new(),Count=new(),Fold=new(),Arrow=new();
    public readonly Spring[] Trail=new Spring[7],Drift=new Spring[7];
    public int Mode;
    public Scene Target;
    private double strokeFrom,strokeSpeed,strokeLength,strokeTime;
    private bool strokeOpen;
    public Pose(int mode,Scene state)
    {
        Mode=mode;
        for(int i=0;i<Trail.Length;i++){Trail[i]=new();Drift[i]=new();}
        Reset(state);
    }
    public void Reset(Scene state)
    {
        Target=state;X.Snap(state.Open?1:0);Y.Snap(X.Value);
        strokeOpen=state.Open;strokeLength=strokeTime=0;
        Lines.Snap(state.Visible);Count.Snap(state.Count);
        Fold.Snap(state.Fold?1:0);Arrow.Snap(state.Expanded?1:0);
        for(int i=0;i<Trail.Length;i++){Trail[i].Snap(X.Value);Drift[i].Snap(state.Count);}
    }
    public static double Smooth(double lo,double hi,double x)
    {
        double u=Math.Clamp((x-lo)/(hi-lo),0,1);
        return u*u*(3-2*u);
    }
    // A cosine stroke meets its return with matching position, speed and
    // acceleration. On an early reversal the extra tangent dies away in
    // the first part of the new movement, without snapping the old velocity.
    private void AssemblyStroke(double seconds)
    {
        double end=Target.Open?1:0;
        if(Target.Open!=strokeOpen)
        {
            strokeOpen=Target.Open;
            strokeFrom=X.Value;strokeSpeed=X.Velocity;strokeTime=0;
            strokeLength=Demo.AssemblyHalf*Math.Max(.22,Math.Sqrt(Math.Abs(end-strokeFrom)));
        }
        if(strokeTime>=strokeLength)return;
        strokeTime+=seconds;
        if(strokeTime>=strokeLength-1e-9)
        {
            strokeTime=strokeLength;X.Snap(end);Y.Snap(end);return;
        }
        double u=strokeTime/strokeLength,back=1-u;
        var (sin,cos)=Math.SinCos(Math.PI*u);
        double position=strokeFrom+(end-strokeFrom)*.5*(1-cos)+strokeSpeed*strokeTime*back*back*back;
        double speed=(end-strokeFrom)*Math.PI*sin/(2*strokeLength)+strokeSpeed*back*back*(1-4*u);
        X.Value=Y.Value=Math.Clamp(position,0,1);
        X.Velocity=Y.Velocity=position<0||position>1?0:speed;
    }
    public void Advance(double seconds)
    {
        // Substeps are only required by the followers in the ripple preset.
        var n=Mode==4?Math.Max(1,(int)Math.Ceiling(seconds*240)):1;
        for(int step=0;step<n;step++)
        {
            double h=seconds/n;
            if(Mode is >=Catalog.PixelWave and <=Catalog.PixelSwirl or >=Catalog.Facet and <=Catalog.Speech)
                AssemblyStroke(h);
            else
            {
                X.Step(Target.Open?1:0,h,Mode,Axis.Width);
                Y.Step(Target.Open?1:0,h,Mode,Axis.Height);
            }
            Lines.Step(Target.Visible,h,Mode,Axis.Content);
            Count.Step(Target.Count,h,Mode,Axis.Content);
            Fold.Step(Target.Fold?1:0,h,Mode,Axis.Content);
            Arrow.Step(Target.Expanded?1:0,h,Mode,Axis.Content);
            if(Mode!=4)continue;
            for(int i=0;i<Trail.Length;i++)
            {
                Trail[i].Integrate(i==0?X.Value:Trail[i-1].Value,h,new(48,0));
                Drift[i].Integrate(i==0?Count.Value:Drift[i-1].Value,h,new(79,0));
            }
        }
    }
    // Ease the middle of the stroke without holding an intermediate frame.
    public double Travel
    {
        get
        {
            var t=Math.Clamp(X.Value,0,1);
            if(Mode is >=Catalog.Glider and <=Catalog.Speech)return t+.043*Math.Sin(Math.Tau*t);
            if(Mode is >=Catalog.CheckStroke and <=Catalog.WaterClock)return t+.044*Math.Sin(Math.Tau*t);
            if(Mode is >=Catalog.Facet and <=Catalog.PaperRoll)return t+.047*Math.Sin(Math.Tau*t);
            if(Mode is >=Catalog.PixelWave and <=Catalog.PixelSwirl)return t;
            if(Mode is >=Catalog.PixelWing and <=Catalog.PixelRelief)return t+.048*Math.Sin(Math.Tau*t);
            if(Mode>=Catalog.GuideRail)return t+.036*Math.Sin(Math.Tau*t);
            if(Mode>=Catalog.ArcLift)return t+.048*Math.Sin(Math.Tau*t);
            return Mode>=Catalog.Quicksilver?t+.078*Math.Sin(Math.Tau*t):t;
        }
    }
    // Absolute shape functions work in both directions, including an interrupted gesture.
    // Let the dock subdivide before the pieces get far from their seats.
    // The remaining stroke keeps the cosine timing and its quiet endpoints.
    private double TileSpan(double lead)
    {
        double t=Travel;
        double a=t-.76*t*Math.Pow(1-t,5);
        return a+lead*a*(1-a);
    }
    public double WidthProgress=>Mode switch
    {
        Catalog.Scroll=>Smooth(0,.47,X.Value),
        Catalog.Pleat=>Smooth(0,.71,X.Value),
        Catalog.Drop=>(31*Pull+227*Spread)/258,
        Catalog.Float=>FloatScale,
        Catalog.Deck=>Smooth(0,.285,Y.Value),
        Catalog.Focus=>Smooth(0,.295,X.Value),
        Catalog.Wave=>Smooth(0,.23,Y.Value),
        Catalog.Hinge=>(300*Math.Cos(HingeAngle)/(1+.5*Math.Sin(HingeAngle))-42)/258,
        Catalog.Split=>(122*Smooth(0,.35,X.Value)+136*Smooth(.47,.8,X.Value))/258,
        Catalog.Pixel=>Smooth(.01,.89,X.Value),
        Catalog.Funnel=>Smooth(.015,.763,X.Value),
        Catalog.Louvers=>Smooth(.03,.82,X.Value),
        Catalog.Trace=>Smooth(.15,.63,X.Value),
        Catalog.Vortex=>Smooth(.012,.72,X.Value),
        Catalog.Curl=>Smooth(.06,.74,X.Value),
        Catalog.Zip=>Smooth(.017,.442,X.Value),
        Catalog.Lens=>Smooth(.024,.67,X.Value),
        Catalog.Orbit=>Smooth(.02,.63,X.Value),
        Catalog.Puzzle=>Smooth(.05,.79,X.Value),
        Catalog.Satin=>Smooth(.015,.755,X.Value),
        Catalog.InkBloom=>Smooth(.025,.82,X.Value),
        Catalog.Iris=>Smooth(.018,.47,X.Value),
        Catalog.Cube=>Smooth(.012,.703,X.Value),
        Catalog.Fan=>Smooth(.025,.556,X.Value),
        Catalog.Tide=>Smooth(.025,.377,X.Value),
        Catalog.Circuit=>Smooth(.018,.448,X.Value),
        Catalog.Envelope=>.68*Smooth(.016,.34,X.Value)+.32*Smooth(.48,.93,X.Value),
        Catalog.Printer=>.854*Smooth(.022,.333,X.Value)+.146*Smooth(.68,.94,X.Value),
        Catalog.Stardust=>Smooth(.018,.75,X.Value),
        Catalog.Vine=>Smooth(.043,.801,X.Value),
        Catalog.Flipboard=>Smooth(.019,.416,X.Value),
        Catalog.Capsule=>.88*Smooth(0,.455,X.Value)+.12*Smooth(.316,.881,X.Value),
        Catalog.Panorama=>Smooth(.026,.911,X.Value),
        Catalog.Parallax=>Smooth(.001,.747,X.Value),
        Catalog.Elbow=>Smooth(.005,.639,X.Value),
        Catalog.Confluence=>.665*Smooth(0,.504,X.Value)+.335*Smooth(.41,.92,X.Value),
        Catalog.Pendulum=>.465*Smooth(.007,.583,X.Value)+.535*Smooth(.427,.945,X.Value),
        Catalog.Jade=>.74*Smooth(0,.456,X.Value)+.26*Smooth(.497,.926,X.Value),
        Catalog.Torsion=>Smooth(.023,.808,X.Value),
        Catalog.Prism=>.827*Smooth(.004,.511,X.Value)+.173*Smooth(.486,.939,X.Value),
        Catalog.Crescent=>.753*Smooth(.003,.479,X.Value)+.247*Smooth(.408,.927,X.Value),
        Catalog.Switchback=>.898*Smooth(.018,.539,X.Value)+.102*Smooth(.472,.937,X.Value),
        Catalog.Elevation=>.933*Smooth(.002,.558,X.Value)+.067*Smooth(.524,.91,X.Value),
        Catalog.Folio=>.789*Smooth(.006,.493,X.Value)+.211*Smooth(.402,.948,X.Value),
        Catalog.Vinyl=>.78*Smooth(0,.402,X.Value)+.22*Smooth(.522,.924,X.Value),
        Catalog.Equalizer=>.878*Smooth(.008,.448,X.Value)+.122*Smooth(.382,.955,X.Value),
        Catalog.Sail=>.852*Smooth(.038,.575,X.Value)+.148*Smooth(.531,.93,X.Value),
        Catalog.Infinity=>.916*Smooth(.001,.421,X.Value)+.084*Smooth(.49,.878,X.Value),
        Catalog.Stair=>.938*Smooth(.012,.509,X.Value)+.062*Smooth(.542,.919,X.Value),
        Catalog.Loom=>.784*Smooth(.008,.429,X.Value)+.216*Smooth(.424,.936,X.Value),
        Catalog.Petals=>.896*Smooth(.003,.464,X.Value)+.104*Smooth(.5,.922,X.Value),
        Catalog.Quicksilver=>.847*Smooth(0,.523,Travel)+.153*Smooth(.375,.941,Travel),
        Catalog.Harp=>.745*Smooth(0,.534,Travel)+.255*Smooth(.321,.951,Travel),
        Catalog.Arcade=>.788*Smooth(.016,.495,Travel)+.212*Smooth(.285,.948,Travel),
        Catalog.Armillary=>.841*Smooth(.001,.461,Travel)+.159*Smooth(.419,.956,Travel),
        Catalog.ArcLift=>.829*Smooth(0,.493,Travel)+.171*Smooth(.252,.943,Travel),
        Catalog.RoundBloom=>.557*Smooth(.012,.458,Travel)+.443*Smooth(.448,.938,Travel),
        Catalog.Sections=>.935*Smooth(.005,.531,Travel)+.065*Smooth(.446,.836,Travel),
        Catalog.GlidePlane=>.75*Smooth(.001,.506,Travel)+.25*Smooth(.302,.942,Travel),
        Catalog.GuideRail=>.908*Smooth(.046,.518,Travel)+.092*Smooth(.381,.899,Travel),
        Catalog.Horizon=>.886*Smooth(.002,.487,Travel)+.114*Smooth(.375,.916,Travel),
        Catalog.Leaf=>.706*Smooth(.023,.518,Travel)+.294*Smooth(.371,.933,Travel),
        Catalog.Frost=>.93*Smooth(.001,.51,Travel)+.07*Smooth(.411,.934,Travel),
        Catalog.Pearls=>.649*Smooth(.01,.446,Travel)+.351*Smooth(.397,.896,Travel),
        Catalog.Diagonal=>.875*Smooth(.014,.533,Travel)+.125*Smooth(.381,.937,Travel),
        Catalog.SoftRoll=>.945*Smooth(.005,.495,Travel)+.055*Smooth(.373,.866,Travel),
        Catalog.TypeFirst=>.795*Smooth(.002,.431,Travel)+.205*Smooth(.4,.88,Travel),
        Catalog.Bookmark=>.251*Smooth(.005,.414,Travel)+.749*Smooth(.392,.906,Travel),
        Catalog.WindowFrame=>.836*Smooth(.004,.495,Travel)+.164*Smooth(.375,.875,Travel),
        Catalog.PulseBanner=>.853*Smooth(.024,.448,Travel)+.147*Smooth(.369,.889,Travel),
        Catalog.Columns=>.961*Smooth(.003,.423,Travel)+.039*Smooth(.475,.854,Travel),
        Catalog.PixelWave=>TileSpan(.23),
        Catalog.PixelRain=>TileSpan(.09),
        Catalog.PixelFlip=>TileSpan(.17),
        Catalog.PixelSwirl=>TileSpan(.06),
        Catalog.Catenary=>.912*Smooth(.007,.471,Travel)+.088*Smooth(.385,.897,Travel),
        Catalog.WatchHands=>.603*Smooth(.007,.441,Travel)+.397*Smooth(.389,.914,Travel),
        Catalog.LogoCradle=>.792*Smooth(.002,.435,Travel)+.208*Smooth(.327,.864,Travel),
        Catalog.TypeDrum=>.849*Smooth(.002,.397,Travel)+.151*Smooth(.305,.897,Travel),
        Catalog.PixelWing=>.91*Smooth(.005,.464,Travel)+.09*Smooth(.427,.823,Travel),
        Catalog.PixelFrame=>.937*Smooth(.003,.52,Travel)+.063*Smooth(.445,.859,Travel),
        Catalog.PixelBraid=>.936*Smooth(.003,.428,Travel)+.064*Smooth(.393,.795,Travel),
        Catalog.PixelRelief=>.873*Smooth(.001,.476,Travel)+.127*Smooth(.426,.842,Travel),
        Catalog.QuarterTurn=>.857*Smooth(.003,.527,Travel)+.143*Smooth(.483,.874,Travel),
        Catalog.TwinTides=>.671*Smooth(.006,.424,Travel)+.329*Smooth(.415,.882,Travel),
        Catalog.WaveRows=>.927*Smooth(.004,.426,Travel)+.073*Smooth(.362,.875,Travel),
        Catalog.MirrorLift=>.817*Smooth(.007,.452,Travel)+.183*Smooth(.349,.895,Travel),
        // Keep changing size through the endpoint, so reversing does not
        // consume the first part of the return on an already flat page.
        Catalog.Facet=>.762*Smooth(0,.495,Travel)+.238*Smooth(.364,1,Travel),
        Catalog.Bridge=>.771*Smooth(0,.457,Travel)+.229*Smooth(.357,1,Travel),
        Catalog.HandFan=>.791*Smooth(.003,.474,Travel)+.209*Smooth(.438,1,Travel),
        Catalog.PaperRoll=>.153*Smooth(0,.29,Travel)+.777*Smooth(.129,.872,Travel)+.07*Smooth(.642,1,Travel),
        Catalog.CheckStroke=>.778*Smooth(0,.445,Travel)+.222*Smooth(.353,1,Travel),
        Catalog.LinkedNotes=>.871*Smooth(0,.447,Travel)+.129*Smooth(.416,1,Travel),
        Catalog.InboxLift=>.725*Smooth(0,.418,Travel)+.275*Smooth(.329,1,Travel),
        Catalog.WaterClock=>.486*Smooth(0,.423,Travel)+.514*Smooth(.407,1,Travel),
        Catalog.Glider=>.769*Smooth(.002,.452,Travel)+.231*Smooth(.361,1,Travel),
        Catalog.TimerTrack=>.849*Smooth(0,.414,Travel)+.151*Smooth(.356,1,Travel),
        Catalog.Concertina=>.781*Smooth(0,.51,Travel)+.219*Smooth(.417,1,Travel),
        Catalog.Speech=>.638*Smooth(0,.403,Travel)+.362*Smooth(.467,1,Travel),
        _=>X.Value
    };
    public double FloatScale=>Smooth(0,.34,X.Value)*(.70+.30*X.Value);
    // A 300-DIP door viewed from 600 DIPs projects to exactly 42 DIPs when shut.
    private static readonly double ClosedAngle=Math.Acos(.14/Math.Sqrt(1+.07*.07))-Math.Atan(.07);
    public double HingeAngle=>ClosedAngle*(1-Smooth(.015,.97,X.Value));
    public double FunnelProfile(double distanceToOuterEdge)=>Smooth(.045,.94,1.86*Y.Value-.81*distanceToOuterEdge);
    public double SplitJoin=>Smooth(.785,.957,Y.Value);
    public double SplitGap=>(9+10*Smooth(.13,.42,Y.Value))*(1-SplitJoin);
    public double Pull=>Smooth(0,.51,X.Value);
    public double Spread=>Smooth(.32,.985,X.Value);
    public double ListMotion=>Math.Tanh((Lines.Velocity+Count.Velocity*.3+Fold.Velocity*.5)*.10);
    public double HeightProgress
    {
        get
        {
            double p=Mode>=Catalog.Quicksilver?Travel:Y.Value;
            if(Mode==Catalog.Scroll)return Smooth(.26,.965,p);
            if(Mode==Catalog.Pleat)return Smooth(.16,.995,p);
            if(Mode==Catalog.Drop)return Smooth(.365,.985,p);
            if(Mode==Catalog.Float)return FloatScale;
            if(Mode==Catalog.Deck)return Smooth(.13,.94,p);
            if(Mode==Catalog.Focus)return Smooth(.55,.968,p);
            if(Mode==Catalog.Wave)return Smooth(.0,.24,p);
            if(Mode==Catalog.Hinge)return Smooth(0,.425,p);
            if(Mode==Catalog.Split)return Smooth(.49,.782,p);
            if(Mode==Catalog.Pixel)return Smooth(0,.48,p);
            if(Mode==Catalog.Funnel)return FunnelProfile(0);
            if(Mode==Catalog.Louvers)return Smooth(.02,.36,p);
            if(Mode==Catalog.Trace)return Smooth(.01,.245,p);
            if(Mode==Catalog.Vortex)return Smooth(.038,.76,p);
            if(Mode==Catalog.Curl)return Smooth(.018,.465,p);
            if(Mode==Catalog.Zip)return Smooth(.02,.414,p);
            if(Mode==Catalog.Lens)return Smooth(.075,.884,p);
            if(Mode==Catalog.Orbit)return Smooth(.06,.74,p);
            if(Mode==Catalog.Puzzle)return Smooth(.095,.88,p);
            if(Mode==Catalog.Satin)return Smooth(.03,.52,p);
            if(Mode==Catalog.InkBloom)return Smooth(.01,.615,p);
            if(Mode==Catalog.Iris)
            {
                double circle=Math.Min(300,FullHeight);
                return ((circle-84)*Smooth(.058,.47,p)+(FullHeight-circle)*Smooth(.545,.908,p))/(FullHeight-84);
            }
            if(Mode==Catalog.Cube)return Smooth(.035,.775,p);
            if(Mode==Catalog.Fan)return .55*Smooth(.01,.46,p)+.45*Smooth(.52,.946,p);
            if(Mode==Catalog.Tide)return Smooth(.056,.93,p);
            if(Mode==Catalog.Circuit)return Smooth(.062,.568,p);
            if(Mode==Catalog.Envelope)return .29*Smooth(.02,.36,p)+.71*Smooth(.39,.92,p);
            if(Mode==Catalog.Printer)return Smooth(.18,.93,p);
            if(Mode==Catalog.Stardust)return Smooth(.064,.773,p);
            if(Mode==Catalog.Vine)return Smooth(.086,.819,p);
            if(Mode==Catalog.Flipboard)return Smooth(.065,.584,p);
            if(Mode==Catalog.Capsule)
                return (Smooth(.347,.973,p)*(FullHeight-62)-22*Smooth(.006,.344,p))/(FullHeight-84);
            if(Mode==Catalog.Panorama)return Smooth(.009,.694,p);
            if(Mode==Catalog.Parallax)return Smooth(.043,.729,p);
            if(Mode==Catalog.Elbow)return Smooth(.059,.762,p);
            if(Mode==Catalog.Confluence)return .81*Smooth(.001,.576,p)+.19*Smooth(.473,.94,p);
            if(Mode==Catalog.Pendulum)return .44*Smooth(.02,.581,p)+.56*Smooth(.349,.963,p);
            if(Mode==Catalog.Jade)
            {
                const double ring=42+258*.74;
                return ((ring-84)*Smooth(.039,.456,p)+(FullHeight-ring)*Smooth(.499,.945,p))/(FullHeight-84);
            }
            if(Mode==Catalog.Torsion)return Smooth(.002,.697,p);
            if(Mode==Catalog.Prism)return .696*Smooth(.017,.527,p)+.304*Smooth(.419,.922,p);
            if(Mode==Catalog.Crescent)return .861*Smooth(.003,.552,p)+.139*Smooth(.457,.94,p);
            if(Mode==Catalog.Switchback)return .636*Smooth(.003,.547,p)+.364*Smooth(.502,.953,p);
            if(Mode==Catalog.Folio)return .651*Smooth(.012,.455,p)+.349*Smooth(.394,.941,p);
            if(Mode==Catalog.Vinyl)
            {
                const double diameter=42+258*.78;
                return ((diameter-84)*Smooth(.017,.402,p)+(FullHeight-diameter)*Smooth(.522,.947,p))/(FullHeight-84);
            }
            if(Mode==Catalog.Equalizer)return .61*Smooth(.046,.44,p)+.39*Smooth(.488,.927,p);
            if(Mode==Catalog.Sail)return .895*Smooth(0,.55,p)+.105*Smooth(.509,.917,p);
            if(Mode==Catalog.Infinity)
                return (61*Smooth(.021,.432,p)+(FullHeight-145)*Smooth(.476,.925,p))/(FullHeight-84);
            if(Mode==Catalog.Stair)return .745*Smooth(.002,.5,p)+.255*Smooth(.506,.955,p);
            if(Mode==Catalog.Loom)
                return (158*Smooth(.039,.455,p)+(FullHeight-242)*Smooth(.473,.938,p))/(FullHeight-84);
            if(Mode==Catalog.Petals)
            {
                double diameter=Math.Min(277,FullHeight);
                return ((diameter-84)*Smooth(.018,.465,p)+(FullHeight-diameter)*Smooth(.455,.94,p))/(FullHeight-84);
            }
            if(Mode==Catalog.Quicksilver)
                return (47*Smooth(.036,.506,p)+(FullHeight-131)*Smooth(.388,.962,p))/(FullHeight-84);
            if(Mode==Catalog.Harp)return .681*Smooth(.026,.566,p)+.319*Smooth(.427,.964,p);
            if(Mode==Catalog.Arcade)return .794*Smooth(.002,.494,p)+.206*Smooth(.284,.958,p);
            if(Mode==Catalog.Armillary)
                return (175*Smooth(.006,.459,p)+(FullHeight-259)*Smooth(.439,.942,p))/(FullHeight-84);
            if(Mode==Catalog.ArcLift)
                return .596*Smooth(.016,.509,p)+.404*Smooth(.348,.931,p);
            if(Mode==Catalog.RoundBloom)
                return (101.7*Smooth(.051,.458,p)+(FullHeight-185.7)*Smooth(.448,.934,p))/(FullHeight-84);
            if(Mode==Catalog.Sections)
                return (110*Smooth(.005,.424,p)+(FullHeight-194)*Smooth(.462,.836,p))/(FullHeight-84);
            if(Mode==Catalog.GlidePlane)return .742*Smooth(.009,.517,p)+.258*Smooth(.379,.931,p);
            if(Mode==Catalog.GuideRail)return .742*Smooth(.008,.453,p)+.258*Smooth(.349,.916,p);
            if(Mode==Catalog.Horizon)
                return ((FullHeight-56)*Smooth(.44,.936,p)-28*Smooth(.145,.386,p))/(FullHeight-84);
            if(Mode==Catalog.Leaf)return .49*Smooth(.004,.502,p)+.51*Smooth(.39,.927,p);
            if(Mode==Catalog.Frost)return .916*Smooth(.009,.548,p)+.084*Smooth(.407,.936,p);
            if(Mode==Catalog.Pearls)
                return (115*Smooth(.012,.454,p)+(FullHeight-199)*Smooth(.392,.925,p))/(FullHeight-84);
            if(Mode==Catalog.Diagonal)return .592*Smooth(.003,.491,p)+.408*Smooth(.352,.916,p);
            if(Mode==Catalog.SoftRoll)return .676*Smooth(.02,.489,p)+.324*Smooth(.375,.911,p);
            if(Mode==Catalog.TypeFirst)
                return (62*Smooth(.011,.404,p)+(FullHeight-146)*Smooth(.443,.924,p))/(FullHeight-84);
            if(Mode==Catalog.Bookmark)
                return (163*Smooth(.019,.456,p)+(FullHeight-247)*Smooth(.391,.903,p))/(FullHeight-84);
            if(Mode==Catalog.WindowFrame)
                return (151*Smooth(.029,.464,p)+(FullHeight-235)*Smooth(.399,.902,p))/(FullHeight-84);
            if(Mode==Catalog.PulseBanner)
                return (73*Smooth(.021,.442,p)+(FullHeight-157)*Smooth(.421,.902,p))/(FullHeight-84);
            if(Mode==Catalog.Columns)
                return (109*Smooth(.026,.398,p)+Math.Min(111,FullHeight-193)*Smooth(.45,.657,p)+
                    Math.Max(0,FullHeight-304)*Smooth(.632,.925,p))/(FullHeight-84);
            if(Mode==Catalog.PixelWave)return TileSpan(.115);
            if(Mode==Catalog.PixelRain)return TileSpan(.16);
            if(Mode==Catalog.PixelFlip)return TileSpan(.08);
            if(Mode==Catalog.PixelSwirl)return TileSpan(.064);
            if(Mode==Catalog.Catenary)
                return (54*Smooth(.021,.397,p)+(FullHeight-138)*Smooth(.418,.897,p))/(FullHeight-84);
            if(Mode==Catalog.WatchHands)
                return (114*Smooth(.026,.434,p)+(FullHeight-198)*Smooth(.399,.907,p))/(FullHeight-84);
            if(Mode==Catalog.LogoCradle)
                return (72*Smooth(.013,.406,p)+(FullHeight-156)*Smooth(.359,.894,p))/(FullHeight-84);
            if(Mode==Catalog.TypeDrum)return .586*Smooth(.009,.403,p)+.414*Smooth(.284,.924,p);
            if(Mode==Catalog.PixelWing)return .676*Smooth(.011,.486,p)+.324*Smooth(.364,.902,p);
            if(Mode==Catalog.PixelFrame)return .621*Smooth(.002,.457,p)+.379*Smooth(.428,.909,p);
            if(Mode==Catalog.PixelBraid)return .475*Smooth(.029,.432,p)+.525*Smooth(.397,.898,p);
            if(Mode==Catalog.PixelRelief)return .76*Smooth(.004,.434,p)+.24*Smooth(.451,.923,p);
            if(Mode==Catalog.QuarterTurn)return Smooth(.487,.894,p);
            if(Mode==Catalog.TwinTides)
                return (131*Smooth(.025,.418,p)+(FullHeight-215)*Smooth(.411,.903,p))/(FullHeight-84);
            if(Mode==Catalog.WaveRows)
                return (80*Smooth(.007,.427,p)+(FullHeight-164)*Smooth(.409,.902,p))/(FullHeight-84);
            if(Mode==Catalog.MirrorLift)
                return (59*Smooth(.019,.41,p)+(FullHeight-143)*Smooth(.434,.912,p))/(FullHeight-84);
            if(Mode==Catalog.Facet)
                return (147*Smooth(.008,.483,p)+(FullHeight-231)*Smooth(.381,1,p))/(FullHeight-84);
            if(Mode==Catalog.Bridge)
                return (90*Smooth(.031,.446,p)+(FullHeight-174)*Smooth(.432,1,p))/(FullHeight-84);
            if(Mode==Catalog.HandFan)
                return (111*Smooth(0,.407,p)+(FullHeight-195)*Smooth(.426,1,p))/(FullHeight-84);
            if(Mode==Catalog.PaperRoll)return .712*Smooth(.003,.423,p)+.288*Smooth(.29,1,p);
            if(Mode==Catalog.CheckStroke)
                return (100*Smooth(.012,.432,p)+(FullHeight-184)*Smooth(.426,1,p))/(FullHeight-84);
            if(Mode==Catalog.LinkedNotes)
                return (80*Smooth(.012,.447,p)+(FullHeight-164)*Smooth(.512,1,p))/(FullHeight-84);
            if(Mode==Catalog.InboxLift)
                return (133*Smooth(.035,.507,p)+(FullHeight-217)*Smooth(.321,1,p))/(FullHeight-84);
            if(Mode==Catalog.WaterClock)
                return (147*Smooth(.002,.438,p)+(FullHeight-231)*Smooth(.457,1,p))/(FullHeight-84);
            if(Mode==Catalog.Glider)
                return (102*Smooth(.017,.451,p)+(FullHeight-186)*Smooth(.415,1,p))/(FullHeight-84);
            if(Mode==Catalog.TimerTrack)
                return (34*Smooth(.004,.426,p)+(FullHeight-118)*(.83*Smooth(.446,.814,p)+.17*Smooth(.446,1,p)))/(FullHeight-84);
            if(Mode==Catalog.Concertina)
                return (134*Smooth(0,.449,p)+(FullHeight-218)*Smooth(.322,1,p))/(FullHeight-84);
            if(Mode==Catalog.Speech)
                return (90*Smooth(.012,.402,p)+(FullHeight-174)*(.73*Smooth(.462,.849,p)+.27*Smooth(.462,1,p)))/(FullHeight-84);
            if(Mode==Catalog.Elevation)
            {
                double half=ElevationHeight*.5;
                double depth=half*Math.Sin(ElevationTilt)/ElevationDistance;
                double viewed=2*half*Math.Cos(ElevationTilt)/(1-depth*depth);
                return (viewed-84)/(FullHeight-84);
            }
            return p;
        }
    }
    public double LiveHeight=>Math.Clamp(54*Lines.Value,34,54*6+17);
    public double FoldHeight=>Math.Max(0,Fold.Value*34);
    public double FullHeight=>74+29+LiveHeight+FoldHeight+13+29+54;
    public const double ElevationDistance=610;
    public double ElevationHeight=>84+(FullHeight-84)*Smooth(.003,.764,Y.Value);
    public double ElevationTilt=>1.19*Smooth(0,.391,Y.Value)*(1-Smooth(.449,.945,Y.Value));
    public double BodyWidth
    {
        get
        {
            double p=WidthProgress;
            if(Mode==Catalog.Hinge&&X.Value==0)return 42;
            if(Mode==Catalog.Float)return 42*(1-Smooth(0,.34,X.Value))+300*FloatScale;
            if(Mode==Catalog.Slide)p=Math.Clamp(p,0,1);
            double width=42+258*p;
            if(p>1)width=300+(Mode==3?19:11)*Math.Tanh((width-300)/(Mode==3?19:11));
            if(p<0)width=42+6*Math.Tanh((width-42)/6);
            if(Mode==3)width+=Math.Clamp((Lines.Velocity+Fold.Velocity*.4)*-.31,-9,9)*Smooth(.65,1,p);
            if(Mode==Catalog.Drop)width-=13*ListMotion*Spread;
            return width;
        }
    }
    public double BodyHeight
    {
        get
        {
            double p=HeightProgress;
            double h=84+(FullHeight-84)*p;
            if(Mode is Catalog.Capsule or Catalog.Horizon)return h;
            if(Mode==Catalog.Float)return Math.Min(580,84*(1-Smooth(0,.34,X.Value))+FullHeight*FloatScale);
            if(Mode==Catalog.Focus)h-=16*WidthProgress*(1-p);
            if(Mode==Catalog.Split)h+=30*Smooth(.015,.36,Y.Value)*(1-p)+p*SplitGap;
            if(Mode==Catalog.Scroll)h-=22*Smooth(0,.26,Y.Value)*(1-p);
            if(Mode==Catalog.Drop)h-=11*Pull*(1-p);
            if(p>1)h=FullHeight+(Mode==3?19:9)*Math.Tanh((h-FullHeight)/(Mode==3?19:9));
            if(p<0)h=84+5*Math.Tanh((h-84)/5);
            return Math.Clamp(h,60,580);
        }
    }
    public bool Resting=>X.Value==(Target.Open?1:0)&&Y.Value==X.Value&&Lines.Value==Target.Visible&&
        Count.Value==Target.Count&&Fold.Value==(Target.Fold?1:0)&&Arrow.Value==(Target.Expanded?1:0)&&
        (Mode!=4||Trail[^1].Value==X.Value&&Drift[^1].Value==Count.Value);
}
internal static class Demo
{
    public const double AssemblyHalf=.8;
    // Absolute trigger times in *animation* seconds, shared by all comparisons.
    public static readonly (double at,Scene scene,string label)[] Steps=[
        (0,Scene.Rest,"准备"),(.85,new(false,5,false),"收回贴边条"),
        (1.98,Scene.Rest,"从贴边条展开"),(3.20,new(true,5,true),"展开列表"),
        (4.38,new(true,6,true),"新增任务"),(5.46,new(true,5,true),"减少任务"),
        (6.60,Scene.Rest,"收起列表"),(7.78,new(true,3,false),"减少两项"),
        (8.94,new(true,2,false),"移除一项"),(9.98,new(true,3,false),"新增一项"),
        (11.10,Scene.Rest,"恢复五项")];
    public const double Duration=12.30;
}

