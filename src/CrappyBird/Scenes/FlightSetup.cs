using System;
using CrappyBird.Core;
using CrappyBird.Core.Controllers;
using CrappyBird.Core.Events;
using CrappyBird.Core.Shop;

namespace CrappyBird.Scenes;

/// <summary>The CPU pigeon of a duel.</summary>
/// <param name="Name">Name shown on the HUD.</param>
/// <param name="Style">How it flies and aims.</param>
/// <param name="Look">What it wears.</param>
public sealed record RivalSetup(string Name, CpuProfile Style, BirdLook Look);

/// <summary>What the player took home from a flight.</summary>
/// <param name="Coins">Coins earned.</param>
/// <param name="NewRecord">True if a free flight beat the personal best of its scenery.</param>
/// <param name="PreviousBest">Personal best before this flight (free flight only).</param>
public sealed record FlightReward(int Coins, bool NewRecord, int PreviousBest);

/// <summary>
/// Everything a <see cref="FlightScene"/> needs to know: rules, where, against whom and what
/// happens afterwards. Free flights and career duels differ only in this object.
/// </summary>
/// <param name="Rules">Rules of the flight.</param>
/// <param name="Scenery">Where it happens.</param>
/// <param name="Seed">Seed of the course.</param>
/// <param name="Rival">The CPU pigeon of a duel, or null for a solo free flight.</param>
/// <param name="Caption">Optional line on the HUD (e.g. "Semifinal · Rush hour").</param>
/// <param name="IsFreeFlight">True to submit the score as a free flight record.</param>
/// <param name="OnFinished">Builds the scene to show when the flight ends.</param>
public sealed record FlightSetup(
    FlightRules Rules,
    Scenery Scenery,
    int Seed,
    RivalSetup? Rival,
    string? Caption,
    bool IsFreeFlight,
    Func<FlightOver, FlightReward, IScene> OnFinished);
