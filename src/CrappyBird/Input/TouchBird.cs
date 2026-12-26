using System.Collections.Generic;
using Microsoft.Xna.Framework;
using CrappyBird.Core;
using CrappyBird.Rendering;

namespace CrappyBird.Input;

/// <summary>A finger on the screen.</summary>
/// <param name="Id">Stays the same while the finger is down.</param>
/// <param name="Started">True only on the frame the finger goes down.</param>
/// <param name="Position">Position on the virtual screen (1280x720).</param>
public readonly record struct TouchPoint(int Id, bool Started, Vector2 Position);

/// <summary>
/// Turns fingers into bird commands. The flap is the action that needs the best timing, so the
/// whole screen is its button and it happens when the finger goes down, not when it leaves.
/// Apart from the devices, so it can be unit tested.
/// </summary>
public static class TouchBird
{
    /// <summary>Reads the fingers of one frame.</summary>
    /// <param name="touches">Fingers currently on the screen.</param>
    public static BirdCommand Read(IReadOnlyList<TouchPoint> touches)
    {
        var flap = false;
        var drop = false;
        foreach (var touch in touches)
        {
            if (!touch.Started || TouchLayout.IsOnPause(touch.Position))
            {
                continue;
            }

            if (TouchLayout.IsOnBomb(touch.Position))
            {
                drop = true;
            }
            else
            {
                flap = true;
            }
        }

        return new BirdCommand(flap, drop);
    }
}
