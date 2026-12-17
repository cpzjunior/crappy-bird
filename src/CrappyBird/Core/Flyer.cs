using System;
using CrappyBird.Core.Events;

namespace CrappyBird.Core;

/// <summary>Whether a bird is still in the flight.</summary>
public enum FlyerStatus
{
    /// <summary>Still flying and scoring.</summary>
    Flying,

    /// <summary>Hit something; its score is final.</summary>
    Crashed,

    /// <summary>Crossed the finish line; its score is final.</summary>
    Finished,
}

/// <summary>
/// One competitor of a flight: its bird, its belly and its score sheet. The player is always
/// flyer 0; in a duel the rival is flyer 1.
/// </summary>
public sealed class Flyer
{
    /// <summary>Creates a flyer with a full belly.</summary>
    /// <param name="index">Position in the flight's list.</param>
    /// <param name="rules">Flight rules (bird size, belly capacity).</param>
    public Flyer(int index, FlightRules rules)
    {
        Index = index;
        // The rival starts a little higher so the two birds never overlap on screen.
        var startY = index == 0 ? FlightWorld.StartY : FlightWorld.StartY + FlightWorld.RivalStartOffsetY;
        Bird = new Bird(rules.BirdRadius, startY);
        Ammo = rules.AmmoCapacity;
    }

    /// <summary>Position in the flight's list (0 = player).</summary>
    public int Index { get; }

    /// <summary>The bird.</summary>
    public Bird Bird { get; }

    /// <summary>Flying, crashed or finished.</summary>
    public FlyerStatus Status { get; internal set; }

    /// <summary>True while the bird still flies and scores.</summary>
    public bool IsFlying => Status == FlyerStatus.Flying;

    /// <summary>What it crashed into, if it crashed.</summary>
    public CrashCause? Crash { get; internal set; }

    /// <summary>Bombs in the belly (ignored when ammo is unlimited).</summary>
    public int Ammo { get; internal set; }

    /// <summary>Seconds until the next bomb may drop.</summary>
    public float DropCooldown { get; internal set; }

    /// <summary>Hits in a row since the last miss.</summary>
    public int Combo { get; internal set; }

    /// <summary>Most hits in a row in this flight.</summary>
    public int BestCombo { get; internal set; }

    /// <summary>Distance flown from the start.</summary>
    public float Distance => MathF.Max(0f, Bird.Position.X - FlightWorld.StartX);

    /// <summary>Points from bombs.</summary>
    public int BombPoints { get; internal set; }

    /// <summary>Points from crumbs.</summary>
    public int CrumbPoints { get; internal set; }

    /// <summary>Bombs dropped.</summary>
    public int BombsDropped { get; internal set; }

    /// <summary>Bombs that hit a target.</summary>
    public int Hits { get; internal set; }

    /// <summary>Hits graded Perfect.</summary>
    public int Perfects { get; internal set; }

    /// <summary>Crumbs eaten.</summary>
    public int CrumbsEaten { get; internal set; }

    /// <summary>Total score: distance + bombs + crumbs.</summary>
    public int Score => Scoring.DistancePoints(Distance) + BombPoints + CrumbPoints;

    /// <summary>Freezes the numbers into a result.</summary>
    public FlyerResult ToResult() => new(
        Score,
        (int)(Distance / FlightWorld.UnitsPerMeter),
        BombsDropped,
        Hits,
        Perfects,
        BestCombo,
        CrumbsEaten,
        Status == FlyerStatus.Finished,
        Crash);
}
