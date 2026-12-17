using System;
using System.Linq;
using CrappyBird.Core;
using CrappyBird.Core.Career;
using CrappyBird.Core.Controllers;
using CrappyBird.Core.Events;
using Xunit;

namespace CrappyBird.Tests;

/// <summary>Runs whole flights with CPU pigeons, the same way the balance simulations do.</summary>
internal static class Simulation
{
    /// <summary>Flies a course to the end with one or two CPUs; every random choice is seeded.</summary>
    public static FlightOver Run(FlightRules rules, Scenery scenery, int seed, CpuProfile first, CpuProfile? second = null)
    {
        var flight = new Flight(rules, scenery, seed, second is null ? 1 : 2, new EventBus());
        var controllers = second is null
            ? new[] { new CpuController(first, new Random(seed * 3 + 1)) }
            : new[] { new CpuController(first, new Random(seed * 3 + 1)), new CpuController(second, new Random(seed * 7 + 2)) };
        var commands = new BirdCommand[controllers.Length];

        // Five minutes of flight at most: a safety net, courses with a finish line end long before.
        for (var step = 0; step < 60 * 300 && flight.Phase != FlightPhase.Over; step++)
        {
            for (var i = 0; i < controllers.Length; i++)
            {
                commands[i] = controllers[i].GetCommand(flight, i, 1f / 60f);
            }

            flight.Update(1f / 60f, commands);
        }

        return flight.Result!;
    }
}

public class CpuTests
{
    [Fact]
    public void Profiles_are_rated_in_order()
    {
        Assert.True(CpuProfile.Rookie.Rating < CpuProfile.Challenger.Rating);
        Assert.True(CpuProfile.Challenger.Rating < CpuProfile.Master.Rating);
        Assert.InRange(CpuProfile.Master.Rating, 1, 100);
    }

    [Theory]
    [InlineData(CareerStage.Park)]
    [InlineData(CareerStage.Beach)]
    [InlineData(CareerStage.Moon)]
    public void The_master_finishes_every_stage(CareerStage stage)
    {
        var definition = StageCatalog.Get(stage);

        for (var seed = 1; seed <= 3; seed++)
        {
            var result = Simulation.Run(definition.Rules, definition.Scenery, seed, CpuProfile.Master);
            Assert.True(result.Player.Finished, $"{stage} seed {seed}: {result.Player.Crash}");
        }
    }

    [Fact]
    public void The_master_dodges_hawks()
    {
        var rules = FlightModifiers.Apply(FlightRules.Default with { CourseLength = 8000f }, FlightModifier.Hawks);

        var finished = Enumerable.Range(1, 6).Count(seed => Simulation.Run(rules, Scenery.Beach, seed, CpuProfile.Master).Player.Finished);

        Assert.True(finished >= 5, $"Only {finished} of 6 flights finished");
    }

    [Fact]
    public void Better_profiles_score_more()
    {
        var rules = FlightRules.Default with { CourseLength = 6000f };
        double Average(CpuProfile profile) =>
            Enumerable.Range(1, 6).Average(seed => Simulation.Run(rules, Scenery.Downtown, seed, profile).Player.Score);

        Assert.True(Average(CpuProfile.Master) > Average(CpuProfile.Rookie) * 1.3);
    }

    [Fact]
    public void Two_birds_fly_the_same_course_and_one_of_them_wins()
    {
        var rules = StageCatalog.Get(CareerStage.Park).Rules;

        var result = Simulation.Run(rules, Scenery.Park, 4, CpuProfile.Master, CpuProfile.Rookie);

        Assert.Equal(2, result.Flyers.Count);
        Assert.NotNull(result.WinnerIndex);
        Assert.Equal(0, result.WinnerIndex);
    }

    [Fact]
    public void The_cpu_does_nothing_during_the_countdown()
    {
        var flight = new Flight(FlightRules.Default, Scenery.Park, 1, 1, new EventBus());
        var cpu = new CpuController(CpuProfile.Master, new Random(1));

        Assert.Equal(BirdCommand.None, cpu.GetCommand(flight, 0, 1f / 60f));
    }
}
