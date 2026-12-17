namespace CrappyBird.Core;

/// <summary>A special rule that changes the flight (free flight option and career stages).</summary>
public enum FlightModifier
{
    /// <summary>No special rule.</summary>
    None,

    /// <summary>Gusts push the birds up and down and carry the bombs sideways.</summary>
    Wind,

    /// <summary>Gates with a smaller opening.</summary>
    NarrowGaps,

    /// <summary>Hawks fly against the birds between the gates.</summary>
    Hawks,

    /// <summary>Night: only the area around the player's bird is visible.</summary>
    Night,

    /// <summary>Weak gravity: slow, floaty flaps and slow-falling bombs.</summary>
    LowGravity,

    /// <summary>People walk and cars drive twice as fast.</summary>
    FastTargets,

    /// <summary>Wind, hawks, night and fast targets, all at once.</summary>
    Chaos,
}

/// <summary>Turns a <see cref="FlightModifier"/> into rule changes. Data, not special code in the flight.</summary>
public static class FlightModifiers
{
    /// <summary>Peak wind speed of the wind modifier.</summary>
    public const float WindSpeed = 110f;

    /// <summary>Returns the rules with the modifier applied.</summary>
    /// <param name="rules">Base rules.</param>
    /// <param name="modifier">Special rule.</param>
    public static FlightRules Apply(FlightRules rules, FlightModifier modifier) => modifier switch
    {
        FlightModifier.Wind => rules with { WindStrength = WindSpeed },
        FlightModifier.NarrowGaps => rules with { GapSize = rules.GapSize * 0.82f },
        FlightModifier.Hawks => rules with { HawkChance = 0.4f },
        FlightModifier.Night => rules with { Darkness = true },

        // Everything that falls is lighter, so the flap is weaker too: otherwise one flap
        // would launch the bird to the ceiling.
        FlightModifier.LowGravity => rules with
        {
            Gravity = rules.Gravity * 0.55f,
            FlapSpeed = rules.FlapSpeed * 0.74f,
            MaxFallSpeed = rules.MaxFallSpeed * 0.65f,
            BombGravity = rules.BombGravity * 0.55f,
        },
        FlightModifier.FastTargets => rules with { TargetSpeedScale = rules.TargetSpeedScale * 2f },
        FlightModifier.Chaos => rules with
        {
            WindStrength = WindSpeed,
            HawkChance = 0.3f,
            Darkness = true,
            TargetSpeedScale = rules.TargetSpeedScale * 2f,
        },
        _ => rules,
    };
}
