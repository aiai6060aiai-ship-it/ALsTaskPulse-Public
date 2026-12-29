// SPDX-License-Identifier: MPL-2.0
namespace ALsTaskPulse;

internal static class MotionCatalog
{
    public static string Name(this MotionPreset mode)=>mode switch
    {
        MotionPreset.Silk=>"A 柔滑舒展",MotionPreset.Jelly=>"C 果冻回弹",MotionPreset.Ripple=>"D 层叠涟漪",
        MotionPreset.Pixel=>"O 像素拼合",MotionPreset.Funnel=>"P 弧面收放",
        MotionPreset.ArcLift=>"BI 斜弧舒展",MotionPreset.GlidePlane=>"BL 悬面回正",
        MotionPreset.PulseBanner=>"BW 脉线舒展",
        MotionPreset.QuarterTurn=>"CK 横旋展页",
        _=>throw new ArgumentOutOfRangeException(nameof(mode))
    };
    public static bool Continuous(this MotionPreset mode)=>
        mode is MotionPreset.ArcLift or MotionPreset.GlidePlane or MotionPreset.PulseBanner or MotionPreset.QuarterTurn;
    public static string Group(this MotionPreset mode)=>mode.Continuous()?"一镜到底":
        mode is MotionPreset.Pixel or MotionPreset.Funnel?"特效":"经典";
    public static string Description(this MotionPreset mode)=>mode switch
    {
        MotionPreset.Silk=>"平滑展开，轻缓停稳",
        MotionPreset.Jelly=>"弹性拉伸，轻快回弹",
        MotionPreset.Ripple=>"从上到下，依次展开",
        MotionPreset.Pixel=>"像素方块逐格拼合",
        MotionPreset.Funnel=>"沿弧线向屏幕边缘收拢",
        MotionPreset.ArcLift=>"上缘先行，弧边铺开",
        MotionPreset.GlidePlane=>"面板微倾，轻落回正",
        MotionPreset.PulseBanner=>"脉线拉长，归入图标",
        MotionPreset.QuarterTurn=>"竖条横转，顺势展页",
        _=>throw new ArgumentOutOfRangeException(nameof(mode))
    };
}

internal sealed class MotionSelection(MotionPreset selected,IEnumerable<MotionPreset>? removed)
    :GallerySelection<MotionPreset>(selected,removed)
{
    public void Commit(Settings options)
    {
        options.Animation=Selected;
        options.DeletedMotions=Deleted.Count>0?[..Deleted]:null;
    }
}
