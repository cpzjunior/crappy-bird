using System;
using System.Numerics;
using CrappyBird.Core;
using Xunit;

namespace CrappyBird.Tests;

public class BombTests
{
    private static readonly FlightRules Rules = FlightRules.Default;

    [Fact]
    public void The_prediction_is_exactly_what_a_real_bomb_does()
    {
        var start = new Vector2(100f, 200f);
        var velocity = new Vector2(260f, Bomb.DropSpeed);
        var predicted = BombPath.Predict(start, velocity, Rules, wind: 30f);

        var bomb = new Bomb(0, start, velocity);
        var seconds = 0f;
        while (bomb.Position.Y < FlightWorld.GroundY)
        {
            bomb.Update(Rules, 30f, BombPath.StepSeconds);
            seconds += BombPath.StepSeconds;
        }

        Assert.Equal(predicted.X, bomb.Position.X, 3);
        Assert.Equal(predicted.Seconds, seconds, 3);
    }

    [Fact]
    public void Drag_makes_a_bomb_land_ahead_of_the_drop_but_behind_the_bird()
    {
        var start = new Vector2(1000f, 250f);
        var speed = 260f;
        var landing = BombPath.Predict(start, new Vector2(speed, Bomb.DropSpeed), Rules, 0f);

        var birdX = start.X + speed * landing.Seconds;
        Assert.True(landing.X > start.X, "the bomb keeps part of the bird's speed");
        Assert.True(landing.X < birdX - 30f, "the bird flies on, ahead of its bomb");
    }

    [Fact]
    public void A_tailwind_carries_bombs_further()
    {
        var start = new Vector2(0f, 250f);
        var velocity = new Vector2(260f, Bomb.DropSpeed);

        var calm = BombPath.Predict(start, velocity, Rules, 0f);
        var tailwind = BombPath.Predict(start, velocity, Rules, 100f);
        var headwind = BombPath.Predict(start, velocity, Rules, -100f);

        Assert.True(tailwind.X > calm.X);
        Assert.True(headwind.X < calm.X);
    }

    [Fact]
    public void Low_gravity_bombs_fall_for_longer()
    {
        var start = new Vector2(0f, 250f);
        var velocity = new Vector2(260f, Bomb.DropSpeed);
        var moon = FlightModifiers.Apply(Rules, FlightModifier.LowGravity);

        Assert.True(BombPath.Predict(start, velocity, moon, 0f).Seconds > BombPath.Predict(start, velocity, Rules, 0f).Seconds * 1.2f);
    }

    [Fact]
    public void A_gate_in_the_way_stops_the_prediction()
    {
        var gate = new Gate(200f, 96f, 300f, 200f, 0);
        var landing = BombPath.Predict(new Vector2(150f, 300f), new Vector2(260f, Bomb.DropSpeed), Rules, 0f, new[] { gate });

        Assert.True(landing.HitsGate);
        Assert.InRange(landing.X, gate.Left, gate.Right);
    }
}

public class ScoringTests
{
    [Theory]
    [InlineData(0f, BombGrade.Perfect)]
    [InlineData(4.4f, BombGrade.Perfect)]
    [InlineData(5f, BombGrade.Good)]
    [InlineData(9.6f, BombGrade.Good)]
    [InlineData(12f, BombGrade.Hit)]
    public void Grades_depend_on_the_distance_from_the_middle(float offset, BombGrade expected)
    {
        // A 30-wide target: half width 15, Perfect up to 4.5 from the middle (30%), Good up to 9.75 (65%).
        Assert.Equal(expected, Scoring.Grade(100f + offset, 100f, 30f));
        Assert.Equal(expected, Scoring.Grade(100f - offset, 100f, 30f));
    }

    [Fact]
    public void The_combo_multiplier_grows_up_to_five()
    {
        Assert.Equal(1, Scoring.ComboMultiplier(0));
        Assert.Equal(2, Scoring.ComboMultiplier(1));
        Assert.Equal(5, Scoring.ComboMultiplier(4));
        Assert.Equal(5, Scoring.ComboMultiplier(40));
    }

    [Fact]
    public void Points_combine_target_accuracy_and_combo()
    {
        Assert.Equal(50, Scoring.HitPoints(TargetKind.Pedestrian, BombGrade.Perfect, 0));
        Assert.Equal(30, Scoring.HitPoints(TargetKind.Statue, BombGrade.Good, 1));
        Assert.Equal(300, Scoring.HitPoints(TargetKind.Vip, BombGrade.Hit, 9));
    }

    [Fact]
    public void Every_twenty_units_is_one_meter_and_one_point()
    {
        Assert.Equal(0, Scoring.DistancePoints(-50f));
        Assert.Equal(150, Scoring.DistancePoints(3000f));
    }
}
