using System;
using System.Linq;
using System.Numerics;
using CrappyBird.Core;
using CrappyBird.Core.Events;
using Xunit;

namespace CrappyBird.Tests;

public class CourseTests
{
    private static Course Generate(FlightRules rules, int seed, float until = 20000f)
    {
        var course = new Course(rules, Scenery.Downtown, seed);
        course.EnsureGeneratedUntil(until);
        return course;
    }

    [Fact]
    public void The_same_seed_builds_the_same_course()
    {
        var a = Generate(FlightRules.Default, 42);
        var b = Generate(FlightRules.Default, 42);

        Assert.Equal(a.Gates.Select(g => (g.Left, g.GapCenter)), b.Gates.Select(g => (g.Left, g.GapCenter)));
        Assert.Equal(a.Targets.Select(t => (t.Kind, t.X)), b.Targets.Select(t => (t.Kind, t.X)));
        Assert.Equal(a.Crumbs.Select(c => c.Position), b.Crumbs.Select(c => c.Position));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Openings_stay_on_screen_and_within_climbing_reach(int seed)
    {
        foreach (var rules in new[] { FlightRules.Default, FlightModifiers.Apply(FlightRules.Default, FlightModifier.LowGravity), FlightRules.Default with { SpeedRamp = 3f } })
        {
            var course = new Course(rules, Scenery.Park, seed);
            course.EnsureGeneratedUntil(30000f);
            var gates = course.Gates;

            Assert.All(gates, gate =>
            {
                Assert.True(gate.GapTop >= FlightWorld.CeilingY);
                Assert.True(gate.GapBottom <= FlightWorld.GroundY - 60f);
            });

            for (var i = 1; i < gates.Count; i++)
            {
                var spacing = gates[i].Left - gates[i - 1].Left;
                Assert.InRange(spacing, rules.GateSpacing * 0.85f - 0.01f, rules.GateSpacing * 1.15f + 0.01f);

                var seconds = spacing / rules.SpeedAtDistance(gates[i - 1].Left);
                var change = MathF.Abs(gates[i].GapCenter - gates[i - 1].GapCenter);
                Assert.True(change <= course.MaxHeightChange(seconds) + 0.01f, $"Gate {i} moves {change} in {seconds}s");
            }
        }
    }

    [Fact]
    public void Targets_walk_on_open_ground_never_under_a_pillar()
    {
        var course = Generate(FlightRules.Default, 7);

        foreach (var target in course.Targets)
        {
            foreach (var gate in course.Gates)
            {
                var laneLeft = target.LaneLeft - target.Width / 2f;
                var laneRight = target.LaneRight + target.Width / 2f;
                Assert.True(laneRight <= gate.Left || laneLeft >= gate.Right, $"Target {target.Id} overlaps the gate at {gate.Left}");
            }
        }
    }

    [Fact]
    public void Hawks_meet_the_birds_between_two_gates()
    {
        var rules = FlightRules.Default with { HawkChance = 1f };
        var course = Generate(rules, 3, 8000f);

        Assert.NotEmpty(course.Hawks);
        foreach (var hawk in course.Hawks)
        {
            // Solve spawnX - hawkSpeed·t = birdSpeed·t for the meeting point.
            var meetX = hawk.SpawnX * rules.ForwardSpeed / (rules.ForwardSpeed + hawk.Speed);
            var meetTime = rules.TimeToReach(meetX);
            Assert.Equal(meetX, hawk.PositionAt(meetTime).X, 1);
            Assert.DoesNotContain(course.Gates, gate => meetX > gate.Left - 20f && meetX < gate.Right + 20f);
        }
    }

    [Fact]
    public void A_course_with_a_finish_line_ends_before_it()
    {
        var rules = FlightRules.Default with { CourseLength = 5000f };
        var course = Generate(rules, 5, 50000f);

        Assert.True(course.Gates.Count > 3);
        Assert.All(course.Gates, gate => Assert.True(gate.Right < rules.CourseLength - 200f));
        Assert.Contains(course.Targets, target => target.X > course.Gates[^1].Right);
    }

    [Fact]
    public void An_endless_flight_forgets_what_it_left_behind()
    {
        var flight = new Flight(FlightRules.Default, Scenery.Park, 1, 1, new EventBus());
        var commands = new[] { BirdCommand.None };
        while (flight.Phase == FlightPhase.Countdown)
        {
            flight.Update(1f / 60f, commands);
        }

        // Carry the bird far away along a safe path (never inside a pillar), as if it flew for
        // many minutes.
        for (var x = 0f; x < 200000f; x += 500f)
        {
            var safeX = x;
            foreach (var gate in flight.Gates)
            {
                if (safeX + 30f > gate.Left && safeX - 30f < gate.Right)
                {
                    safeX = gate.Right + 40f;
                }
            }

            flight.Player.Bird.Position = new Vector2(safeX, 300f);
            flight.Player.Bird.Velocity = new Vector2(flight.Speed, 0f);
            flight.Update(1f / 60f, commands);
        }

        Assert.Equal(FlightPhase.Flying, flight.Phase);
        Assert.InRange(flight.Gates.Count, 1, 10);
        Assert.InRange(flight.Targets.Count, 1, 25);
    }
}
