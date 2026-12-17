using System;
using System.Collections.Generic;
using CrappyBird.Core.Controllers;
using CrappyBird.Core.Shop;

namespace CrappyBird.Core.Career;

/// <summary>The five chapters of the career, in unlock order.</summary>
public enum CareerStage
{
    /// <summary>The city park: slow, wide openings, endless bombs and an aim guide.</summary>
    Park,

    /// <summary>Downtown: faster, a belly of five bombs and rush-hour traffic.</summary>
    Downtown,

    /// <summary>The beach: sea wind and seagulls.</summary>
    Beach,

    /// <summary>A stormy night: darkness, strong wind and hawks.</summary>
    StormyNight,

    /// <summary>The secret moon base: low gravity and meteors. Invitation only.</summary>
    Moon,
}

/// <summary>Flying style of a rival. It changes how the CPU flies and what the rival says.</summary>
public enum RivalPersona
{
    /// <summary>Flies in the middle of every opening and only bombs when it is safe.</summary>
    Cautious,

    /// <summary>Skims low over the ground to bomb sooner.</summary>
    Daredevil,

    /// <summary>Drops few bombs, almost all of them perfect.</summary>
    Sniper,

    /// <summary>Goes out of its way for every crumb.</summary>
    Glutton,
}

/// <summary>A CPU pigeon of a stage.</summary>
/// <param name="Name">Display name (never translated).</param>
/// <param name="Style">How it flies and aims.</param>
/// <param name="Persona">Its personality (style adjustments and dialogue lines).</param>
/// <param name="Look">What it wears.</param>
/// <param name="Modifier">Special rule of the duel against it.</param>
/// <param name="BossId">Identifier of a named champion with their own lines, or null for ordinary rivals.</param>
public sealed record Rival(
    string Name,
    CpuProfile Style,
    RivalPersona Persona,
    BirdLook Look,
    FlightModifier Modifier = FlightModifier.None,
    string? BossId = null)
{
    /// <summary>True for the named champion of a stage.</summary>
    public bool IsBoss => BossId is not null;
}

/// <summary>Rules and reputation values of one stage.</summary>
/// <param name="Stage">Which stage.</param>
/// <param name="Scenery">Where its duels take place.</param>
/// <param name="Rules">Base rules of every duel in the stage.</param>
/// <param name="RequiredReputation">Reputation needed to enter.</param>
public sealed record StageDefinition(CareerStage Stage, Scenery Scenery, FlightRules Rules, int RequiredReputation)
{
    /// <summary>Number of competitors in the bracket, player included.</summary>
    public const int BracketSize = 8;

    /// <summary>Rules of a duel against a specific rival (adds the rival's special rule).</summary>
    /// <param name="rival">The opponent.</param>
    public FlightRules RulesAgainst(Rival rival) => FlightModifiers.Apply(Rules, rival.Modifier);
}

/// <summary>Design data of every stage: rules, difficulty bands, champions and rival generation.</summary>
public static class StageCatalog
{
    /// <summary>Ranges a stage's rival profiles are drawn from: weakest values first, strongest second.</summary>
    private sealed record SkillBand(
        (float Weak, float Strong) ReactionTime,
        (float Weak, float Strong) FlightNoise,
        (float Weak, float Strong) SafetyMargin,
        (float Weak, float Strong) AimError,
        (float Weak, float Strong) BombEagerness);

    /// <summary>A named champion: fixed name, personality and look.</summary>
    private sealed record Champion(string Id, string Name, RivalPersona Persona, BirdLook Look);

    private static readonly Dictionary<CareerStage, SkillBand> Bands = new()
    {
        [CareerStage.Park] = new((0.40f, 0.30f), (42f, 30f), (0.08f, 0.12f), (56f, 38f), (0.25f, 0.50f)),
        [CareerStage.Downtown] = new((0.27f, 0.19f), (27f, 18f), (0.14f, 0.18f), (30f, 20f), (0.55f, 0.75f)),
        [CareerStage.Beach] = new((0.21f, 0.14f), (20f, 13f), (0.16f, 0.20f), (22f, 14f), (0.65f, 0.85f)),
        [CareerStage.StormyNight] = new((0.16f, 0.11f), (15f, 10f), (0.18f, 0.22f), (16f, 10f), (0.75f, 0.92f)),
        [CareerStage.Moon] = new((0.13f, 0.08f), (12f, 7f), (0.20f, 0.24f), (12f, 6f), (0.85f, 1.00f)),
    };

    private static readonly Dictionary<CareerStage, Champion> Champions = new()
    {
        [CareerStage.Park] = new("oldGus", "Old Gus", RivalPersona.Glutton,
            new BirdLook(Plumage.Gray, Hat.Beanie, Eyewear.RoundGlasses, BombStyle.Classic, Trail.Feathers)),
        [CareerStage.Downtown] = new("donPidgeone", "Don Pidgeone", RivalPersona.Sniper,
            new BirdLook(Plumage.Midnight, Hat.TopHat, Eyewear.Monocle, BombStyle.Classic, Trail.None)),
        [CareerStage.Beach] = new("sandyShades", "Sandy Shades", RivalPersona.Daredevil,
            new BirdLook(Plumage.Sand, Hat.Cap, Eyewear.Sunglasses, BombStyle.Toxic, Trail.Sparkles)),
        [CareerStage.StormyNight] = new("nightwing", "Nightwing", RivalPersona.Cautious,
            new BirdLook(Plumage.Midnight, Hat.Pirate, Eyewear.Goggles, BombStyle.Toxic, Trail.Feathers)),
        [CareerStage.Moon] = new("commanderCoo", "Commander Coo", RivalPersona.Sniper,
            new BirdLook(Plumage.Snow, Hat.Crown, Eyewear.StarGlasses, BombStyle.Golden, Trail.Notes)),
    };

    /// <summary>
    /// Rush hour downtown: some duels have traffic and pedestrians moving twice as fast. The
    /// champion's duel always has it.
    /// </summary>
    private static readonly FlightModifier[] DowntownTraffic =
    {
        FlightModifier.None, FlightModifier.FastTargets, FlightModifier.None,
        FlightModifier.FastTargets, FlightModifier.None, FlightModifier.FastTargets,
        FlightModifier.FastTargets,
    };

    /// <summary>
    /// The moon base, weakest rival first: a quiet orbit, meteor showers, and the dark side of
    /// the moon for the strongest. The player meets one of each on the way to the final.
    /// </summary>
    private static readonly FlightModifier[] MoonOrbits =
    {
        FlightModifier.None, FlightModifier.None,
        FlightModifier.Hawks, FlightModifier.Hawks,
        FlightModifier.Night, FlightModifier.Night,
        FlightModifier.Night,
    };

    /// <summary>Returns the definition of a stage.</summary>
    /// <param name="stage">Which stage.</param>
    /// <remarks>
    /// Each stage changes more than the rivals, so it feels like a new level:
    /// <list type="table">
    /// <item><term>Park</term><description>slow, wide openings, unlimited bombs, aim guide, short course.</description></item>
    /// <item><term>Downtown</term><description>a belly of five bombs; rush hour on some duels.</description></item>
    /// <item><term>Beach</term><description>sea wind and seagulls (hawks).</description></item>
    /// <item><term>Stormy night</term><description>darkness, strong wind, hawks, a belly of four.</description></item>
    /// <item><term>Moon</term><description>low gravity, meteors (hawks) or the dark side.</description></item>
    /// </list>
    /// </remarks>
    public static StageDefinition Get(CareerStage stage) => stage switch
    {
        CareerStage.Park => new(stage, Scenery.Park, FlightRules.Default with
        {
            ForwardSpeed = 230f,
            GapSize = 240f,
            GateSpacing = 580f,
            AmmoCapacity = 0,
            AimGuide = true,
            CourseLength = 6000f,
        }, 0),
        CareerStage.Downtown => new(stage, Scenery.Downtown, FlightRules.Default with
        {
            ForwardSpeed = 250f,
            GapSize = 225f,
            GateSpacing = 560f,
            CourseLength = 7000f,
        }, 60),
        CareerStage.Beach => new(stage, Scenery.Beach, FlightRules.Default with
        {
            ForwardSpeed = 265f,
            GapSize = 215f,
            WindStrength = 80f,
            HawkChance = 0.25f,
            CourseLength = 8000f,
        }, 180),
        CareerStage.StormyNight => new(stage, Scenery.StormyNight, FlightRules.Default with
        {
            ForwardSpeed = 280f,
            GapSize = 210f,
            AmmoCapacity = 4,
            WindStrength = FlightModifiers.WindSpeed,
            HawkChance = 0.3f,
            Darkness = true,
            CourseLength = 8500f,
        }, 400),
        CareerStage.Moon => new(stage, Scenery.Moon, FlightModifiers.Apply(FlightRules.Default, FlightModifier.LowGravity) with
        {
            ForwardSpeed = 275f,
            GapSize = 205f,
            AmmoCapacity = 4,
            TargetSpeedScale = 1.2f,
            CourseLength = 9000f,
        }, 700),
        _ => throw new ArgumentOutOfRangeException(nameof(stage), stage, "Unknown stage."),
    };

    /// <summary>Creates the 7 rivals of a stage, weakest first; the last is the stage's champion.</summary>
    /// <param name="stage">Which stage.</param>
    /// <param name="random">Source of randomness (seeded, so a bracket can be rebuilt from its seed).</param>
    public static IReadOnlyList<Rival> CreateRivals(CareerStage stage, Random random)
    {
        const int count = StageDefinition.BracketSize - 1;
        var band = Bands[stage];
        var pool = stage == CareerStage.Moon ? NamePools.MoonPigeons : NamePools.CityPigeons;
        var names = NamePools.Pick(pool, count - 1, random);
        var personas = Enum.GetValues<RivalPersona>();
        var rivals = new List<Rival>(count);

        for (var i = 0; i < count - 1; i++)
        {
            // Skill grows with the index, with some randomness inside each slot.
            var skill = (i + (float)random.NextDouble()) / count;
            var persona = personas[random.Next(personas.Length)];
            var style = CreateStyle($"{stage}-{i}", band, skill, persona);
            rivals.Add(new Rival(names[i], style, persona, RandomLook(random), ModifierFor(stage, i)));
        }

        var champion = Champions[stage];
        rivals.Add(new Rival(
            champion.Name,
            CreateStyle($"{stage}-champion", band, 1f, champion.Persona),
            champion.Persona,
            champion.Look,
            ModifierFor(stage, count - 1),
            champion.Id));
        return rivals;
    }

    /// <summary>Special rule of the duel against the rival in a slot (weakest = 0, champion = 6).</summary>
    private static FlightModifier ModifierFor(CareerStage stage, int index) => stage switch
    {
        CareerStage.Downtown => DowntownTraffic[index],
        CareerStage.Moon => MoonOrbits[index],
        _ => FlightModifier.None,
    };

    /// <summary>
    /// A random outfit for an ordinary rival: mostly plain city pigeons, some with a hat or
    /// glasses. Rivals never wear the most expensive items, so those stay special.
    /// </summary>
    private static BirdLook RandomLook(Random random)
    {
        var plumages = new[] { Plumage.Gray, Plumage.Gray, Plumage.Gray, Plumage.Snow, Plumage.Sand, Plumage.Sky, Plumage.Rose, Plumage.Mint };
        var hats = new[] { Hat.None, Hat.None, Hat.None, Hat.Cap, Hat.Beanie, Hat.PartyHat, Hat.Pirate };
        var eyewear = new[] { Eyewear.None, Eyewear.None, Eyewear.None, Eyewear.Sunglasses, Eyewear.RoundGlasses };
        return new BirdLook(
            plumages[random.Next(plumages.Length)],
            hats[random.Next(hats.Length)],
            eyewear[random.Next(eyewear.Length)],
            BombStyle.Classic,
            Trail.None);
    }

    /// <summary>
    /// Interpolates every trait of the band according to the skill (0 = weakest, 1 = strongest),
    /// then bends it toward the persona.
    /// </summary>
    private static CpuProfile CreateStyle(string id, SkillBand band, float skill, RivalPersona persona)
    {
        var style = new CpuProfile(
            id,
            Lerp(band.ReactionTime, skill),
            Lerp(band.FlightNoise, skill),
            Lerp(band.SafetyMargin, skill),
            Lerp(band.AimError, skill),
            Lerp(band.BombEagerness, skill));

        return persona switch
        {
            RivalPersona.Cautious => style with
            {
                SafetyMargin = MathF.Min(0.5f, style.SafetyMargin + 0.12f),
                BombEagerness = MathF.Max(0.1f, style.BombEagerness - 0.15f),
            },
            RivalPersona.Daredevil => style with
            {
                LowFlying = 0.45f,
                SafetyMargin = MathF.Max(0f, style.SafetyMargin - 0.06f),
                BombEagerness = MathF.Min(1f, style.BombEagerness + 0.15f),
            },
            RivalPersona.Sniper => style with
            {
                AimWindow = 0.35f,
                AimError = style.AimError * 0.7f,
                BombEagerness = MathF.Max(0.1f, style.BombEagerness - 0.1f),
            },
            RivalPersona.Glutton => style with
            {
                CrumbHunger = 0.9f,
                BombEagerness = MathF.Min(1f, style.BombEagerness + 0.05f),
            },
            _ => style,
        };
    }

    /// <summary>Linear interpolation between the weak and strong ends of a range.</summary>
    private static float Lerp((float Weak, float Strong) range, float t) =>
        range.Weak + (range.Strong - range.Weak) * Math.Clamp(t, 0f, 1f);
}
