using System;
using System.Collections.Generic;
using System.Linq;

namespace CrappyBird.Core.Career;

/// <summary>
/// Names of the rival pigeons. Names are never translated (they are names), and only use
/// characters the game fonts can draw (Latin-1).
/// </summary>
public static class NamePools
{
    /// <summary>Pigeons of the city: park, downtown, beach and storm stages.</summary>
    public static IReadOnlyList<string> CityPigeons { get; } = new[]
    {
        "Rocky Pidge", "Dusty Wings", "Nugget", "Lady Plume", "Big Tony", "Squab Junior",
        "Bomber Bob", "Pecky", "Crumb Queen", "Turbo", "Coco Feather", "Rooftop Rita",
        "Sir Flapsalot", "Gravel", "Pip", "Mister Beak", "Sunny Wing", "Breadbeard",
        "Lulu Coo", "Statue Steve", "Hot Dog Hal", "Mona Wing", "Bruno Bread", "Gigi Gutter",
        "Captain Crust", "Doodle", "Zippy", "Old Ned", "Fluffy McFly", "Rita Rooftop",
    };

    /// <summary>Pigeons of the moon base, descendants of the first pigeons in space.</summary>
    public static IReadOnlyList<string> MoonPigeons { get; } = new[]
    {
        "Luna Coo", "Apollo", "Crater Kid", "Orbit", "Zero-G Gary", "Nova Beak",
        "Cosmo Crumb", "Major Feathers", "Stardust", "Comet Coo", "Rocket Rosa", "Eclipse",
    };

    /// <summary>Every name used by rivals (the tests check that the fonts can draw them).</summary>
    public static IEnumerable<string> All => CityPigeons.Concat(MoonPigeons);

    /// <summary>Draws distinct names from a pool.</summary>
    /// <param name="pool">Names to choose from.</param>
    /// <param name="count">How many.</param>
    /// <param name="random">Source of randomness.</param>
    public static IReadOnlyList<string> Pick(IReadOnlyList<string> pool, int count, Random random) =>
        pool.OrderBy(_ => random.Next()).Take(count).ToArray();
}
