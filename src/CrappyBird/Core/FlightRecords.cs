using System;
using System.Collections.Generic;
using System.Linq;

namespace CrappyBird.Core;

/// <summary>
/// The player's best free-flight score in each scenery: the concept's "beat your own high
/// score". Saved as JSON, so it uses a simple settable dictionary.
/// </summary>
public sealed class FlightRecords
{
    /// <summary>Best score by scenery; sceneries never flown are missing.</summary>
    public Dictionary<Scenery, int> BestScores { get; set; } = new();

    /// <summary>Best score of a scenery, or 0.</summary>
    /// <param name="scenery">The scenery.</param>
    public int BestOf(Scenery scenery) => BestScores.TryGetValue(scenery, out var best) ? best : 0;

    /// <summary>Records a score.</summary>
    /// <param name="scenery">Where it was made.</param>
    /// <param name="score">The score.</param>
    /// <returns>True if it is a new record (and positive).</returns>
    public bool Submit(Scenery scenery, int score)
    {
        if (score <= 0 || score <= BestOf(scenery))
        {
            return false;
        }

        BestScores[scenery] = score;
        return true;
    }

    /// <summary>Drops unknown sceneries and negative scores.</summary>
    public void Sanitize()
    {
        BestScores = (BestScores ?? new Dictionary<Scenery, int>())
            .Where(pair => Enum.IsDefined(pair.Key) && pair.Value > 0)
            .ToDictionary(pair => pair.Key, pair => pair.Value);
    }
}
