using System;
using System.Collections.Generic;
using System.Linq;

namespace CrappyBird.Core.Controllers;

/// <summary>
/// A CPU pigeon. Every <see cref="CpuProfile.ReactionTime"/> seconds it plans an altitude to
/// fly at (the next opening, a crumb, away from a hawk); every step it flaps when physics says
/// it would fall below that altitude, and drops a bomb when a prediction says it would land on
/// a target. Mistakes come from the profile: noisy altitudes, slow plans and imperfect aim.
/// </summary>
public sealed class CpuController : IBirdController
{
    /// <summary>
    /// How far ahead (in seconds) the flap decision looks: one step, because a flap decided
    /// now only takes effect in the next step.
    /// </summary>
    private const float FlapLookahead = 1f / 60f;

    /// <summary>Distance at which a gate starts to dominate the plan, so noise cannot push the bird into it.</summary>
    private const float GateFocusDistance = 260f;

    /// <summary>How far ahead hawks are taken into account.</summary>
    private const float HawkLookahead = 480f;

    private readonly CpuProfile _profile;
    private readonly Random _random;
    private readonly Dictionary<int, AimDecision> _aimDecisions = new();
    private readonly HashSet<Crumb> _decidedCrumbs = new();
    private Crumb? _crumbGoal;
    private float _planTimer;
    private float _desiredY = FlightWorld.StartY;
    private bool _altitudeKnown;

    /// <summary>Whether the CPU tries a target and how wrong its estimate of the landing point is.</summary>
    private readonly record struct AimDecision(bool Attempt, float Offset);

    /// <summary>Creates a CPU pigeon.</summary>
    /// <param name="profile">How it flies and aims.</param>
    /// <param name="random">Source of its mistakes (seeded in tests and simulations).</param>
    public CpuController(CpuProfile profile, Random random)
    {
        _profile = profile;
        _random = random;
    }

    /// <summary>Altitude the CPU is currently aiming for (useful for debugging and tests).</summary>
    public float DesiredY => _desiredY;

    /// <inheritdoc />
    public BirdCommand GetCommand(IFlightView flight, int flyerIndex, float deltaSeconds)
    {
        var me = flight.Flyers[flyerIndex];
        if (flight.Phase != FlightPhase.Flying || !me.IsFlying)
        {
            return BirdCommand.None;
        }

        if (!_altitudeKnown)
        {
            // Start from where this bird really is, not from the player's start altitude.
            _desiredY = me.Bird.StartY;
            _altitudeKnown = true;
        }

        _planTimer -= deltaSeconds;
        if (_planTimer <= 0f)
        {
            // A little jitter keeps two identical CPUs from acting in lockstep.
            _planTimer = _profile.ReactionTime * (0.8f + 0.4f * (float)_random.NextDouble());
            Plan(flight, me);
        }

        return new BirdCommand(ShouldFlap(flight, me), ShouldDrop(flight, me));
    }

    /// <summary>Chooses the altitude to fly at until the next plan.</summary>
    private void Plan(IFlightView flight, Flyer me)
    {
        var bird = me.Bird;
        var x = bird.Position.X;
        var gate = flight.Gates.FirstOrDefault(g => g.Right + bird.Radius > x);
        var desired = _desiredY;
        var lowest = FlightWorld.CeilingY + bird.Radius + 10f;
        var highest = FlightWorld.GroundY - bird.Radius - 40f;

        if (gate is not null)
        {
            var (top, bottom) = SafeBand(gate, bird.Radius, flight.Rules);
            var lane = gate.GapCenter + _profile.LowFlying * (gate.GapSize / 2f - bird.Radius);
            desired = Math.Clamp(lane, top, bottom) + Gaussian() * _profile.FlightNoise;

            var crumb = PickCrumb(flight, x, gate);
            if (crumb is not null)
            {
                desired = crumb.Position.Y;
            }

            // Close to a gate, the opening wins over everything else: the altitude (and any
            // dodge) must stay inside it.
            if (gate.Left - x < GateFocusDistance)
            {
                lowest = top;
                highest = bottom;
            }
        }

        desired = Math.Clamp(desired, lowest, highest);
        _desiredY = AvoidHawks(flight, bird, desired, lowest, highest);
    }

    /// <summary>
    /// The part of an opening the CPU considers safe for its planned altitude. The bird bobs
    /// half a flap above and below the plan, so that room is reserved first; the profile's
    /// safety margin takes a share of what is left.
    /// </summary>
    private (float Top, float Bottom) SafeBand(Gate gate, float radius, FlightRules rules)
    {
        var bob = rules.FlapSpeed * rules.FlapSpeed / (2f * rules.Gravity) / 2f;
        var room = MathF.Max(0f, gate.GapSize / 2f - radius - bob);
        var margin = Math.Clamp(_profile.SafetyMargin, 0f, 0.9f) * room;
        return (gate.GapCenter - room + margin, gate.GapCenter + room - margin);
    }

    /// <summary>
    /// Decides (once per crumb, by its hunger) whether to chase a crumb that floats before the
    /// next gate, and keeps chasing it until it is eaten or passed.
    /// </summary>
    private Crumb? PickCrumb(IFlightView flight, float x, Gate gate)
    {
        if (_crumbGoal is { } goal && !goal.IsEaten && goal.Position.X > x && flight.Crumbs.Contains(goal))
        {
            return goal;
        }

        _crumbGoal = null;
        foreach (var crumb in flight.Crumbs)
        {
            if (crumb.IsEaten || crumb.Position.X <= x || crumb.Position.X > gate.Left - 40f || _decidedCrumbs.Contains(crumb))
            {
                continue;
            }

            _decidedCrumbs.Add(crumb);
            if (_random.NextDouble() < _profile.CrumbHunger)
            {
                _crumbGoal = crumb;
                return crumb;
            }
        }

        return null;
    }

    /// <summary>
    /// Moves the planned altitude above or below any hawk that will cross the bird's path soon.
    /// The meeting time is the distance divided by the closing speed (both fly toward each
    /// other). The bird passes on the side it is already on, unless that side is too tight.
    /// </summary>
    private static float AvoidHawks(IFlightView flight, Bird bird, float desired, float lowest, float highest)
    {
        var clearance = Hawk.Radius + bird.Radius + 60f;
        foreach (var hawk in flight.Hawks)
        {
            var dx = hawk.Position.X - bird.Position.X;
            if (dx <= -Hawk.Radius || dx > HawkLookahead)
            {
                continue;
            }

            var meetTime = MathF.Max(0f, dx) / (flight.Speed + hawk.Speed);
            var hawkY = hawk.PositionAt(flight.Time + meetTime).Y;
            var birdY = bird.Position.Y;

            // The way from here to the planned altitude must not cross the hawk either.
            var pathTop = MathF.Min(birdY, desired) - clearance;
            var pathBottom = MathF.Max(birdY, desired) + clearance;
            if (hawkY <= pathTop || hawkY >= pathBottom)
            {
                continue;
            }

            var above = Math.Clamp(hawkY - clearance, lowest, highest);
            var below = Math.Clamp(hawkY + clearance, lowest, highest);
            var gapAbove = hawkY - above;
            var gapBelow = below - hawkY;

            // Stay on the side the bird is already on, unless that side is too tight and there
            // is still time to go around the other way.
            var preferAbove = birdY < hawkY;
            if (meetTime < 0.6f)
            {
                // Too late to change sides: crossing the hawk's path now would be worse.
            }
            else if (preferAbove && gapAbove < clearance * 0.6f && gapBelow > gapAbove)
            {
                preferAbove = false;
            }
            else if (!preferAbove && gapBelow < clearance * 0.6f && gapAbove > gapBelow)
            {
                preferAbove = true;
            }

            desired = preferAbove ? above : below;
        }

        return desired;
    }

    /// <summary>
    /// Flaps if, without flapping, the bird would sink below the planned altitude a moment from
    /// now (<c>y + v·t + g·t²/2</c>). A flap lifts the bird by <c>v²/(2g)</c> before it falls
    /// again, so flapping half of that below the plan makes the bird bob around the plan
    /// instead of above it.
    /// </summary>
    private bool ShouldFlap(IFlightView flight, Flyer me)
    {
        var bird = me.Bird;
        var rules = flight.Rules;
        if (bird.Velocity.Y < 0f)
        {
            return false;
        }

        const float t = FlapLookahead;
        var predicted = bird.Position.Y + bird.Velocity.Y * t + 0.5f * rules.Gravity * t * t;
        var flapHeight = rules.FlapSpeed * rules.FlapSpeed / (2f * rules.Gravity);
        return predicted > _desiredY + flapHeight / 2f;
    }

    /// <summary>
    /// Drops a bomb when the predicted landing point (with this CPU's estimate error) falls on
    /// a target, taking into account where the target will have walked by then.
    /// </summary>
    private bool ShouldDrop(IFlightView flight, Flyer me)
    {
        var rules = flight.Rules;
        if (me.DropCooldown > 0f || (!rules.UnlimitedAmmo && me.Ammo <= 0))
        {
            return false;
        }

        var landing = BombPath.PredictDrop(me.Bird, rules, flight.WindSpeed, flight.Gates);
        if (landing.HitsGate)
        {
            return false;
        }

        foreach (var target in flight.Targets)
        {
            if (target.IsSplatted || MathF.Abs(target.X - landing.X) > 320f)
            {
                continue;
            }

            if (!_aimDecisions.TryGetValue(target.Id, out var decision))
            {
                decision = new AimDecision(_random.NextDouble() < _profile.BombEagerness, Gaussian() * _profile.AimError);
                _aimDecisions[target.Id] = decision;
            }

            if (!decision.Attempt)
            {
                continue;
            }

            var futureX = Math.Clamp(target.X + target.VelocityX * landing.Seconds, target.LaneLeft, target.LaneRight);
            var error = landing.X + decision.Offset - futureX;
            if (MathF.Abs(error) <= target.Width / 2f * _profile.AimWindow)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>A normally distributed random number (mean 0, deviation 1), by the Box-Muller method.</summary>
    private float Gaussian()
    {
        var u1 = 1.0 - _random.NextDouble();
        var u2 = _random.NextDouble();
        return (float)(Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2));
    }
}
