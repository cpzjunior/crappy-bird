using Microsoft.Xna.Framework;
using NVector2 = System.Numerics.Vector2;

namespace CrappyBird.Rendering;

/// <summary>
/// Converts world positions (Core, <see cref="System.Numerics.Vector2"/>) into screen positions
/// (MonoGame, <see cref="Vector2"/>). The camera only moves horizontally: it keeps the followed
/// bird at a fixed X on the screen, so the world scrolls past it. World Y and screen Y are the
/// same, because the world is exactly one screen tall.
/// </summary>
public sealed class FlightCamera
{
    /// <summary>Screen X where the followed bird is kept: a quarter of the screen, so most of it shows what comes.</summary>
    public const float BirdScreenX = 320f;

    /// <summary>World X of the left edge of the screen.</summary>
    public float Left { get; private set; }

    /// <summary>Screen offset of the current shake.</summary>
    public Vector2 Shake { get; set; }

    /// <summary>World X of the right edge of the screen.</summary>
    public float Right => Left + 1280f;

    /// <summary>Moves the camera so a world X sits at <see cref="BirdScreenX"/>.</summary>
    /// <param name="worldX">X of the followed bird.</param>
    public void Follow(float worldX) => Left = worldX - BirdScreenX;

    /// <summary>Screen position of a world point.</summary>
    /// <param name="world">World position.</param>
    public Vector2 ToScreen(NVector2 world) => new(world.X - Left + Shake.X, world.Y + Shake.Y);

    /// <summary>Screen X of a world X.</summary>
    /// <param name="worldX">World X.</param>
    public float ToScreenX(float worldX) => worldX - Left + Shake.X;

    /// <summary>Screen Y of a world Y.</summary>
    /// <param name="worldY">World Y.</param>
    public float ToScreenY(float worldY) => worldY + Shake.Y;

    /// <summary>True if a horizontal span of the world is (at least partly) on screen.</summary>
    /// <param name="left">Left world X.</param>
    /// <param name="right">Right world X.</param>
    public bool IsVisible(float left, float right) => right >= Left - 40f && left <= Right + 40f;
}
