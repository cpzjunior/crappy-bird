using System;

namespace CrappyBird.Core;

/// <summary>
/// The wind as a smooth function of time: two sine waves of different periods multiplied
/// together give gusts that come and go without ever repeating in an obvious way. Being a
/// function of time (no random state), every replay of a course has the same wind.
/// </summary>
public static class Wind
{
    /// <summary>
    /// How strongly a gust pushes a bird vertically, per unit of wind speed. With the wind
    /// modifier (110 units/s) a full gust is about 15% of gravity: felt, but never unfair.
    /// </summary>
    public const float GustFactor = 2f;

    /// <summary>
    /// Horizontal wind speed at a moment (positive blows forward, negative blows back).
    /// </summary>
    /// <param name="strength">Peak wind speed (<see cref="FlightRules.WindStrength"/>).</param>
    /// <param name="time">Seconds since the flight started.</param>
    public static float SpeedAt(float strength, float time)
    {
        if (strength <= 0f)
        {
            return 0f;
        }

        // A slow swing (about 18 s per cycle) shaped by a faster pulse (about 5 s).
        return strength * MathF.Sin(0.35f * time + 0.7f) * (0.65f + 0.35f * MathF.Sin(1.3f * time));
    }

    /// <summary>
    /// Vertical push on the birds: when the wind blows back (against the flight) it lifts them,
    /// when it blows forward it pushes them down, like air flowing over a wing.
    /// </summary>
    /// <param name="strength">Peak wind speed.</param>
    /// <param name="time">Seconds since the flight started.</param>
    public static float GustAt(float strength, float time) => SpeedAt(strength, time) * GustFactor;
}
