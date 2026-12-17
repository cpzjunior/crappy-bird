using System;
using System.Collections.Generic;
using System.Linq;
using CrappyBird.Core.Events;

namespace CrappyBird.Core.Career;

/// <summary>Who the player is in the career.</summary>
/// <param name="Name">Display name.</param>
public sealed record PlayerProfile(string Name)
{
    /// <summary>Longest name accepted (keeps it readable in the bracket).</summary>
    public const int MaxNameLength = 14;
}

/// <summary>A stage in progress: enough data to rebuild its bracket with <see cref="Bracket.Restore"/>.</summary>
public sealed class StageRun
{
    /// <summary>Stage being played.</summary>
    public CareerStage Stage { get; set; }

    /// <summary>Seed of the bracket.</summary>
    public int Seed { get; set; }

    /// <summary>Duels already won.</summary>
    public int RoundsWon { get; set; }
}

/// <summary>
/// Everything the career remembers between sessions: profile, reputation, titles, chapters
/// already read and the stage in progress. It is saved as JSON, which is why it uses simple
/// settable properties.
/// </summary>
public sealed class CareerProgress
{
    /// <summary>The player's profile, or null before it is created.</summary>
    public PlayerProfile? Profile { get; set; }

    /// <summary>Reputation points; they only grow.</summary>
    public int Reputation { get; set; }

    /// <summary>Stages already won.</summary>
    public List<CareerStage> Titles { get; set; } = new();

    /// <summary>Stages whose opening chapter was already shown.</summary>
    public List<CareerStage> SeenChapters { get; set; } = new();

    /// <summary>The stage being played, if any.</summary>
    public StageRun? CurrentRun { get; set; }

    /// <summary>Current rank, derived from the reputation.</summary>
    public CareerRank Rank => Core.Career.Reputation.RankOf(Reputation);

    /// <summary>
    /// A stage is open when the reputation is high enough. The secret moon base also needs
    /// an invitation: the stormy night title.
    /// </summary>
    /// <param name="stage">Stage to check.</param>
    public bool IsUnlocked(CareerStage stage) =>
        Reputation >= StageCatalog.Get(stage).RequiredReputation
        && (stage != CareerStage.Moon || HasTitle(CareerStage.StormyNight));

    /// <summary>True if the stage was already won at least once.</summary>
    /// <param name="stage">Stage to check.</param>
    public bool HasTitle(CareerStage stage) => Titles.Contains(stage);

    /// <summary>Marks a stage's chapter as read.</summary>
    /// <param name="stage">The stage.</param>
    /// <returns>True the first time (the chapter should be shown).</returns>
    public bool MarkChapterSeen(CareerStage stage)
    {
        if (SeenChapters.Contains(stage))
        {
            return false;
        }

        SeenChapters.Add(stage);
        return true;
    }

    /// <summary>
    /// Returns the bracket of a stage: the saved one if that stage is in progress, otherwise
    /// a newly drawn one (which replaces any other run in progress).
    /// </summary>
    /// <param name="stage">Stage to play.</param>
    /// <param name="newSeed">Seed used if a new bracket must be drawn.</param>
    public Bracket OpenStage(CareerStage stage, int newSeed)
    {
        var profile = Profile ?? new PlayerProfile("Player");
        var definition = StageCatalog.Get(stage);

        if (CurrentRun is { } run && run.Stage == stage)
        {
            return Bracket.Restore(definition, profile, run.Seed, run.RoundsWon);
        }

        CurrentRun = new StageRun { Stage = stage, Seed = newSeed };
        return new Bracket(definition, profile, newSeed);
    }

    /// <summary>Erases reputation, titles, chapters and the stage in progress, keeping the profile.</summary>
    public void ResetProgress()
    {
        Reputation = 0;
        Titles.Clear();
        SeenChapters.Clear();
        CurrentRun = null;
    }

    /// <summary>
    /// Records the result of the player's duel in the bracket and in the career: reputation,
    /// titles and the saved run.
    /// </summary>
    /// <param name="bracket">Bracket the duel belongs to.</param>
    /// <param name="result">How the duel ended (the player is flyer 0).</param>
    /// <returns>The reputation earned, item by item.</returns>
    public ReputationGain RecordDuel(Bracket bracket, FlightOver result)
    {
        var stage = bracket.Stage.Stage;
        var round = bracket.CurrentRound;
        var playerWon = result.PlayerWon;

        bracket.RecordPlayerResult(playerWon);
        var wonTitle = bracket.Status == BracketStatus.Champion;
        var gain = Core.Career.Reputation.ForDuel(stage, round, playerWon, result.Player, wonTitle);
        Reputation += gain.Total;

        switch (bracket.Status)
        {
            case BracketStatus.Champion:
                if (!Titles.Contains(stage))
                {
                    Titles.Add(stage);
                }

                CurrentRun = null;
                break;

            case BracketStatus.Eliminated:
                CurrentRun = null;
                break;

            default:
                CurrentRun = new StageRun { Stage = stage, Seed = bracket.Seed, RoundsWon = bracket.RoundsWon };
                break;
        }

        return gain;
    }

    /// <summary>
    /// Fixes values that may have been hand-edited or saved by an older version: unknown
    /// stages are dropped and a run of an unknown stage is forgotten.
    /// </summary>
    public void Sanitize()
    {
        Reputation = Math.Max(0, Reputation);
        Titles = (Titles ?? new List<CareerStage>()).Where(stage => Enum.IsDefined(stage)).Distinct().ToList();
        SeenChapters = (SeenChapters ?? new List<CareerStage>()).Where(stage => Enum.IsDefined(stage)).Distinct().ToList();
        if (CurrentRun is { } run && (!Enum.IsDefined(run.Stage) || run.RoundsWon is < 0 or > 2))
        {
            CurrentRun = null;
        }

        if (Profile is { } profile && string.IsNullOrWhiteSpace(profile.Name))
        {
            Profile = null;
        }
    }
}
