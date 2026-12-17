using System;
using System.Linq;
using CrappyBird.Core;
using CrappyBird.Core.Career;
using CrappyBird.Core.Events;
using Xunit;

namespace CrappyBird.Tests;

public class BracketTests
{
    private static readonly PlayerProfile Player = new("Pidge");

    private static Bracket NewBracket(CareerStage stage = CareerStage.Park, int seed = 123) =>
        new(StageCatalog.Get(stage), Player, seed);

    [Fact]
    public void First_round_has_four_duels_and_the_player_faces_the_weakest_rival()
    {
        var bracket = NewBracket();

        Assert.Equal(4, bracket.Rounds[0].Count);
        var playerMatch = bracket.PlayerMatch!;
        Assert.Same(bracket.Rounds[0][0], playerMatch);

        var weakest = bracket.Rounds[0].SelectMany(m => new[] { m.First, m.Second })
            .Where(e => !e.IsPlayer)
            .Min(e => e.Rating);
        Assert.Equal(weakest, playerMatch.Opponent.Rating);
    }

    [Fact]
    public void Winning_three_duels_makes_the_player_champion()
    {
        var bracket = NewBracket();

        bracket.RecordPlayerResult(true);
        Assert.Equal(RoundKind.Semifinal, bracket.KindOf(bracket.CurrentRound));
        bracket.RecordPlayerResult(true);
        Assert.Equal(RoundKind.Final, bracket.KindOf(bracket.CurrentRound));
        bracket.RecordPlayerResult(true);

        Assert.Equal(BracketStatus.Champion, bracket.Status);
        Assert.Null(bracket.PlayerMatch);
        Assert.All(bracket.Rounds.SelectMany(r => r), match => Assert.NotNull(match.Winner));
    }

    [Fact]
    public void Losing_eliminates_the_player()
    {
        var bracket = NewBracket();

        bracket.RecordPlayerResult(false);

        Assert.Equal(BracketStatus.Eliminated, bracket.Status);
        Assert.Throws<InvalidOperationException>(() => bracket.RecordPlayerResult(true));
    }

    [Fact]
    public void Restoring_from_seed_rebuilds_the_same_bracket()
    {
        var original = NewBracket(seed: 77);
        original.RecordPlayerResult(true);

        var restored = Bracket.Restore(StageCatalog.Get(CareerStage.Park), Player, 77, roundsWon: 1);

        Assert.Equal(original.PlayerMatch!.Opponent, restored.PlayerMatch!.Opponent);
        Assert.Equal(
            original.Rounds[1].Select(m => m.First.Name + m.Second.Name),
            restored.Rounds[1].Select(m => m.First.Name + m.Second.Name));
    }
}

public class StageCatalogTests
{
    [Theory]
    [InlineData(CareerStage.Park)]
    [InlineData(CareerStage.Downtown)]
    [InlineData(CareerStage.Beach)]
    [InlineData(CareerStage.StormyNight)]
    [InlineData(CareerStage.Moon)]
    public void Every_stage_has_one_named_champion_and_it_is_the_strongest(CareerStage stage)
    {
        var rivals = StageCatalog.CreateRivals(stage, new Random(9));

        Assert.Equal(7, rivals.Count);
        Assert.Single(rivals, rival => rival.IsBoss);
        Assert.True(rivals[^1].IsBoss);
        Assert.Equal(rivals.Max(r => r.Style.Rating), rivals[^1].Style.Rating);
        Assert.Equal(rivals.Count, rivals.Select(r => r.Name).Distinct().Count());
    }

    [Fact]
    public void Moon_rivals_are_moon_pigeons_and_the_dark_side_is_for_the_strongest()
    {
        var rivals = StageCatalog.CreateRivals(CareerStage.Moon, new Random(3));

        Assert.All(rivals.Take(6), rival => Assert.Contains(rival.Name, NamePools.MoonPigeons));
        Assert.Equal("Commander Coo", rivals[^1].Name);
        Assert.Equal(FlightModifier.Night, rivals[^1].Modifier);
        Assert.Contains(rivals, rival => rival.Modifier == FlightModifier.Hawks);
    }

    [Fact]
    public void Downtown_has_rush_hour_on_some_duels()
    {
        var rivals = StageCatalog.CreateRivals(CareerStage.Downtown, new Random(3));

        Assert.Contains(rivals, rival => rival.Modifier == FlightModifier.FastTargets);
        Assert.Contains(rivals, rival => rival.Modifier == FlightModifier.None);
    }

    [Fact]
    public void Stages_get_harder()
    {
        var averages = Enum.GetValues<CareerStage>()
            .Select(stage => StageCatalog.CreateRivals(stage, new Random(1)).Average(r => r.Style.Rating))
            .ToArray();

        for (var i = 1; i < averages.Length; i++)
        {
            Assert.True(averages[i] > averages[i - 1], $"Stage {i} is not harder than stage {i - 1}");
        }
    }

    [Fact]
    public void Each_stage_changes_the_rules_not_only_the_rivals()
    {
        var park = StageCatalog.Get(CareerStage.Park).Rules;
        var downtown = StageCatalog.Get(CareerStage.Downtown).Rules;
        var beach = StageCatalog.Get(CareerStage.Beach).Rules;
        var storm = StageCatalog.Get(CareerStage.StormyNight).Rules;
        var moon = StageCatalog.Get(CareerStage.Moon).Rules;

        Assert.True(park.UnlimitedAmmo && park.AimGuide);
        Assert.True(park.GapSize > downtown.GapSize && park.ForwardSpeed < downtown.ForwardSpeed);
        Assert.False(downtown.UnlimitedAmmo || downtown.AimGuide);
        Assert.True(beach.WindStrength > 0f && beach.HawkChance > 0f);
        Assert.True(storm.Darkness && storm.AmmoCapacity < downtown.AmmoCapacity);
        Assert.True(moon.Gravity < downtown.Gravity && moon.BombGravity < downtown.BombGravity);
        Assert.All(new[] { park, downtown, beach, storm, moon }, rules => Assert.True(rules.HasFinishLine));
    }

    [Fact]
    public void Rules_against_a_rival_include_its_special_rule()
    {
        var stage = StageCatalog.Get(CareerStage.Moon);
        var champion = StageCatalog.CreateRivals(CareerStage.Moon, new Random(3))[^1];

        var rules = stage.RulesAgainst(champion);

        Assert.True(rules.Darkness);
        Assert.Equal(stage.Rules.Gravity, rules.Gravity);
    }
}

public class ReputationTests
{
    private static FlyerResult Flight(int hits, int bombs) => new(500, 300, bombs, hits, 0, hits, 0, true, null);

    [Fact]
    public void Wins_are_worth_more_in_later_rounds_and_stages()
    {
        var quarterfinal = Reputation.ForDuel(CareerStage.Park, 0, true, Flight(1, 4), false);
        var final = Reputation.ForDuel(CareerStage.Park, 2, true, Flight(1, 4), false);
        var beachFinal = Reputation.ForDuel(CareerStage.Beach, 2, true, Flight(1, 4), false);

        Assert.True(final.Total > quarterfinal.Total);
        Assert.Equal(final.Total * 3, beachFinal.Total);
    }

    [Fact]
    public void Accurate_flights_and_titles_give_bonuses()
    {
        var gain = Reputation.ForDuel(CareerStage.Park, 2, true, Flight(4, 5), wonTitle: true);

        Assert.Equal(20, gain.Victory);
        Assert.Equal(5, gain.Sharpshooter);
        Assert.Equal(25, gain.Title);
        Assert.Equal(50, gain.Total);
    }

    [Theory]
    [InlineData(2, 2, 0)]
    [InlineData(3, 4, 5)]
    [InlineData(3, 5, 0)]
    public void Sharpshooter_needs_three_hits_and_75_percent(int hits, int bombs, int expected)
    {
        Assert.Equal(expected, Reputation.ForDuel(CareerStage.Park, 0, true, Flight(hits, bombs), false).Sharpshooter);
    }

    [Fact]
    public void A_loss_still_gives_a_little_reputation()
    {
        var gain = Reputation.ForDuel(CareerStage.Downtown, 1, false, Flight(5, 5), false);

        Assert.Equal(0, gain.Victory);
        Assert.Equal(0, gain.Sharpshooter);
        Assert.Equal(4, gain.Effort);
    }

    [Theory]
    [InlineData(0, CareerRank.Fledgling)]
    [InlineData(49, CareerRank.Fledgling)]
    [InlineData(50, CareerRank.ParkRegular)]
    [InlineData(400, CareerRank.SkyAce)]
    [InlineData(5000, CareerRank.Legend)]
    public void Ranks_follow_the_reputation(int reputation, CareerRank expected)
    {
        Assert.Equal(expected, Reputation.RankOf(reputation));
    }

    [Fact]
    public void The_top_rank_has_no_next_threshold()
    {
        Assert.Equal(50, Reputation.NextRankAt(0));
        Assert.Null(Reputation.NextRankAt(5000));
    }
}

public class CareerProgressTests
{
    private static FlyerResult Player(int score) => new(score, 300, 4, 3, 1, 3, 2, true, null);

    private static FlightOver Won => new(new[] { Player(900), Player(400) }, 0);

    private static FlightOver Lost => new(new[] { Player(400), Player(900) }, 1);

    private static CareerProgress NewCareer() => new() { Profile = new PlayerProfile("Pidge") };

    [Fact]
    public void Only_the_park_is_open_at_the_start()
    {
        var career = NewCareer();

        Assert.True(career.IsUnlocked(CareerStage.Park));
        Assert.All(Enum.GetValues<CareerStage>().Skip(1), stage => Assert.False(career.IsUnlocked(stage)));
    }

    [Fact]
    public void Winning_the_park_earns_enough_reputation_for_downtown()
    {
        var career = NewCareer();
        var bracket = career.OpenStage(CareerStage.Park, 7);

        var total = 0;
        for (var i = 0; i < 3; i++)
        {
            total += career.RecordDuel(bracket, Won).Total;
        }

        Assert.Equal(total, career.Reputation);
        Assert.True(career.HasTitle(CareerStage.Park));
        Assert.True(career.IsUnlocked(CareerStage.Downtown));
        Assert.Null(career.CurrentRun);
    }

    [Fact]
    public void Reputation_alone_never_opens_the_moon()
    {
        var career = NewCareer();
        career.Reputation = 100_000;

        Assert.True(career.IsUnlocked(CareerStage.StormyNight));
        Assert.False(career.IsUnlocked(CareerStage.Moon));

        career.Titles.Add(CareerStage.StormyNight);
        Assert.True(career.IsUnlocked(CareerStage.Moon));
    }

    [Fact]
    public void A_win_saves_the_run_and_a_loss_ends_it()
    {
        var career = NewCareer();
        var bracket = career.OpenStage(CareerStage.Park, 7);

        career.RecordDuel(bracket, Won);
        Assert.Equal(1, career.CurrentRun!.RoundsWon);

        career.RecordDuel(bracket, Lost);
        Assert.Null(career.CurrentRun);
        Assert.False(career.HasTitle(CareerStage.Park));
    }

    [Fact]
    public void Opening_a_stage_in_progress_resumes_it()
    {
        var career = NewCareer();
        var bracket = career.OpenStage(CareerStage.Park, 99);
        career.RecordDuel(bracket, Won);

        var resumed = career.OpenStage(CareerStage.Park, 12345);

        Assert.Equal(99, resumed.Seed);
        Assert.Equal(1, resumed.RoundsWon);
    }

    [Fact]
    public void Chapters_are_shown_only_once()
    {
        var career = NewCareer();

        Assert.True(career.MarkChapterSeen(CareerStage.Park));
        Assert.False(career.MarkChapterSeen(CareerStage.Park));
    }

    [Fact]
    public void Reset_erases_progress_but_keeps_the_profile()
    {
        var career = NewCareer();
        career.Reputation = 500;
        career.Titles.Add(CareerStage.Park);
        career.MarkChapterSeen(CareerStage.Park);
        career.OpenStage(CareerStage.Downtown, 1);

        career.ResetProgress();

        Assert.Equal(0, career.Reputation);
        Assert.Empty(career.Titles);
        Assert.Empty(career.SeenChapters);
        Assert.Null(career.CurrentRun);
        Assert.NotNull(career.Profile);
    }

    [Fact]
    public void Sanitize_drops_invalid_saved_values()
    {
        var career = NewCareer();
        career.Reputation = -10;
        career.Titles.Add((CareerStage)42);
        career.Titles.Add(CareerStage.Park);
        career.Titles.Add(CareerStage.Park);
        career.CurrentRun = new StageRun { Stage = CareerStage.Beach, RoundsWon = 7 };

        career.Sanitize();

        Assert.Equal(0, career.Reputation);
        Assert.Equal(new[] { CareerStage.Park }, career.Titles);
        Assert.Null(career.CurrentRun);
    }
}
