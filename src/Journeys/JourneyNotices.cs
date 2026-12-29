// SPDX-License-Identifier: MPL-2.0
namespace ALsTaskPulse;

internal sealed partial class TaskArt
{
    // Short variations on the ticket, lock, stop sign and completion stamp.
    // Keep wheels close to the ground, let flights climb and vessels rock.
    private static Pose JourneyPose(SkinKind kind,Signal signal,double p)
    {
        (double lift,double bank,double beats)=kind switch
        {
            SkinKind.CitrusBus=>(.9,2,2), SkinKind.BlueFerry=>(1.9,7,1.1),
            SkinKind.ForestTrain=>(.6,1,2.6), SkinKind.BerryPlane=>(3.8,-8,1.3),
            SkinKind.AlpineGondola=>(1.4,8,1.2), SkinKind.OceanSub=>(2.4,-4,1),
            SkinKind.LimeRacer=>(.5,-3,2.8), SkinKind.RainbowBalloon=>(3.6,5,1),
            SkinKind.MintScooter=>(1.2,-5,2.2), SkinKind.RescueCopter=>(2.8,3,2.4),
            SkinKind.CoralSail=>(2.1,-8,1.4), SkinKind.RingSaucer=>(2.7,6,1.9),
            SkinKind.MountainCamper=>(1.4,3,1.8), SkinKind.BlossomBike=>(1.1,5,2),
            SkinKind.SkyAirship=>(2.9,-3,1.1), SkinKind.MoonRover=>(2.2,4,1.8),
            SkinKind.StrawberryVan=>(.8,4,2), SkinKind.DuckBoat=>(1.6,-7,1.8),
            SkinKind.WheatTractor=>(1.5,-3,2.5), SkinKind.MailRocket=>(4.1,-5,1.4),
            SkinKind.CatTram=>(.7,-2,2.3), SkinKind.PenguinSled=>(1.1,-6,1.6),
            SkinKind.PandaRaft=>(1.7,6,1.3), SkinKind.BearParachute=>(3.1,8,1.5),
            SkinKind.Spacewalk=>(2.5,-7,1.1), SkinKind.MarsLander=>(2.3,2,1.7),
            SkinKind.AuroraSatellite=>(2.6,-6,2), SkinKind.CandySaturn=>(1.5,8,1.6),
            SkinKind.AzureShuttle=>(4.2,-4,1.8), SkinKind.GoldenHole=>(1.2,9,2.1),
            SkinKind.CrescentCat=>(1.9,-5,1.5), SkinKind.AuroraEarth=>(1.3,4,1),
            SkinKind.SolarFlare=>(2.1,5,2.6), SkinKind.GalaxyWhale=>(2.9,-7,1.2),
            SkinKind.LimeVisitor=>(2.2,7,2.2), SkinKind.RoseComet=>(3.7,-9,1.9),
            SkinKind.StarTrain=>(1.2,-2,2.7), SkinKind.NebulaJelly=>(3.4,4,1.5),
            SkinKind.FoxPilot=>(2.4,-8,2.3), SkinKind.Observatory=>(1.3,6,1.4),
            SkinKind.StarPost=>(2.5,3,2.1), SkinKind.LightGlass=>(1.7,-9,1.3),
            SkinKind.StellarKoi=>(3.2,7,1.7), SkinKind.SproutPlanet=>(2,5,1.2),
            _=>throw new ArgumentOutOfRangeException(nameof(kind))
        };
        double drift=Pendulum(p,beats),hop=Hit(p,.31,.24,.54);
        var pose=new Pose();
        switch(signal)
        {
            case Signal.Input:
                pose.Body=Move(1.8*drift,-lift*hop,bank*drift);
                pose.A=Move(x:-2.6*Hit(p,.46,.17,.34));
                break;
            case Signal.Approval:
                pose.Body=Move(1.1*drift,-lift*.55*hop,bank*.74*drift,cy:23);
                pose.A=Move(y:-1.4*hop);
                pose.B=Move(angle:12*drift,cy:20);
                break;
            case Signal.Error:
                pose.Body=Move(x:1.3*drift,y:-.32*lift*hop,angle:bank*drift,cy:29);
                pose.A=Zoom(1+.27*hop,16,14);
                break;
            case Signal.Success:
                pose.Body=Move(1.2*drift,-lift*hop,bank*drift,1+.07*hop,1+.07*hop);
                break;
        }
        return pose;
    }
}
