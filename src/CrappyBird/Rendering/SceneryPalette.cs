using Microsoft.Xna.Framework;
using CrappyBird.Core;

namespace CrappyBird.Rendering;

/// <summary>Colors of a scenery: sky, background layers, ground and gates.</summary>
/// <param name="SkyTop">Top of the sky.</param>
/// <param name="SkyBottom">Sky at the horizon.</param>
/// <param name="Far">Farthest background layer (hills, skyline, sea).</param>
/// <param name="Near">Nearer background layer (trees, buildings, dunes).</param>
/// <param name="Ground">The ground.</param>
/// <param name="GroundTop">The strip on top of the ground (grass, curb, foam).</param>
/// <param name="Pillar">Main color of the standing pillars.</param>
/// <param name="PillarDetail">Details of the standing pillars (windows, stripes, bark).</param>
/// <param name="Hanging">Main color of the hanging blocks.</param>
/// <param name="HangingDetail">Details of the hanging blocks.</param>
/// <param name="Glow">Lit windows, lamps and stars.</param>
public sealed record SceneryPalette(
    Color SkyTop,
    Color SkyBottom,
    Color Far,
    Color Near,
    Color Ground,
    Color GroundTop,
    Color Pillar,
    Color PillarDetail,
    Color Hanging,
    Color HangingDetail,
    Color Glow)
{
    /// <summary>Returns the colors of a scenery.</summary>
    /// <param name="scenery">The scenery.</param>
    public static SceneryPalette Of(Scenery scenery) => scenery switch
    {
        Scenery.Downtown => new(
            new Color(120, 170, 220), new Color(235, 220, 200), new Color(150, 165, 190), new Color(110, 125, 150),
            new Color(85, 85, 92), new Color(170, 170, 175), new Color(168, 86, 70), new Color(250, 226, 170),
            new Color(230, 180, 40), new Color(40, 40, 46), new Color(255, 230, 150)),
        Scenery.Beach => new(
            new Color(80, 180, 240), new Color(250, 225, 180), new Color(40, 140, 200), new Color(230, 205, 150),
            new Color(240, 215, 160), new Color(255, 245, 225), new Color(245, 245, 240), new Color(220, 60, 60),
            new Color(255, 120, 90), new Color(255, 230, 90), new Color(255, 250, 200)),
        Scenery.StormyNight => new(
            new Color(16, 18, 34), new Color(50, 54, 80), new Color(30, 34, 52), new Color(22, 24, 40),
            new Color(28, 30, 38), new Color(60, 64, 80), new Color(44, 48, 66), new Color(250, 210, 110),
            new Color(70, 74, 92), new Color(110, 114, 132), new Color(255, 240, 160)),
        Scenery.Moon => new(
            new Color(4, 6, 18), new Color(22, 24, 48), new Color(60, 62, 78), new Color(100, 100, 112),
            new Color(150, 150, 158), new Color(190, 190, 196), new Color(205, 212, 224), new Color(80, 220, 255),
            new Color(214, 220, 232), new Color(40, 70, 160), new Color(220, 240, 255)),
        _ => new(
            new Color(100, 185, 245), new Color(205, 236, 252), new Color(140, 200, 140), new Color(90, 160, 90),
            new Color(110, 180, 80), new Color(80, 150, 60), new Color(120, 82, 52), new Color(70, 150, 70),
            new Color(60, 140, 66), new Color(40, 110, 50), new Color(255, 250, 200)),
    };
}
