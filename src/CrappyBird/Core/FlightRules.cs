using System;

namespace CrappyBird.Core;

/// <summary>
/// Fixed geometry of the world, in world units. One world unit is one pixel of the 1280x720
/// virtual screen, which keeps the numbers in the docs easy to picture.
/// </summary>
public static class FlightWorld
{
    /// <summary>Y of the ground line (Y grows downward, like on the screen).</summary>
    public const float GroundY = 640f;

    /// <summary>Highest point a bird can reach: flapping above it does nothing.</summary>
    public const float CeilingY = 40f;

    /// <summary>X where every flight starts; the first gate comes well after it.</summary>
    public const float StartX = 0f;

    /// <summary>Altitude of the birds at the start.</summary>
    public const float StartY = 300f;

    /// <summary>
    /// How far the rival of a duel starts from <see cref="StartY"/> (negative = higher). Both birds
    /// fly at the same X, so without this offset the ghost would hide exactly behind the player.
    /// </summary>
    public const float RivalStartOffsetY = -70f;

    /// <summary>World units per displayed meter (distance score and HUD).</summary>
    public const float UnitsPerMeter = 20f;
}

/// <summary>
/// Every number that shapes a flight. Stages, free flight options and modifiers only produce
/// different values of this record (with <c>with</c> expressions); the simulation code is the
/// same for all of them.
/// </summary>
/// <param name="ForwardSpeed">Horizontal speed at the start, in units per second.</param>
/// <param name="SpeedRamp">Speed gained per second of flight (0 keeps the speed constant).</param>
/// <param name="MaxForwardSpeed">Top horizontal speed, however long the flight.</param>
/// <param name="Gravity">Downward acceleration of the birds, in units per second squared.</param>
/// <param name="FlapSpeed">Upward speed a flap sets (it replaces the vertical speed, as in Flappy Bird).</param>
/// <param name="MaxFallSpeed">Terminal falling speed, so a long fall stays controllable.</param>
/// <param name="BirdRadius">Collision radius of a bird.</param>
/// <param name="GateSpacing">Average distance between two gates.</param>
/// <param name="GateWidth">Width of a gate's pillars.</param>
/// <param name="GapSize">Height of the opening the bird flies through.</param>
/// <param name="AmmoCapacity">Bombs the belly holds; 0 means unlimited.</param>
/// <param name="DropCooldown">Minimum seconds between two bombs of the same bird.</param>
/// <param name="BombGravity">Downward acceleration of the bombs.</param>
/// <param name="BombDrag">How fast a bomb loses the bird's forward speed (per second, exponential).</param>
/// <param name="TargetSpeedScale">Multiplies the walking and driving speed of the targets.</param>
/// <param name="CrumbChance">Chance of a bread crumb between two gates (0 to 1).</param>
/// <param name="HawkChance">Chance of a hawk between two gates (0 to 1).</param>
/// <param name="HawkSpeed">Speed of a hawk flying against the birds.</param>
/// <param name="WindStrength">Peak wind speed: pushes bombs sideways and gusts lift or sink the birds.</param>
/// <param name="Darkness">True at night: only the area around the player's bird is lit.</param>
/// <param name="CourseLength">Distance to the finish line; 0 means an endless flight.</param>
/// <param name="AimGuide">True to show where a bomb would land (a learning aid).</param>
public sealed record FlightRules(
    float ForwardSpeed,
    float SpeedRamp,
    float MaxForwardSpeed,
    float Gravity,
    float FlapSpeed,
    float MaxFallSpeed,
    float BirdRadius,
    float GateSpacing,
    float GateWidth,
    float GapSize,
    int AmmoCapacity,
    float DropCooldown,
    float BombGravity,
    float BombDrag,
    float TargetSpeedScale,
    float CrumbChance,
    float HawkChance,
    float HawkSpeed,
    float WindStrength,
    bool Darkness,
    float CourseLength,
    bool AimGuide)
{
    /// <summary>
    /// Standard rules: a flap lifts the bird about 74 units (470² / (2 · 1500)), a gate
    /// comes about every two seconds and the belly holds five bombs.
    /// </summary>
    public static FlightRules Default { get; } = new(
        ForwardSpeed: 260f,
        SpeedRamp: 0f,
        MaxForwardSpeed: 420f,
        Gravity: 1500f,
        FlapSpeed: 470f,
        MaxFallSpeed: 720f,
        BirdRadius: 17f,
        GateSpacing: 540f,
        GateWidth: 96f,
        GapSize: 210f,
        AmmoCapacity: 5,
        DropCooldown: 0.3f,
        BombGravity: 1500f,
        BombDrag: 1.2f,
        TargetSpeedScale: 1f,
        CrumbChance: 0.6f,
        HawkChance: 0f,
        HawkSpeed: 150f,
        WindStrength: 0f,
        Darkness: false,
        CourseLength: 0f,
        AimGuide: false);

    /// <summary>True when the flight ends at a finish line.</summary>
    public bool HasFinishLine => CourseLength > 0f;

    /// <summary>True when the belly never runs out.</summary>
    public bool UnlimitedAmmo => AmmoCapacity <= 0;

    /// <summary>
    /// Forward speed after flying for some time. The speed grows linearly with time
    /// (constant acceleration) until <see cref="MaxForwardSpeed"/>.
    /// </summary>
    /// <param name="seconds">Seconds since the flight started.</param>
    public float SpeedAtTime(float seconds) =>
        MathF.Min(MaxForwardSpeed, ForwardSpeed + SpeedRamp * MathF.Max(0f, seconds));

    /// <summary>
    /// Forward speed when the birds reach a given distance. With constant acceleration
    /// <c>a</c>, the speed after a distance <c>d</c> is <c>sqrt(v0² + 2·a·d)</c> (Torricelli's
    /// equation), so the course generator knows how fast the birds will arrive at each gate.
    /// </summary>
    /// <param name="distance">Distance from the start.</param>
    public float SpeedAtDistance(float distance) =>
        MathF.Min(MaxForwardSpeed, MathF.Sqrt(ForwardSpeed * ForwardSpeed + 2f * SpeedRamp * MathF.Max(0f, distance)));

    /// <summary>
    /// Seconds the birds need to fly a distance from the start. While accelerating,
    /// <c>d = v0·t + a·t²/2</c> is solved for <c>t</c>; after reaching the top speed, the
    /// rest of the distance is flown at constant speed.
    /// </summary>
    /// <param name="distance">Distance from the start.</param>
    public float TimeToReach(float distance)
    {
        distance = MathF.Max(0f, distance);
        if (SpeedRamp <= 0f || ForwardSpeed >= MaxForwardSpeed)
        {
            return distance / ForwardSpeed;
        }

        var accelerationTime = (MaxForwardSpeed - ForwardSpeed) / SpeedRamp;
        var accelerationDistance = ForwardSpeed * accelerationTime + SpeedRamp * accelerationTime * accelerationTime / 2f;
        if (distance <= accelerationDistance)
        {
            return (-ForwardSpeed + MathF.Sqrt(ForwardSpeed * ForwardSpeed + 2f * SpeedRamp * distance)) / SpeedRamp;
        }

        return accelerationTime + (distance - accelerationDistance) / MaxForwardSpeed;
    }

    /// <summary>
    /// How fast a bird can climb by flapping steadily (one flap every 0.2 s): it leaves each
    /// flap at <see cref="FlapSpeed"/> and gravity slows it down until the next one, so the
    /// average upward speed is the flap speed minus half of what gravity takes away. The
    /// course generator uses it to never place a gate out of reach.
    /// </summary>
    public float SustainedClimbSpeed => FlapSpeed - Gravity * 0.2f / 2f;
}
