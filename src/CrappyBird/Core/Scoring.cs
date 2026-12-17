using System;

namespace CrappyBird.Core;

/// <summary>How close to the middle of a target a bomb landed.</summary>
public enum BombGrade
{
    /// <summary>On the target, but near its edge.</summary>
    Hit,

    /// <summary>Close to the middle.</summary>
    Good,

    /// <summary>Right in the middle.</summary>
    Perfect,
}

/// <summary>
/// The scoring rules in one place: distance, accuracy and combos. Kept apart from the
/// simulation so they can be read, tested and tuned on their own.
/// </summary>
public static class Scoring
{
    /// <summary>Highest combo multiplier.</summary>
    public const int MaxComboMultiplier = 5;

    /// <summary>Points of an eaten crumb.</summary>
    public const int CrumbPoints = 5;

    /// <summary>Largest distance from the middle, as a fraction of half the target width, that is still Perfect.</summary>
    public const float PerfectZone = 0.3f;

    /// <summary>Largest distance from the middle, as a fraction of half the target width, that is still Good.</summary>
    public const float GoodZone = 0.65f;

    /// <summary>
    /// Grades a hit by its distance to the middle of the target: 0 is the exact middle, 1 is
    /// the edge. Measuring in fractions of the width makes every target equally fair.
    /// </summary>
    /// <param name="bombX">X where the bomb landed.</param>
    /// <param name="targetX">X of the middle of the target.</param>
    /// <param name="targetWidth">Width of the target.</param>
    public static BombGrade Grade(float bombX, float targetX, float targetWidth)
    {
        var offset = MathF.Abs(bombX - targetX) / (targetWidth / 2f);
        return offset <= PerfectZone ? BombGrade.Perfect
            : offset <= GoodZone ? BombGrade.Good
            : BombGrade.Hit;
    }

    /// <summary>Combo multiplier for a hit: 1 for the first hit in a row, then 2, 3... up to the maximum.</summary>
    /// <param name="hitsInARow">Hits in a row before this one.</param>
    public static int ComboMultiplier(int hitsInARow) => Math.Clamp(hitsInARow + 1, 1, MaxComboMultiplier);

    /// <summary>
    /// Points of a hit: base points of the target, doubled for Perfect and +50% for Good, times
    /// the combo multiplier.
    /// </summary>
    /// <param name="kind">What was hit.</param>
    /// <param name="grade">Accuracy of the hit.</param>
    /// <param name="hitsInARow">Hits in a row before this one.</param>
    public static int HitPoints(TargetKind kind, BombGrade grade, int hitsInARow)
    {
        var basePoints = TargetSpec.Of(kind).Points;
        var accuracy = grade switch
        {
            BombGrade.Perfect => 2f,
            BombGrade.Good => 1.5f,
            _ => 1f,
        };

        return (int)MathF.Round(basePoints * accuracy) * ComboMultiplier(hitsInARow);
    }

    /// <summary>Points for the distance flown: one per meter.</summary>
    /// <param name="distance">Distance in world units.</param>
    public static int DistancePoints(float distance) => (int)(MathF.Max(0f, distance) / FlightWorld.UnitsPerMeter);
}
