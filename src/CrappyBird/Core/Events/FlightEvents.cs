using System.Collections.Generic;
using System.Numerics;

namespace CrappyBird.Core.Events;

/// <summary>Why a bird stopped flying.</summary>
public enum CrashCause
{
    /// <summary>It flew into a pillar of a gate.</summary>
    Gate,

    /// <summary>It touched the ground.</summary>
    Ground,

    /// <summary>A hawk caught it.</summary>
    Hawk,
}

/// <summary>The countdown ended: the birds fly.</summary>
public sealed record FlightStarted;

/// <summary>A bird flapped its wings.</summary>
/// <param name="FlyerIndex">Which bird.</param>
public sealed record BirdFlapped(int FlyerIndex);

/// <summary>A bird dropped a bomb.</summary>
/// <param name="FlyerIndex">Which bird.</param>
/// <param name="AmmoLeft">Bombs left in the belly (-1 when unlimited).</param>
public sealed record BombDropped(int FlyerIndex, int AmmoLeft);

/// <summary>A bird tried to drop a bomb with an empty belly.</summary>
/// <param name="FlyerIndex">Which bird.</param>
public sealed record BellyEmpty(int FlyerIndex);

/// <summary>A bomb hit a target.</summary>
/// <param name="FlyerIndex">Bird that dropped the bomb.</param>
/// <param name="Kind">What was hit.</param>
/// <param name="Grade">How close to the middle.</param>
/// <param name="Points">Points earned (accuracy and combo included).</param>
/// <param name="ComboMultiplier">Multiplier applied to this hit.</param>
/// <param name="Position">Where it landed.</param>
public sealed record TargetHit(int FlyerIndex, TargetKind Kind, BombGrade Grade, int Points, int ComboMultiplier, Vector2 Position);

/// <summary>A bomb landed on the ground or on a gate without hitting a target: the combo is lost.</summary>
/// <param name="FlyerIndex">Bird that dropped the bomb.</param>
/// <param name="Position">Where it landed.</param>
/// <param name="OnGate">True if it splashed on a gate instead of the ground.</param>
/// <param name="LostCombo">Hits in a row that were lost (0 if there was no combo).</param>
public sealed record BombMissed(int FlyerIndex, Vector2 Position, bool OnGate, int LostCombo);

/// <summary>A bird ate a crumb.</summary>
/// <param name="FlyerIndex">Which bird.</param>
/// <param name="Position">Where the crumb was.</param>
public sealed record CrumbEaten(int FlyerIndex, Vector2 Position);

/// <summary>A bird crashed and is out of the flight.</summary>
/// <param name="FlyerIndex">Which bird.</param>
/// <param name="Cause">What it hit.</param>
/// <param name="Position">Where it happened.</param>
public sealed record BirdCrashed(int FlyerIndex, CrashCause Cause, Vector2 Position);

/// <summary>A bird crossed the finish line.</summary>
/// <param name="FlyerIndex">Which bird.</param>
public sealed record BirdFinished(int FlyerIndex);

/// <summary>Final numbers of one bird.</summary>
/// <param name="Score">Total points.</param>
/// <param name="Meters">Distance flown, in meters.</param>
/// <param name="BombsDropped">Bombs dropped.</param>
/// <param name="Hits">Bombs that hit a target.</param>
/// <param name="Perfects">Hits graded Perfect.</param>
/// <param name="BestCombo">Most hits in a row.</param>
/// <param name="Crumbs">Crumbs eaten.</param>
/// <param name="Finished">True if it crossed the finish line.</param>
/// <param name="Crash">What stopped it, or null if it did not crash.</param>
public sealed record FlyerResult(int Score, int Meters, int BombsDropped, int Hits, int Perfects, int BestCombo, int Crumbs, bool Finished, CrashCause? Crash)
{
    /// <summary>Hits per bomb, from 0 to 1 (0 when no bomb was dropped).</summary>
    public float Accuracy => BombsDropped == 0 ? 0f : Hits / (float)BombsDropped;
}

/// <summary>The flight is over: every bird crashed or finished.</summary>
/// <param name="Flyers">Results by flyer index (0 is always the player).</param>
/// <param name="WinnerIndex">In a duel, the index of the winner; null in a solo flight.</param>
public sealed record FlightOver(IReadOnlyList<FlyerResult> Flyers, int? WinnerIndex)
{
    /// <summary>The player's numbers.</summary>
    public FlyerResult Player => Flyers[0];

    /// <summary>True if the player won the duel (always false in a solo flight).</summary>
    public bool PlayerWon => WinnerIndex == 0;
}
