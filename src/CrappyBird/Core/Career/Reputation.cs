using System;
using CrappyBird.Core.Events;

namespace CrappyBird.Core.Career;

/// <summary>Titles the player earns as their reputation grows; shown on the career screen.</summary>
public enum CareerRank
{
    /// <summary>Just left the nest.</summary>
    Fledgling,

    /// <summary>The park regulars know your name.</summary>
    ParkRegular,

    /// <summary>Feared on every rooftop downtown.</summary>
    RooftopRebel,

    /// <summary>A name along the whole coast.</summary>
    SkyAce,

    /// <summary>The best bomber of the city.</summary>
    MasterBomber,

    /// <summary>A legend (even beyond the sky).</summary>
    Legend,
}

/// <summary>Reputation earned by one duel, item by item, so the result screen can explain it.</summary>
/// <param name="Victory">For winning the duel (grows with the round).</param>
/// <param name="Sharpshooter">Bonus for an accurate flight (at least 3 hits and 75% of bombs on target).</param>
/// <param name="Title">Bonus for winning the stage.</param>
/// <param name="Effort">Small consolation for a lost duel: people saw you fly.</param>
public readonly record struct ReputationGain(int Victory, int Sharpshooter, int Title, int Effort)
{
    /// <summary>Sum of every item.</summary>
    public int Total => Victory + Sharpshooter + Title + Effort;
}

/// <summary>
/// The reputation system. Reputation only grows: wins, accurate flights and titles add to it,
/// and stages open when it is high enough, so a player stuck on a stage can still progress
/// by replaying earlier ones.
/// </summary>
public static class Reputation
{
    /// <summary>Hits needed for the sharpshooter bonus, so a single lucky bomb is not enough.</summary>
    public const int SharpshooterMinHits = 3;

    /// <summary>Accuracy needed for the sharpshooter bonus.</summary>
    public const float SharpshooterAccuracy = 0.75f;

    /// <summary>Lowest reputation of each rank, in rank order.</summary>
    private static readonly int[] RankThresholds = { 0, 50, 150, 350, 700, 1200 };

    /// <summary>How much a stage's results are worth: later stages make more headlines.</summary>
    /// <param name="stage">The stage.</param>
    public static int Multiplier(CareerStage stage) => stage switch
    {
        CareerStage.Park => 1,
        CareerStage.Downtown => 2,
        CareerStage.Beach => 3,
        CareerStage.StormyNight => 5,
        _ => 8,
    };

    /// <summary>Computes what a duel was worth.</summary>
    /// <param name="stage">Stage being played.</param>
    /// <param name="roundIndex">0 = quarterfinal, 1 = semifinal, 2 = final.</param>
    /// <param name="playerWon">Result of the duel.</param>
    /// <param name="player">The player's numbers.</param>
    /// <param name="wonTitle">True if the duel was the final and the player won it.</param>
    public static ReputationGain ForDuel(CareerStage stage, int roundIndex, bool playerWon, FlyerResult player, bool wonTitle)
    {
        var multiplier = Multiplier(stage);
        if (!playerWon)
        {
            return new ReputationGain(0, 0, 0, 2 * multiplier);
        }

        var sharpshooter = player.Hits >= SharpshooterMinHits && player.Accuracy >= SharpshooterAccuracy;
        return new ReputationGain(
            (10 + 5 * roundIndex) * multiplier,
            sharpshooter ? 5 * multiplier : 0,
            wonTitle ? 25 * multiplier : 0,
            0);
    }

    /// <summary>The rank that corresponds to a reputation.</summary>
    /// <param name="reputation">Reputation points.</param>
    public static CareerRank RankOf(int reputation)
    {
        var rank = CareerRank.Fledgling;
        for (var i = 0; i < RankThresholds.Length; i++)
        {
            if (reputation >= RankThresholds[i])
            {
                rank = (CareerRank)i;
            }
        }

        return rank;
    }

    /// <summary>Reputation needed for the next rank, or null at the top rank.</summary>
    /// <param name="reputation">Current reputation.</param>
    public static int? NextRankAt(int reputation)
    {
        var next = (int)RankOf(reputation) + 1;
        return next < RankThresholds.Length ? RankThresholds[next] : null;
    }

    /// <summary>Total number of ranks (used by tests to check every rank is translated).</summary>
    public static int RankCount => Math.Min(RankThresholds.Length, Enum.GetValues<CareerRank>().Length);
}
