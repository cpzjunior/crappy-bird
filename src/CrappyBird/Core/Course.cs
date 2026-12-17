using System;
using System.Collections.Generic;
using System.Numerics;

namespace CrappyBird.Core;

/// <summary>
/// Everything placed along the way: gates, targets, crumbs and hawks. The course is generated
/// a little ahead of the birds and forgotten a little behind them, so an endless flight uses a
/// constant amount of memory.
/// </summary>
/// <remarks>
/// Every random choice comes from one seeded <see cref="Random"/>, in a fixed order. The same
/// seed therefore always builds the same course, which is how a career duel gives the player
/// and the rival exactly the same obstacles, and how tests replay a flight.
/// </remarks>
public sealed class Course
{
    /// <summary>X of the first gate: a few seconds of free flight to get ready.</summary>
    public const float FirstGateX = 900f;

    /// <summary>Space kept between a target's lane and a pillar.</summary>
    private const float LaneMargin = 30f;

    /// <summary>Distance between the bottom of the opening and the ground, at least.</summary>
    private const float MinPillarHeight = 70f;

    /// <summary>Distance between the top of the opening and the ceiling, at least.</summary>
    private const float MinHangingHeight = 50f;

    private readonly FlightRules _rules;
    private readonly Scenery _scenery;
    private readonly Random _random;
    private readonly List<Gate> _gates = new();
    private readonly List<Target> _targets = new();
    private readonly List<Crumb> _crumbs = new();
    private readonly List<Hawk> _hawks = new();
    private float _nextGateLeft = FirstGateX;
    private float _nextCenter;
    private int _nextTargetId;
    private bool _complete;

    /// <summary>Creates the course and generates its beginning.</summary>
    /// <param name="rules">Flight rules (gap size, spacing, chances...).</param>
    /// <param name="scenery">Decides which targets appear.</param>
    /// <param name="seed">Seed of every random choice.</param>
    public Course(FlightRules rules, Scenery scenery, int seed)
    {
        _rules = rules;
        _scenery = scenery;
        _random = new Random(seed);
        Seed = seed;
        _nextCenter = Math.Clamp(FlightWorld.StartY + 40f, MinCenter, MaxCenter);
        FinishX = rules.HasFinishLine ? rules.CourseLength : float.PositiveInfinity;

        // The stretch before the first gate is open ground: a safe place for a first bomb.
        PlaceTargets(420f, FirstGateX);
    }

    /// <summary>Seed that generated this course.</summary>
    public int Seed { get; }

    /// <summary>X of the finish line; infinity for an endless flight.</summary>
    public float FinishX { get; }

    /// <summary>Gates generated so far (and not yet forgotten), from left to right.</summary>
    public IReadOnlyList<Gate> Gates => _gates;

    /// <summary>Targets generated so far, from left to right.</summary>
    public IReadOnlyList<Target> Targets => _targets;

    /// <summary>Crumbs generated so far.</summary>
    public IReadOnlyList<Crumb> Crumbs => _crumbs;

    /// <summary>Hawks generated so far.</summary>
    public IReadOnlyList<Hawk> Hawks => _hawks;

    /// <summary>Lowest allowed middle of an opening.</summary>
    private float MinCenter => FlightWorld.CeilingY + MinHangingHeight + _rules.GapSize / 2f;

    /// <summary>Highest allowed middle of an opening.</summary>
    private float MaxCenter => FlightWorld.GroundY - MinPillarHeight - _rules.GapSize / 2f;

    /// <summary>
    /// Largest change of height between two consecutive openings. It is the climb a bird can
    /// make in the time between them, with a safety factor, and never more than one opening.
    /// </summary>
    /// <param name="secondsBetweenGates">Time the birds need to go from one gate to the next.</param>
    public float MaxHeightChange(float secondsBetweenGates) =>
        MathF.Min(_rules.GapSize, _rules.SustainedClimbSpeed * secondsBetweenGates * 0.45f);

    /// <summary>Generates gates and their surroundings until <paramref name="x"/> is covered.</summary>
    /// <param name="x">X that must exist (usually a screen ahead of the leading bird).</param>
    public void EnsureGeneratedUntil(float x)
    {
        while (!_complete && _nextGateLeft < x)
        {
            GenerateNextGate();
        }
    }

    /// <summary>Forgets everything that is far behind <paramref name="x"/>.</summary>
    /// <param name="x">X of the rearmost bird still on screen.</param>
    public void ForgetBefore(float x)
    {
        _gates.RemoveAll(gate => gate.Right < x - 400f);
        _targets.RemoveAll(target => target.LaneRight < x - 500f);
        _crumbs.RemoveAll(crumb => crumb.Position.X < x - 400f);
        _hawks.RemoveAll(hawk => hawk.Position.X < x - 500f);
    }

    /// <summary>
    /// Adds one gate and fills the stretch after it (up to the next gate) with targets, maybe
    /// a crumb and maybe a hawk.
    /// </summary>
    private void GenerateNextGate()
    {
        var left = _nextGateLeft;
        if (left + _rules.GateWidth > FinishX - 250f)
        {
            // Last stretch: open ground with targets up to the finish line.
            PlaceTargets(left, FinishX + 300f);
            _complete = true;
            return;
        }

        var center = _nextCenter;
        _gates.Add(new Gate(left, _rules.GateWidth, center, _rules.GapSize, _random.Next(1000)));

        // Spacing varies a little (85% to 115%) so the rhythm is never mechanical.
        var nextLeft = left + _rules.GateSpacing * (0.85f + 0.3f * (float)_random.NextDouble());
        var seconds = (nextLeft - left) / _rules.SpeedAtDistance(left);
        var maxChange = _gates.Count == 1 ? MathF.Min(80f, MaxHeightChange(seconds)) : MaxHeightChange(seconds);
        var nextCenter = Math.Clamp(center + maxChange * (2f * (float)_random.NextDouble() - 1f), MinCenter, MaxCenter);

        var stretchLeft = left + _rules.GateWidth;
        PlaceTargets(stretchLeft, nextLeft);
        PlaceCrumb(stretchLeft, nextLeft, center, nextCenter);
        PlaceHawk(stretchLeft, nextLeft, center, nextCenter);

        _nextCenter = nextCenter;
        _nextGateLeft = nextLeft;
    }

    /// <summary>One or two targets on the ground between two X positions, each in its own lane.</summary>
    private void PlaceTargets(float left, float right)
    {
        // Two targets only when the stretch is wide enough, and not always.
        var lanes = right - left > 380f && _random.NextDouble() < 0.4 ? 2 : 1;
        var laneWidth = (right - left) / lanes;

        for (var lane = 0; lane < lanes; lane++)
        {
            var kind = PickTargetKind();
            var spec = TargetSpec.Of(kind);
            var laneLeft = left + lane * laneWidth + LaneMargin + spec.Width / 2f;
            var laneRight = left + (lane + 1) * laneWidth - LaneMargin - spec.Width / 2f;
            if (laneRight <= laneLeft)
            {
                continue;
            }

            var x = laneLeft + (laneRight - laneLeft) * (float)_random.NextDouble();
            var direction = _random.Next(2) == 0 ? -1f : 1f;
            var speed = spec.Speed * _rules.TargetSpeedScale * (0.7f + 0.6f * (float)_random.NextDouble());
            _targets.Add(new Target(_nextTargetId++, kind, x, laneLeft, laneRight, direction * speed, _random.Next(1000)));
        }
    }

    /// <summary>
    /// Maybe a crumb between two openings. It sits on or off the natural path: grabbing the
    /// off-path ones is a risk the player chooses to take.
    /// </summary>
    private void PlaceCrumb(float left, float right, float fromCenter, float toCenter)
    {
        if (_random.NextDouble() >= _rules.CrumbChance)
        {
            return;
        }

        var x = (left + right) / 2f + (float)(_random.NextDouble() - 0.5) * 120f;
        var path = (fromCenter + toCenter) / 2f;
        var offset = (float)(_random.NextDouble() * 2.0 - 1.0) * _rules.GapSize * 0.75f;
        var y = Math.Clamp(path + offset, FlightWorld.CeilingY + 40f, FlightWorld.GroundY - 140f);
        _crumbs.Add(new Crumb(new Vector2(x, y)));
    }

    /// <summary>
    /// Maybe a hawk. It is placed so it meets the birds a little before the middle of the
    /// stretch, leaving time to dodge and get back in line for the next gate: spawn X =
    /// meeting point + hawk speed × time the birds need to arrive there.
    /// </summary>
    private void PlaceHawk(float left, float right, float fromCenter, float toCenter)
    {
        if (_random.NextDouble() >= _rules.HawkChance)
        {
            return;
        }

        var meetX = left + (right - left) * 0.4f;
        var meetTime = _rules.TimeToReach(meetX - FlightWorld.StartX);
        var baseY = (fromCenter + toCenter) / 2f;
        var phase = (float)(_random.NextDouble() * Math.PI * 2.0);
        var hawk = new Hawk(meetX + _rules.HawkSpeed * meetTime, baseY, _rules.HawkSpeed, phase);
        hawk.MoveTo(0f);
        _hawks.Add(hawk);
    }

    /// <summary>Picks a target kind with the weights of the scenery; VIPs are always rare.</summary>
    private TargetKind PickTargetKind()
    {
        var (pedestrian, car, statue, vip) = _scenery switch
        {
            Scenery.Park => (5f, 1f, 3f, 0.4f),
            Scenery.Downtown => (4f, 4f, 1f, 0.6f),
            Scenery.Beach => (6f, 1f, 1.5f, 0.5f),
            Scenery.StormyNight => (4f, 4f, 1f, 0.4f),
            _ => (4f, 3f, 2f, 0.6f),
        };

        var roll = (float)_random.NextDouble() * (pedestrian + car + statue + vip);
        if (roll < pedestrian)
        {
            return TargetKind.Pedestrian;
        }

        roll -= pedestrian;
        if (roll < car)
        {
            return TargetKind.Car;
        }

        return roll - car < statue ? TargetKind.Statue : TargetKind.Vip;
    }
}
