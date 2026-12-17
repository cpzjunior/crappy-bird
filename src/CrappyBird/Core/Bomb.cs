using System;
using System.Collections.Generic;
using System.Numerics;

namespace CrappyBird.Core;

/// <summary>
/// A falling bomb. It leaves the bird with the bird's forward speed and loses it to air drag
/// while gravity pulls it down, so it lands behind the point where it was dropped: hitting a
/// target means dropping a little before flying over it.
/// </summary>
public sealed class Bomb
{
    /// <summary>Fastest a bomb falls.</summary>
    public const float MaxFallSpeed = 950f;

    /// <summary>Downward speed a bomb gets when it leaves the bird.</summary>
    public const float DropSpeed = 80f;

    /// <summary>Creates a bomb under a bird.</summary>
    /// <param name="ownerIndex">Index of the bird that dropped it.</param>
    /// <param name="position">Starting position.</param>
    /// <param name="velocity">Starting velocity.</param>
    public Bomb(int ownerIndex, Vector2 position, Vector2 velocity)
    {
        OwnerIndex = ownerIndex;
        Position = position;
        Velocity = velocity;
    }

    /// <summary>Index of the bird that dropped it.</summary>
    public int OwnerIndex { get; }

    /// <summary>Current position.</summary>
    public Vector2 Position { get; private set; }

    /// <summary>Current velocity.</summary>
    public Vector2 Velocity { get; private set; }

    /// <summary>Starting velocity of a bomb dropped by a bird: its forward speed, falling a little.</summary>
    /// <param name="bird">The bird dropping it.</param>
    public static Vector2 LaunchVelocity(Bird bird) =>
        new(bird.Velocity.X, MathF.Max(0f, bird.Velocity.Y * 0.25f) + DropSpeed);

    /// <summary>Starting position of a bomb dropped by a bird: just under its tail.</summary>
    /// <param name="bird">The bird dropping it.</param>
    public static Vector2 LaunchPosition(Bird bird) => bird.Position + new Vector2(-6f, bird.Radius * 0.6f);

    /// <summary>Moves the bomb by one step.</summary>
    /// <param name="rules">Flight rules (gravity and drag).</param>
    /// <param name="wind">Horizontal wind speed.</param>
    /// <param name="deltaSeconds">Step duration.</param>
    public void Update(FlightRules rules, float wind, float deltaSeconds)
    {
        var (position, velocity) = Step(Position, Velocity, rules, wind, deltaSeconds);
        Position = position;
        Velocity = velocity;
    }

    /// <summary>
    /// One step of bomb physics, shared by real bombs and by predictions, so a prediction is
    /// exactly what will happen. Drag pulls the horizontal speed toward the wind speed
    /// exponentially (<c>exp(-drag·dt)</c> keeps the result independent of the step size).
    /// </summary>
    /// <param name="position">Position before the step.</param>
    /// <param name="velocity">Velocity before the step.</param>
    /// <param name="rules">Flight rules.</param>
    /// <param name="wind">Horizontal wind speed.</param>
    /// <param name="deltaSeconds">Step duration.</param>
    public static (Vector2 Position, Vector2 Velocity) Step(Vector2 position, Vector2 velocity, FlightRules rules, float wind, float deltaSeconds)
    {
        var velocityX = wind + (velocity.X - wind) * MathF.Exp(-rules.BombDrag * deltaSeconds);
        var velocityY = MathF.Min(velocity.Y + rules.BombGravity * deltaSeconds, MaxFallSpeed);
        var newVelocity = new Vector2(velocityX, velocityY);
        return (position + newVelocity * deltaSeconds, newVelocity);
    }
}

/// <summary>Where and when a bomb would land.</summary>
/// <param name="X">X of the landing point.</param>
/// <param name="Seconds">Time of the fall.</param>
/// <param name="HitsGate">True if a gate would stop the bomb before the ground.</param>
public readonly record struct BombLanding(float X, float Seconds, bool HitsGate);

/// <summary>
/// Predicts the fall of a bomb by running the same physics ahead of time. Used by the CPU to
/// aim and by the aim guide that shows the player where a bomb would land.
/// </summary>
public static class BombPath
{
    /// <summary>Time step of the prediction: the same as the game's, so results match exactly.</summary>
    public const float StepSeconds = 1f / 60f;

    /// <summary>Simulates a bomb until it reaches the ground or a gate.</summary>
    /// <param name="position">Starting position.</param>
    /// <param name="velocity">Starting velocity.</param>
    /// <param name="rules">Flight rules.</param>
    /// <param name="wind">Horizontal wind speed, assumed constant during the fall.</param>
    /// <param name="gates">Gates that may stop the bomb, or null to ignore them.</param>
    public static BombLanding Predict(Vector2 position, Vector2 velocity, FlightRules rules, float wind, IReadOnlyList<Gate>? gates = null)
    {
        var seconds = 0f;

        // A bomb lands in well under 5 seconds even on the moon; the limit only guards the loop.
        while (position.Y < FlightWorld.GroundY && seconds < 5f)
        {
            (position, velocity) = Bomb.Step(position, velocity, rules, wind, StepSeconds);
            seconds += StepSeconds;

            if (gates is not null)
            {
                foreach (var gate in gates)
                {
                    if (gate.Contains(position))
                    {
                        return new BombLanding(position.X, seconds, true);
                    }
                }
            }
        }

        return new BombLanding(position.X, seconds, false);
    }

    /// <summary>Predicts the fall of a bomb dropped by a bird right now.</summary>
    /// <param name="bird">The bird.</param>
    /// <param name="rules">Flight rules.</param>
    /// <param name="wind">Horizontal wind speed.</param>
    /// <param name="gates">Gates that may stop the bomb, or null to ignore them.</param>
    public static BombLanding PredictDrop(Bird bird, FlightRules rules, float wind, IReadOnlyList<Gate>? gates = null) =>
        Predict(Bomb.LaunchPosition(bird), Bomb.LaunchVelocity(bird), rules, wind, gates);
}
