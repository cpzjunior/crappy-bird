using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using CrappyBird.Core.Events;

namespace CrappyBird.Core;

/// <summary>Stage of a flight.</summary>
public enum FlightPhase
{
    /// <summary>3, 2, 1... the birds hover in place.</summary>
    Countdown,

    /// <summary>At least one bird is flying (or a bomb is still falling).</summary>
    Flying,

    /// <summary>Every bird crashed or finished: results are final.</summary>
    Over,
}

/// <summary>
/// Read-only view of a flight, given to controllers. A CPU can look at everything, but only
/// <see cref="Flight"/> itself can change anything.
/// </summary>
public interface IFlightView
{
    /// <summary>Rules of the flight.</summary>
    FlightRules Rules { get; }

    /// <summary>Current stage.</summary>
    FlightPhase Phase { get; }

    /// <summary>Seconds since the birds started flying.</summary>
    float Time { get; }

    /// <summary>Current forward speed.</summary>
    float Speed { get; }

    /// <summary>Current horizontal wind speed.</summary>
    float WindSpeed { get; }

    /// <summary>X of the finish line (infinity in an endless flight).</summary>
    float FinishX { get; }

    /// <summary>Gates near the birds.</summary>
    IReadOnlyList<Gate> Gates { get; }

    /// <summary>Targets near the birds.</summary>
    IReadOnlyList<Target> Targets { get; }

    /// <summary>Crumbs near the birds.</summary>
    IReadOnlyList<Crumb> Crumbs { get; }

    /// <summary>Hawks near the birds.</summary>
    IReadOnlyList<Hawk> Hawks { get; }

    /// <summary>Every competitor (0 = player).</summary>
    IReadOnlyList<Flyer> Flyers { get; }

    /// <summary>Bombs still falling.</summary>
    IReadOnlyList<Bomb> Bombs { get; }
}

/// <summary>
/// The simulation of one flight: a solo free flight or a duel against a rival. Each step it
/// receives one <see cref="BirdCommand"/> per bird, moves everything, resolves collisions and
/// publishes what happened as events. It knows nothing about input, drawing or sound.
/// </summary>
public sealed class Flight : IFlightView
{
    /// <summary>Length of the countdown before the start.</summary>
    public const float CountdownSeconds = 3f;

    /// <summary>
    /// Fraction of a hawk's radius that counts for collisions. Slightly forgiving: a feather
    /// touching a wing tip should not end a run.
    /// </summary>
    private const float HawkHitFactor = 0.8f;

    private readonly IEventBus _events;
    private readonly Course _course;
    private readonly List<Flyer> _flyers = new();
    private readonly List<Bomb> _bombs = new();

    /// <summary>Creates a flight; it starts with the countdown.</summary>
    /// <param name="rules">Rules of the flight.</param>
    /// <param name="scenery">Where it happens (decides the targets).</param>
    /// <param name="seed">Seed of the course: the same seed always builds the same course.</param>
    /// <param name="flyerCount">1 for a solo flight, 2 for a duel.</param>
    /// <param name="events">Where to publish what happens.</param>
    public Flight(FlightRules rules, Scenery scenery, int seed, int flyerCount, IEventBus events)
    {
        if (flyerCount is < 1 or > 2)
        {
            throw new ArgumentOutOfRangeException(nameof(flyerCount), flyerCount, "A flight has one or two birds.");
        }

        Rules = rules;
        Scenery = scenery;
        _events = events;
        _course = new Course(rules, scenery, seed);
        for (var i = 0; i < flyerCount; i++)
        {
            _flyers.Add(new Flyer(i, rules));
        }

        Speed = rules.SpeedAtTime(0f);
        _course.EnsureGeneratedUntil(FlightWorld.StartX + 2000f);
    }

    /// <inheritdoc />
    public FlightRules Rules { get; }

    /// <summary>Where the flight happens.</summary>
    public Scenery Scenery { get; }

    /// <inheritdoc />
    public FlightPhase Phase { get; private set; } = FlightPhase.Countdown;

    /// <summary>Seconds spent in the current phase.</summary>
    public float PhaseElapsed { get; private set; }

    /// <inheritdoc />
    public float Time { get; private set; }

    /// <inheritdoc />
    public float Speed { get; private set; }

    /// <inheritdoc />
    public float WindSpeed { get; private set; }

    /// <inheritdoc />
    public float FinishX => _course.FinishX;

    /// <summary>Seed of the course.</summary>
    public int Seed => _course.Seed;

    /// <inheritdoc />
    public IReadOnlyList<Gate> Gates => _course.Gates;

    /// <inheritdoc />
    public IReadOnlyList<Target> Targets => _course.Targets;

    /// <inheritdoc />
    public IReadOnlyList<Crumb> Crumbs => _course.Crumbs;

    /// <inheritdoc />
    public IReadOnlyList<Hawk> Hawks => _course.Hawks;

    /// <inheritdoc />
    public IReadOnlyList<Flyer> Flyers => _flyers;

    /// <inheritdoc />
    public IReadOnlyList<Bomb> Bombs => _bombs;

    /// <summary>The player's flyer.</summary>
    public Flyer Player => _flyers[0];

    /// <summary>The final results, once the phase is <see cref="FlightPhase.Over"/>.</summary>
    public FlightOver? Result { get; private set; }

    /// <summary>Advances the flight by one step.</summary>
    /// <param name="deltaSeconds">Step duration (the game uses a fixed 1/60 s).</param>
    /// <param name="commands">One command per flyer, in flyer order.</param>
    public void Update(float deltaSeconds, IReadOnlyList<BirdCommand> commands)
    {
        PhaseElapsed += deltaSeconds;

        switch (Phase)
        {
            case FlightPhase.Countdown:
                foreach (var flyer in _flyers)
                {
                    flyer.Bird.Hover(PhaseElapsed);
                }

                if (PhaseElapsed >= CountdownSeconds)
                {
                    SetPhase(FlightPhase.Flying);
                    _events.Publish(new FlightStarted());
                }

                break;

            case FlightPhase.Flying:
                Fly(deltaSeconds, commands);
                break;
        }
    }

    /// <summary>
    /// Debug only: ends the flight at once with the given result, through the normal events,
    /// so everything after it (career, coins) behaves as after a real flight.
    /// </summary>
    /// <param name="playerWins">True to make the player win (or finish, in a solo flight).</param>
    public void ForceEnd(bool playerWins)
    {
        if (Phase == FlightPhase.Over)
        {
            return;
        }

        if (Phase == FlightPhase.Countdown)
        {
            SetPhase(FlightPhase.Flying);
            _events.Publish(new FlightStarted());
        }

        var winner = playerWins ? Player : _flyers[^1];
        foreach (var flyer in _flyers.Where(f => f.IsFlying))
        {
            if (flyer == winner && (playerWins || _flyers.Count > 1))
            {
                flyer.Status = FlyerStatus.Finished;
                _events.Publish(new BirdFinished(flyer.Index));
            }
            else
            {
                CrashFlyer(flyer, CrashCause.Gate);
            }
        }

        // Make sure the chosen winner also has the higher score.
        foreach (var other in _flyers.Where(f => f != winner))
        {
            if (other.Score >= winner.Score)
            {
                winner.BombPoints += other.Score - winner.Score + 1;
            }
        }

        _bombs.Clear();
        Finish();
    }

    /// <summary>One step of the actual flight.</summary>
    private void Fly(float dt, IReadOnlyList<BirdCommand> commands)
    {
        Time += dt;
        Speed = Rules.SpeedAtTime(Time);
        WindSpeed = Wind.SpeedAt(Rules.WindStrength, Time);
        var gust = Wind.GustAt(Rules.WindStrength, Time);

        foreach (var hawk in _course.Hawks)
        {
            hawk.MoveTo(Time);
        }

        foreach (var target in _course.Targets)
        {
            target.Update(dt);
        }

        for (var i = 0; i < _flyers.Count; i++)
        {
            var command = i < commands.Count ? commands[i] : BirdCommand.None;
            UpdateFlyer(_flyers[i], command, gust, dt);
        }

        UpdateBombs(dt);

        var front = _flyers.Max(f => f.Bird.Position.X);
        var back = _flyers.Min(f => f.Bird.Position.X);
        _course.EnsureGeneratedUntil(front + 1800f);
        _course.ForgetBefore(back);

        // The flight ends when nobody flies and the last bomb has landed.
        if (_flyers.All(f => !f.IsFlying) && _bombs.Count == 0)
        {
            Finish();
        }
    }

    /// <summary>Moves one bird, then checks what it touched.</summary>
    private void UpdateFlyer(Flyer flyer, BirdCommand command, float gust, float dt)
    {
        var bird = flyer.Bird;
        switch (flyer.Status)
        {
            case FlyerStatus.Crashed:
                bird.Tumble(Rules, dt);
                return;
            case FlyerStatus.Finished:
                bird.Cruise(Speed, dt);
                return;
        }

        if (command.Flap)
        {
            _events.Publish(new BirdFlapped(flyer.Index));
        }

        bird.Step(Rules, Speed, command.Flap, gust, dt);

        flyer.DropCooldown = MathF.Max(0f, flyer.DropCooldown - dt);
        if (command.Drop)
        {
            TryDrop(flyer);
        }

        CheckCollisions(flyer);
        if (!flyer.IsFlying)
        {
            return;
        }

        EatCrumbs(flyer);

        if (bird.Position.X >= FinishX)
        {
            flyer.Status = FlyerStatus.Finished;
            _events.Publish(new BirdFinished(flyer.Index));
        }
    }

    /// <summary>Drops a bomb if the belly and the cooldown allow it.</summary>
    private void TryDrop(Flyer flyer)
    {
        if (flyer.DropCooldown > 0f)
        {
            return;
        }

        if (!Rules.UnlimitedAmmo && flyer.Ammo <= 0)
        {
            _events.Publish(new BellyEmpty(flyer.Index));
            flyer.DropCooldown = Rules.DropCooldown;
            return;
        }

        if (!Rules.UnlimitedAmmo)
        {
            flyer.Ammo--;
        }

        flyer.DropCooldown = Rules.DropCooldown;
        flyer.BombsDropped++;
        _bombs.Add(new Bomb(flyer.Index, Bomb.LaunchPosition(flyer.Bird), Bomb.LaunchVelocity(flyer.Bird)));
        _events.Publish(new BombDropped(flyer.Index, Rules.UnlimitedAmmo ? -1 : flyer.Ammo));
    }

    /// <summary>Ground, gates and hawks end the flight of a bird.</summary>
    private void CheckCollisions(Flyer flyer)
    {
        var bird = flyer.Bird;
        if (bird.Position.Y + bird.Radius >= FlightWorld.GroundY)
        {
            CrashFlyer(flyer, CrashCause.Ground);
            return;
        }

        foreach (var gate in _course.Gates)
        {
            // Only gates around the bird can touch it; the list is ordered, so stop after them.
            if (gate.Left > bird.Position.X + bird.Radius)
            {
                break;
            }

            if (gate.Hits(bird.Position, bird.Radius))
            {
                CrashFlyer(flyer, CrashCause.Gate);
                return;
            }
        }

        foreach (var hawk in _course.Hawks)
        {
            var reach = bird.Radius + Hawk.Radius * HawkHitFactor;
            if (Vector2.DistanceSquared(hawk.Position, bird.Position) < reach * reach)
            {
                CrashFlyer(flyer, CrashCause.Hawk);
                return;
            }
        }
    }

    /// <summary>A crumb adds points and, if there is room, one bomb to the belly.</summary>
    private void EatCrumbs(Flyer flyer)
    {
        var bird = flyer.Bird;
        foreach (var crumb in _course.Crumbs)
        {
            var reach = bird.Radius + Crumb.Radius;
            if (crumb.IsEaten || Vector2.DistanceSquared(crumb.Position, bird.Position) >= reach * reach)
            {
                continue;
            }

            crumb.Eat();
            flyer.CrumbsEaten++;
            flyer.CrumbPoints += Scoring.CrumbPoints;
            if (!Rules.UnlimitedAmmo)
            {
                flyer.Ammo = Math.Min(Rules.AmmoCapacity, flyer.Ammo + 1);
            }

            _events.Publish(new CrumbEaten(flyer.Index, crumb.Position));
        }
    }

    /// <summary>
    /// Moves every bomb and resolves where it lands: on a target (hit), on a gate or on the
    /// ground (miss). Bombs already falling still count after their bird crashes.
    /// </summary>
    private void UpdateBombs(float dt)
    {
        for (var i = _bombs.Count - 1; i >= 0; i--)
        {
            var bomb = _bombs[i];
            bomb.Update(Rules, WindSpeed, dt);
            var flyer = _flyers[bomb.OwnerIndex];

            var target = _course.Targets.FirstOrDefault(t => !t.IsSplatted && t.Contains(bomb.Position));
            if (target is not null)
            {
                ScoreHit(flyer, target, bomb.Position);
                _bombs.RemoveAt(i);
                continue;
            }

            var onGate = _course.Gates.Any(gate => gate.Contains(bomb.Position));
            if (onGate || bomb.Position.Y >= FlightWorld.GroundY)
            {
                var lost = flyer.Combo;
                flyer.Combo = 0;
                var position = onGate ? bomb.Position : new Vector2(bomb.Position.X, FlightWorld.GroundY);
                _events.Publish(new BombMissed(flyer.Index, position, onGate, lost));
                _bombs.RemoveAt(i);
            }
        }
    }

    /// <summary>Grades a hit, applies the combo and adds the points.</summary>
    private void ScoreHit(Flyer flyer, Target target, Vector2 position)
    {
        var grade = Scoring.Grade(position.X, target.X, target.Width);
        var multiplier = Scoring.ComboMultiplier(flyer.Combo);
        var points = Scoring.HitPoints(target.Kind, grade, flyer.Combo);

        target.Splat(flyer.Index);
        flyer.Combo++;
        flyer.BestCombo = Math.Max(flyer.BestCombo, flyer.Combo);
        flyer.Hits++;
        flyer.BombPoints += points;
        if (grade == BombGrade.Perfect)
        {
            flyer.Perfects++;
        }

        _events.Publish(new TargetHit(flyer.Index, target.Kind, grade, points, multiplier, position));
    }

    /// <summary>Takes a bird out of the flight.</summary>
    private void CrashFlyer(Flyer flyer, CrashCause cause)
    {
        flyer.Status = FlyerStatus.Crashed;
        flyer.Crash = cause;
        _events.Publish(new BirdCrashed(flyer.Index, cause, flyer.Bird.Position));
    }

    /// <summary>Freezes the results and publishes them.</summary>
    private void Finish()
    {
        if (Phase == FlightPhase.Over)
        {
            return;
        }

        SetPhase(FlightPhase.Over);
        var results = _flyers.Select(f => f.ToResult()).ToArray();
        Result = new FlightOver(results, _flyers.Count > 1 ? WinnerIndex(results) : null);
        _events.Publish(Result);
    }

    /// <summary>
    /// The duel winner: the higher score; on a tie, the longer distance; on a perfect tie,
    /// the player (the home crowd decides).
    /// </summary>
    /// <param name="results">Results by flyer index.</param>
    public static int WinnerIndex(IReadOnlyList<FlyerResult> results)
    {
        var best = 0;
        for (var i = 1; i < results.Count; i++)
        {
            var challenger = results[i];
            var leader = results[best];
            if (challenger.Score > leader.Score
                || (challenger.Score == leader.Score && challenger.Meters > leader.Meters))
            {
                best = i;
            }
        }

        return best;
    }

    /// <summary>Changes the phase and restarts its clock.</summary>
    private void SetPhase(FlightPhase phase)
    {
        Phase = phase;
        PhaseElapsed = 0f;
    }
}
