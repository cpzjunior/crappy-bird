using System;

namespace CrappyBird.Core.Controllers;

/// <summary>
/// Personality of a CPU pigeon. Mixing these values creates rivals with different styles: a
/// careful flyer, a daredevil who skims the ground, a sniper who only drops perfect bombs...
/// </summary>
/// <param name="Id">Identifier, useful for logs and tests.</param>
/// <param name="ReactionTime">Seconds between decisions about where to fly (also its delay to notice changes).</param>
/// <param name="FlightNoise">Random error, in world units, of the altitude it aims for.</param>
/// <param name="SafetyMargin">Fraction of the opening it keeps away from the pillars (0 = skims them).</param>
/// <param name="AimError">Random error, in world units, of where it thinks a bomb will land.</param>
/// <param name="BombEagerness">0 to 1: chance of trying to bomb a target it can reach.</param>
/// <param name="AimWindow">Fraction of half a target's width it accepts as "on target" before dropping.</param>
/// <param name="CrumbHunger">0 to 1: chance of going out of its way for a crumb.</param>
/// <param name="LowFlying">Fraction of the opening it flies below the middle, to bomb sooner (risky).</param>
public sealed record CpuProfile(
    string Id,
    float ReactionTime,
    float FlightNoise,
    float SafetyMargin,
    float AimError,
    float BombEagerness,
    float AimWindow = 0.6f,
    float CrumbHunger = 0.3f,
    float LowFlying = 0f)
{
    /// <summary>Beginner: slow to react, wobbly and a poor shot. Meant to be beaten by first-time players.</summary>
    public static CpuProfile Rookie { get; } = new("rookie", 0.30f, 34f, 0.10f, 40f, 0.45f, 0.8f, 0.2f);

    /// <summary>Intermediate: steady flight, decent aim.</summary>
    public static CpuProfile Challenger { get; } = new("challenger", 0.18f, 18f, 0.18f, 18f, 0.75f, 0.6f, 0.45f);

    /// <summary>Expert: quick, steady and precise; bombs almost everything.</summary>
    public static CpuProfile Master { get; } = new("master", 0.09f, 8f, 0.24f, 7f, 0.95f, 0.45f, 0.6f, 0.1f);

    /// <summary>
    /// A rough 1-100 strength estimate, used to decide duels between two CPUs in a career
    /// bracket without simulating them.
    /// </summary>
    public int Rating
    {
        get
        {
            var score = (0.36f - ReactionTime) * 110f
                + (40f - FlightNoise) * 0.9f
                + (45f - AimError) * 0.9f
                + BombEagerness * 25f
                + SafetyMargin * 20f
                + CrumbHunger * 5f;

            // The raw score goes from about 0 (weakest park pigeon) to about 125 (strongest moon
            // pigeon); map it to 1-100 so ratings never saturate and always keep the order.
            return Math.Clamp((int)MathF.Round((score + 5f) / 135f * 100f), 1, 100);
        }
    }
}
