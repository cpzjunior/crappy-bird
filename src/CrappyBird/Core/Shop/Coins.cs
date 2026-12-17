using CrappyBird.Core.Events;

namespace CrappyBird.Core.Shop;

/// <summary>
/// How points become coins. One rule for every mode keeps the economy easy to reason about:
/// a typical flight of about a minute pays 60 to 120 coins.
/// </summary>
public static class Coins
{
    /// <summary>Points needed for one coin.</summary>
    public const int PointsPerCoin = 10;

    /// <summary>Extra coins for winning a career duel.</summary>
    public const int DuelVictoryBonus = 20;

    /// <summary>Coins earned by a flight.</summary>
    /// <param name="result">The player's numbers.</param>
    /// <param name="wonDuel">True if it was a career duel and the player won it.</param>
    public static int ForFlight(FlyerResult result, bool wonDuel) =>
        result.Score / PointsPerCoin + (wonDuel ? DuelVictoryBonus : 0);
}
