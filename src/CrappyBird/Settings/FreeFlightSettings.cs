using System;
using CrappyBird.Core;

namespace CrappyBird.Settings;

/// <summary>Size options for the openings of the gates.</summary>
public enum SizeOption
{
    /// <summary>Smaller than standard.</summary>
    Small,

    /// <summary>Standard size.</summary>
    Medium,

    /// <summary>Bigger than standard.</summary>
    Large,
}

/// <summary>Forward speed at the start of a free flight.</summary>
public enum FlightSpeed
{
    /// <summary>Slower: more time between gates.</summary>
    Slow,

    /// <summary>Standard speed.</summary>
    Normal,

    /// <summary>Faster: pure reflexes.</summary>
    Fast,
}

/// <summary>
/// Choices of the free flight screen. They only affect free flights: career stages have fixed
/// rules, otherwise the career could be trivialized.
/// </summary>
public sealed class FreeFlightSettings
{
    /// <summary>Where to fly.</summary>
    public Scenery Scenery { get; set; } = Scenery.Park;

    /// <summary>Forward speed at the start.</summary>
    public FlightSpeed Speed { get; set; } = FlightSpeed.Normal;

    /// <summary>If true, the flight gets faster the longer it lasts.</summary>
    public bool SpeedUp { get; set; } = true;

    /// <summary>Height of the openings.</summary>
    public SizeOption GapSize { get; set; } = SizeOption.Medium;

    /// <summary>If true, the belly never runs out; otherwise it holds five bombs and crumbs refill it.</summary>
    public bool UnlimitedBombs { get; set; }

    /// <summary>Shows where a bomb would land.</summary>
    public bool AimGuide { get; set; } = true;

    /// <summary>Special rule (wind, hawks, night...).</summary>
    public FlightModifier Modifier { get; set; } = FlightModifier.None;

    /// <summary>Turns the menu choices into the numbers the flight understands.</summary>
    public FlightRules ToRules()
    {
        var defaults = FlightRules.Default;
        var rules = defaults with
        {
            ForwardSpeed = Speed switch
            {
                FlightSpeed.Slow => 220f,
                FlightSpeed.Fast => 310f,
                _ => defaults.ForwardSpeed,
            },

            // +3 units/s every second: after a minute the birds fly 180 units/s faster.
            SpeedRamp = SpeedUp ? 3f : 0f,
            GapSize = GapSize switch
            {
                SizeOption.Small => 180f,
                SizeOption.Large => 250f,
                _ => defaults.GapSize,
            },
            AmmoCapacity = UnlimitedBombs ? 0 : defaults.AmmoCapacity,
            AimGuide = AimGuide,
            CourseLength = 0f,
        };

        return FlightModifiers.Apply(rules, Modifier);
    }

    /// <summary>Brings every value back into its valid range.</summary>
    public void Sanitize()
    {
        Scenery = Enum.IsDefined(Scenery) ? Scenery : Scenery.Park;
        Speed = Enum.IsDefined(Speed) ? Speed : FlightSpeed.Normal;
        GapSize = Enum.IsDefined(GapSize) ? GapSize : SizeOption.Medium;
        Modifier = Enum.IsDefined(Modifier) ? Modifier : FlightModifier.None;
    }
}
