using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using CrappyBird.Core;
using CrappyBird.Core.Events;
using Xunit;

namespace CrappyBird.Tests;

/// <summary>Helpers to build flights and drive them step by step.</summary>
internal sealed class FlightHarness
{
    public const float Step = 1f / 60f;

    public FlightHarness(FlightRules? rules = null, int seed = 1, int flyers = 1, Scenery scenery = Scenery.Park)
    {
        Rules = rules ?? FlightRules.Default;
        Flight = new Flight(Rules, scenery, seed, flyers, Events);
        Events.Subscribe<FlightStarted>(e => Log.Add(e));
        Events.Subscribe<TargetHit>(e => Log.Add(e));
        Events.Subscribe<BombMissed>(e => Log.Add(e));
        Events.Subscribe<BombDropped>(e => Log.Add(e));
        Events.Subscribe<BellyEmpty>(e => Log.Add(e));
        Events.Subscribe<CrumbEaten>(e => Log.Add(e));
        Events.Subscribe<BirdCrashed>(e => Log.Add(e));
        Events.Subscribe<BirdFinished>(e => Log.Add(e));
        Events.Subscribe<FlightOver>(e => Log.Add(e));
    }

    public FlightRules Rules { get; }

    public EventBus Events { get; } = new();

    public Flight Flight { get; }

    public List<object> Log { get; } = new();

    public Bird Bird => Flight.Player.Bird;

    /// <summary>Runs the countdown until the birds fly.</summary>
    public FlightHarness Start()
    {
        while (Flight.Phase == FlightPhase.Countdown)
        {
            Update();
        }

        return this;
    }

    /// <summary>One step; the player's command is given, the rival (if any) does nothing.</summary>
    public void Update(bool flap = false, bool drop = false)
    {
        var commands = new BirdCommand[Flight.Flyers.Count];
        commands[0] = new BirdCommand(flap, drop);
        Flight.Update(Step, commands);
    }

    /// <summary>Steps while flapping whenever the bird sinks below an altitude (a simple autopilot).</summary>
    public void HoldAltitude(float y, int steps)
    {
        for (var i = 0; i < steps && Flight.Phase != FlightPhase.Over; i++)
        {
            Update(flap: Bird.Position.Y > y && Bird.Velocity.Y >= 0f);
        }
    }

    /// <summary>Puts the bird somewhere, keeping it level.</summary>
    public void Teleport(float x, float y)
    {
        Bird.Position = new Vector2(x, y);
        Bird.Velocity = new Vector2(Flight.Speed, 0f);
    }

    public IEnumerable<T> Logged<T>() => Log.OfType<T>();
}

public class BirdPhysicsTests
{
    [Fact]
    public void The_rival_starts_above_the_player_and_keeps_that_height_in_the_countdown()
    {
        var harness = new FlightHarness(flyers: 2);
        var player = harness.Flight.Flyers[0].Bird;
        var rival = harness.Flight.Flyers[1].Bird;

        for (var i = 0; i < 90; i++)
        {
            harness.Update();
            Assert.Equal(FlightWorld.StartY + FlightWorld.RivalStartOffsetY, rival.Position.Y - (player.Position.Y - FlightWorld.StartY), 3);
        }

        Assert.True(player.Position.Y - rival.Position.Y > player.Radius + rival.Radius);
    }

    [Fact]
    public void A_flap_replaces_the_vertical_speed()
    {
        var harness = new FlightHarness().Start();
        harness.HoldAltitude(10000f, 20); // fall for a while

        harness.Update(flap: true);

        var expected = -harness.Rules.FlapSpeed + harness.Rules.Gravity * FlightHarness.Step;
        Assert.Equal(expected, harness.Bird.Velocity.Y, 3);
    }

    [Fact]
    public void Falling_speed_is_capped()
    {
        var harness = new FlightHarness().Start();
        harness.Teleport(100f, FlightWorld.CeilingY + 20f);

        for (var i = 0; i < 40; i++)
        {
            harness.Update();
        }

        Assert.Equal(harness.Rules.MaxFallSpeed, harness.Bird.Velocity.Y, 3);
    }

    [Fact]
    public void The_ceiling_stops_the_bird_without_crashing_it()
    {
        var harness = new FlightHarness().Start();

        for (var i = 0; i < 120; i++)
        {
            harness.Update(flap: true);
        }

        Assert.Equal(FlightWorld.CeilingY + harness.Bird.Radius, harness.Bird.Position.Y, 3);
        Assert.True(harness.Flight.Player.IsFlying);
    }

    [Fact]
    public void Birds_hover_during_the_countdown_and_then_fly_forward()
    {
        var harness = new FlightHarness();
        for (var i = 0; i < 60; i++)
        {
            harness.Update(flap: true);
        }

        Assert.Equal(FlightPhase.Countdown, harness.Flight.Phase);
        Assert.Equal(FlightWorld.StartX, harness.Bird.Position.X);

        harness.Start();
        harness.Update();

        Assert.Single(harness.Logged<FlightStarted>());
        Assert.True(harness.Bird.Position.X > FlightWorld.StartX);
    }

    [Fact]
    public void Speed_ramps_up_with_time_until_the_maximum()
    {
        var rules = FlightRules.Default with { ForwardSpeed = 200f, SpeedRamp = 10f, MaxForwardSpeed = 300f };

        Assert.Equal(200f, rules.SpeedAtTime(0f));
        Assert.Equal(250f, rules.SpeedAtTime(5f));
        Assert.Equal(300f, rules.SpeedAtTime(60f));

        // Torricelli: v² = v0² + 2·a·d → after 1100 units, v² = 40000 + 22000.
        Assert.Equal(MathF.Sqrt(62000f), rules.SpeedAtDistance(1100f), 2);
        Assert.Equal(5f, rules.TimeToReach(1125f), 2);
    }
}

public class CollisionTests
{
    [Fact]
    public void Touching_the_ground_ends_the_flight()
    {
        var harness = new FlightHarness().Start();

        for (var i = 0; i < 600 && harness.Flight.Phase != FlightPhase.Over; i++)
        {
            harness.Update();
        }

        Assert.Equal(FlightPhase.Over, harness.Flight.Phase);
        Assert.Equal(CrashCause.Ground, harness.Flight.Result!.Player.Crash);
        Assert.Equal(CrashCause.Ground, harness.Logged<BirdCrashed>().Single().Cause);
    }

    [Fact]
    public void Flying_into_a_pillar_crashes()
    {
        var harness = new FlightHarness().Start();
        var gate = harness.Flight.Gates[0];
        harness.Teleport(gate.Left - harness.Bird.Radius - 2f, gate.GapTop - 40f);

        harness.Update();
        harness.Update();

        Assert.Equal(CrashCause.Gate, harness.Logged<BirdCrashed>().Single().Cause);
    }

    [Fact]
    public void Flying_through_the_opening_is_safe()
    {
        var harness = new FlightHarness().Start();
        var gate = harness.Flight.Gates[0];
        harness.Teleport(gate.Left - 60f, gate.GapCenter);

        harness.HoldAltitude(gate.GapCenter + 20f, 90);

        Assert.True(harness.Bird.Position.X > gate.Right);
        Assert.Empty(harness.Logged<BirdCrashed>());
    }

    [Fact]
    public void A_hawk_ends_the_flight()
    {
        var harness = new FlightHarness(FlightRules.Default with { HawkChance = 1f }).Start();
        var hawk = harness.Flight.Hawks[0];
        harness.Teleport(hawk.Position.X - 30f, hawk.Position.Y);

        harness.Update();
        harness.Update();

        Assert.Equal(CrashCause.Hawk, harness.Logged<BirdCrashed>().Single().Cause);
    }

    [Fact]
    public void Crossing_the_finish_line_ends_a_solo_flight()
    {
        var harness = new FlightHarness(FlightRules.Default with { CourseLength = 3000f }).Start();
        harness.Teleport(harness.Flight.FinishX - 2f, 300f);

        harness.Update();
        harness.Update();

        Assert.Single(harness.Logged<BirdFinished>());
        Assert.Equal(FlightPhase.Over, harness.Flight.Phase);
        Assert.True(harness.Flight.Result!.Player.Finished);
        Assert.Null(harness.Flight.Result.WinnerIndex);
    }
}

public class BombingTests
{
    /// <summary>Still targets and no wind: every prediction is exact.</summary>
    private static FlightRules StillTargets => FlightRules.Default with { TargetSpeedScale = 0f, AmmoCapacity = 3 };

    /// <summary>Places the bird so that a bomb dropped now lands exactly on the middle of a target.</summary>
    private static void AimAt(FlightHarness harness, Target target)
    {
        harness.Teleport(target.X - 200f, 250f);
        var landing = BombPath.PredictDrop(harness.Bird, harness.Rules, 0f);
        harness.Teleport(target.X - 200f + (target.X - landing.X), 250f);
    }

    private static void WaitForBombs(FlightHarness harness)
    {
        for (var i = 0; i < 120 && harness.Flight.Bombs.Count > 0; i++)
        {
            // Keep the bird level and safe while the bomb falls.
            harness.Bird.Position = new Vector2(harness.Bird.Position.X, 250f);
            harness.Bird.Velocity = new Vector2(harness.Flight.Speed, 0f);
            harness.Update();
        }
    }

    [Fact]
    public void A_bomb_on_the_middle_of_a_target_is_a_perfect_hit()
    {
        var harness = new FlightHarness(StillTargets).Start();
        var target = harness.Flight.Targets[0];
        AimAt(harness, target);

        harness.Update(drop: true);
        WaitForBombs(harness);

        var hit = harness.Logged<TargetHit>().Single();
        Assert.Equal(BombGrade.Perfect, hit.Grade);
        Assert.Equal(Scoring.HitPoints(target.Kind, BombGrade.Perfect, 0), hit.Points);
        Assert.True(target.IsSplatted);
        Assert.Equal(1, harness.Flight.Player.Hits);
        Assert.Equal(1, harness.Flight.Player.Combo);
    }

    [Fact]
    public void Hits_in_a_row_grow_the_combo_and_a_miss_resets_it()
    {
        var harness = new FlightHarness(StillTargets).Start();
        var targets = harness.Flight.Targets.Take(2).ToArray();

        foreach (var target in targets)
        {
            AimAt(harness, target);
            harness.Update(drop: true);
            WaitForBombs(harness);
        }

        var hits = harness.Logged<TargetHit>().ToArray();
        Assert.Equal(new[] { 1, 2 }, hits.Select(h => h.ComboMultiplier));

        // Drop far from any target: the bomb lands on the ground and the combo is lost.
        harness.Teleport(targets[1].X + 20f, 250f);
        var landing = BombPath.PredictDrop(harness.Bird, harness.Rules, 0f);
        Assert.DoesNotContain(harness.Flight.Targets, t => MathF.Abs(t.X - landing.X) < t.Width);
        harness.Update(drop: true);
        WaitForBombs(harness);

        Assert.Equal(2, harness.Logged<BombMissed>().Single().LostCombo);
        Assert.Equal(0, harness.Flight.Player.Combo);
        Assert.Equal(2, harness.Flight.Player.BestCombo);
    }

    [Fact]
    public void The_belly_runs_out_and_crumbs_refill_it()
    {
        var harness = new FlightHarness(FlightRules.Default with { AmmoCapacity = 2, CrumbChance = 1f }).Start();

        for (var i = 0; i < 3; i++)
        {
            harness.Teleport(120f + i * 40f, 250f);
            harness.Update(drop: true);
            for (var wait = 0; wait < 20; wait++)
            {
                harness.Teleport(harness.Bird.Position.X, 250f);
                harness.Update();
            }
        }

        Assert.Equal(2, harness.Logged<BombDropped>().Count());
        Assert.Single(harness.Logged<BellyEmpty>());
        Assert.Equal(0, harness.Flight.Player.Ammo);

        var crumb = harness.Flight.Crumbs[0];
        harness.Teleport(crumb.Position.X - 5f, crumb.Position.Y);
        harness.Update();

        Assert.Single(harness.Logged<CrumbEaten>());
        Assert.Equal(1, harness.Flight.Player.Ammo);
        Assert.Equal(Scoring.CrumbPoints, harness.Flight.Player.CrumbPoints);
    }

    [Fact]
    public void The_cooldown_allows_one_bomb_at_a_time()
    {
        var harness = new FlightHarness().Start();
        harness.Teleport(100f, 250f);

        harness.Update(drop: true);
        harness.Update(drop: true);

        Assert.Single(harness.Logged<BombDropped>());
    }

    [Fact]
    public void A_target_can_only_be_hit_once()
    {
        var harness = new FlightHarness(StillTargets).Start();
        var target = harness.Flight.Targets[0];

        AimAt(harness, target);
        harness.Update(drop: true);
        WaitForBombs(harness);
        AimAt(harness, target);
        harness.Update(drop: true);
        WaitForBombs(harness);

        Assert.Single(harness.Logged<TargetHit>());
        Assert.Single(harness.Logged<BombMissed>());
    }
}

public class DuelTests
{
    private static FlyerResult Result(int score, int meters) => new(score, meters, 0, 0, 0, 0, 0, false, CrashCause.Gate);

    [Fact]
    public void The_higher_score_wins_then_the_longer_distance_then_the_player()
    {
        Assert.Equal(1, Flight.WinnerIndex(new[] { Result(100, 50), Result(101, 10) }));
        Assert.Equal(0, Flight.WinnerIndex(new[] { Result(100, 50), Result(100, 40) }));
        Assert.Equal(1, Flight.WinnerIndex(new[] { Result(100, 50), Result(100, 60) }));
        Assert.Equal(0, Flight.WinnerIndex(new[] { Result(100, 50), Result(100, 50) }));
    }

    [Fact]
    public void A_duel_goes_on_after_one_bird_crashes()
    {
        var harness = new FlightHarness(FlightRules.Default with { CourseLength = 3000f }, flyers: 2).Start();

        // The player dives into the ground; the rival (no commands) is still falling, so still flying.
        harness.Bird.Position = new Vector2(harness.Bird.Position.X, FlightWorld.GroundY - 5f);
        harness.Update();

        Assert.False(harness.Flight.Player.IsFlying);
        Assert.True(harness.Flight.Flyers[1].IsFlying);
        Assert.Equal(FlightPhase.Flying, harness.Flight.Phase);
    }

    [Fact]
    public void Forcing_the_end_uses_the_normal_result()
    {
        var harness = new FlightHarness(FlightRules.Default with { CourseLength = 3000f }, flyers: 2).Start();

        harness.Flight.ForceEnd(playerWins: true);

        var result = harness.Flight.Result!;
        Assert.True(result.PlayerWon);
        Assert.True(result.Player.Score > result.Flyers[1].Score);
        Assert.Single(harness.Logged<FlightOver>());
    }
}
