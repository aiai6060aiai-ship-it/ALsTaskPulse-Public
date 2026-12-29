// SPDX-License-Identifier: MPL-2.0
namespace ALsTaskPulse;

internal static class JourneyCatalog
{
    // Each entry owns its palette and frozen track brushes. A gallery preview
    // can run alongside the active desktop skin without changing its colors.
    // Long-edge coverage on the 58-unit canvas, measured at rest and over
    // one loop. Use a constant scale for the whole animation (see --icon-size).
    private sealed record Entry(JourneyArt Art,double Rest,double Loop);
    private static readonly Dictionary<SkinKind,Entry> Entries=new()
    {
        [SkinKind.CitrusBus]=new(new TransitArt(0),0.984,0.984),
        [SkinKind.BlueFerry]=new(new TransitArt(1),1.008,0.997),
        [SkinKind.ForestTrain]=new(new TransitArt(2),0.984,0.978),
        [SkinKind.BerryPlane]=new(new TransitArt(3),1.016,1.017),
        [SkinKind.AlpineGondola]=new(new VoyageArt(0),0.922,0.923),
        [SkinKind.OceanSub]=new(new VoyageArt(1),0.984,0.986),
        [SkinKind.LimeRacer]=new(new VoyageArt(2),0.992,1.002),
        [SkinKind.RainbowBalloon]=new(new VoyageArt(3),0.914,0.916),
        [SkinKind.MintScooter]=new(new HorizonArt(0),0.977,0.985),
        [SkinKind.RescueCopter]=new(new HorizonArt(1),0.992,0.984),
        [SkinKind.CoralSail]=new(new HorizonArt(2),0.977,0.981),
        [SkinKind.RingSaucer]=new(new HorizonArt(3),0.961,0.964),
        [SkinKind.MountainCamper]=new(new BreezeArt(0),0.938,0.943),
        [SkinKind.BlossomBike]=new(new BreezeArt(1),1.016,1.016),
        [SkinKind.SkyAirship]=new(new BreezeArt(2),1.023,1.020),
        [SkinKind.MoonRover]=new(new BreezeArt(3),0.977,0.975),
        [SkinKind.StrawberryVan]=new(new TownArt(0),1.016,1.016),
        [SkinKind.DuckBoat]=new(new TownArt(1),1.055,1.054),
        [SkinKind.WheatTractor]=new(new TownArt(2),1.023,1.021),
        [SkinKind.MailRocket]=new(new TownArt(3),0.922,0.928),
        [SkinKind.CatTram]=new(new FriendsArt(0),0.992,0.992),
        [SkinKind.PenguinSled]=new(new FriendsArt(1),1.039,1.038),
        [SkinKind.PandaRaft]=new(new FriendsArt(2),0.961,0.964),
        [SkinKind.BearParachute]=new(new FriendsArt(3),0.969,0.952),
        [SkinKind.Spacewalk]=new(new CosmosArt(0),0.922,0.921),
        [SkinKind.MarsLander]=new(new CosmosArt(1),1.000,1.000),
        [SkinKind.AuroraSatellite]=new(new CosmosArt(2),1.055,1.044),
        [SkinKind.CandySaturn]=new(new CosmosArt(3),1.016,1.016),
        [SkinKind.AzureShuttle]=new(new DeepSpaceArt(0),0.953,0.943),
        [SkinKind.GoldenHole]=new(new DeepSpaceArt(1),1.016,1.010),
        [SkinKind.CrescentCat]=new(new DeepSpaceArt(2),0.953,0.940),
        [SkinKind.AuroraEarth]=new(new DeepSpaceArt(3),0.922,0.922),
        [SkinKind.SolarFlare]=new(new GalacticArt(0),0.961,0.914),
        [SkinKind.GalaxyWhale]=new(new GalacticArt(1),1.016,0.991),
        [SkinKind.LimeVisitor]=new(new GalacticArt(2),0.977,0.981),
        [SkinKind.RoseComet]=new(new GalacticArt(3),0.977,0.969),
        [SkinKind.StarTrain]=new(new StarportArt(0),0.984,0.983),
        [SkinKind.NebulaJelly]=new(new StarportArt(1),0.906,0.910),
        [SkinKind.FoxPilot]=new(new StarportArt(2),1.016,1.006),
        [SkinKind.Observatory]=new(new StarportArt(3),0.969,0.960),
        [SkinKind.StarPost]=new(new StarlightArt(0),0.977,0.989),
        [SkinKind.LightGlass]=new(new StarlightArt(1),0.992,0.983),
        [SkinKind.StellarKoi]=new(new StarlightArt(2),0.922,0.933),
        [SkinKind.SproutPlanet]=new(new StarlightArt(3),0.891,0.893),
    };
    internal static JourneyArt Get(SkinKind kind)=>Entries[kind].Art;
    internal static double Coverage(SkinKind kind,bool moving)=>moving?Entries[kind].Loop:Entries[kind].Rest;
}
