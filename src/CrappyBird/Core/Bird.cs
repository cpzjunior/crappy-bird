using System;
using System.Numerics;

namespace CrappyBird.Core;

/// <summary>
/// What a controller wants the bird to do in one step. Controllers only state intent; the
/// <see cref="Flight"/> decides what is possible (a bomb needs ammo and the cooldown, for example).
/// </summary>
/// <param name="Flap">True to flap the wings this step.</param>
/// <param name="Drop">True to drop a bomb this step.</param>
public readonly record struct BirdCommand(bool Flap, bool Drop)
{
    /// <summary>Do nothing: the bird glides and falls.</summary>
    public static BirdCommand None => default;
}

/// <summary>
/// Position and velocity of a bird, and its movement rules. The bird always flies forward at
/// the flight's speed; the player only controls the vertical axis, with flaps.
/// </summary>
public sealed class Bird
{
    /// <summary>Creates a bird at the start position.</summary>
    /// <param name="radius">Collision radius.</param>
    /// <param name="startY">Altitude where this bird waits for the start.</param>
    public Bird(float radius, float startY = FlightWorld.StartY)
    {
        Radius = radius;
        StartY = startY;
        Position = new Vector2(FlightWorld.StartX, startY);
    }

    /// <summary>Altitude where this bird waits during the countdown.</summary>
    public float StartY { get; }

    /// <summary>Center of the bird, in world units.</summary>
    public Vector2 Position { get; internal set; }

    /// <summary>Velocity in units per second (X = forward speed, Y positive = falling).</summary>
    public Vector2 Velocity { get; internal set; }

    /// <summary>Collision radius.</summary>
    public float Radius { get; }

    /// <summary>Seconds since the last flap, used by the wing animation.</summary>
    public float SinceFlap { get; private set; } = 10f;

    /// <summary>
    /// Tilt for drawing, in radians: nose up after a flap, nose down when falling fast.
    /// It is derived from the velocity, so it never needs its own state.
    /// </summary>
    public float Tilt => Math.Clamp(Velocity.Y / 900f, -0.45f, 1.1f);

    /// <summary>
    /// Advances the bird by one step with semi-implicit Euler integration: first the velocity
    /// changes (flap, gravity, gust), then the position moves with the new velocity.
    /// </summary>
    /// <param name="rules">Flight rules.</param>
    /// <param name="forwardSpeed">Current forward speed of the flight.</param>
    /// <param name="flap">True to flap in this step.</param>
    /// <param name="gust">Vertical acceleration of the wind (positive pushes down).</param>
    /// <param name="deltaSeconds">Step duration.</param>
    public void Step(FlightRules rules, float forwardSpeed, bool flap, float gust, float deltaSeconds)
    {
        var velocityY = Velocity.Y;
        SinceFlap += deltaSeconds;

        if (flap)
        {
            // A flap replaces the vertical speed instead of adding to it: every flap feels
            // the same whether the bird was rising or falling, which makes timing learnable.
            velocityY = -rules.FlapSpeed;
            SinceFlap = 0f;
        }

        velocityY = MathF.Min(velocityY + (rules.Gravity + gust) * deltaSeconds, rules.MaxFallSpeed);
        Velocity = new Vector2(forwardSpeed, velocityY);
        Position += Velocity * deltaSeconds;

        // The ceiling is soft: it stops the bird instead of killing it.
        var top = FlightWorld.CeilingY + Radius;
        if (Position.Y < top)
        {
            Position = new Vector2(Position.X, top);
            Velocity = new Vector2(Velocity.X, MathF.Max(0f, Velocity.Y));
        }
    }

    /// <summary>
    /// After a crash the bird stops going forward and tumbles to the ground; this only
    /// animates the fall, the flyer no longer scores.
    /// </summary>
    /// <param name="rules">Flight rules.</param>
    /// <param name="deltaSeconds">Step duration.</param>
    public void Tumble(FlightRules rules, float deltaSeconds)
    {
        var velocityY = MathF.Min(Velocity.Y + rules.Gravity * deltaSeconds, rules.MaxFallSpeed);
        Velocity = new Vector2(0f, velocityY);
        var y = MathF.Min(Position.Y + velocityY * deltaSeconds, FlightWorld.GroundY - Radius * 0.5f);
        Position = new Vector2(Position.X, y);
    }

    /// <summary>
    /// After the finish line the bird keeps gliding forward on its own while its vertical
    /// speed fades away: a victory lap that needs no input.
    /// </summary>
    /// <param name="forwardSpeed">Current forward speed of the flight.</param>
    /// <param name="deltaSeconds">Step duration.</param>
    public void Cruise(float forwardSpeed, float deltaSeconds)
    {
        var velocityY = Velocity.Y * MathF.Exp(-4f * deltaSeconds);
        Velocity = new Vector2(forwardSpeed, velocityY);
        Position += Velocity * deltaSeconds;
    }

    /// <summary>Holds the bird still in the air, bobbing gently, during the countdown.</summary>
    /// <param name="time">Seconds since the countdown started.</param>
    public void Hover(float time)
    {
        Position = new Vector2(FlightWorld.StartX, StartY + MathF.Sin(time * 4f) * 8f);
        Velocity = Vector2.Zero;
    }
}
