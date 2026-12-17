using System;
using System.Numerics;

namespace CrappyBird.Core;

/// <summary>
/// A pair of obstacles with an opening between them: a pillar standing on the ground (a
/// building, a tree, a lighthouse...) and a block hanging from above (a crane, a branch, a
/// cloud...). The bird must fly through the opening.
/// </summary>
public sealed class Gate
{
    /// <summary>Creates a gate.</summary>
    /// <param name="left">X of the left edge.</param>
    /// <param name="width">Width of both pillars.</param>
    /// <param name="gapCenter">Y of the middle of the opening.</param>
    /// <param name="gapSize">Height of the opening.</param>
    /// <param name="variant">Random number that picks a drawing variation (never affects physics).</param>
    public Gate(float left, float width, float gapCenter, float gapSize, int variant)
    {
        Left = left;
        Width = width;
        GapCenter = gapCenter;
        GapSize = gapSize;
        Variant = variant;
    }

    /// <summary>X of the left edge.</summary>
    public float Left { get; }

    /// <summary>Width of both pillars.</summary>
    public float Width { get; }

    /// <summary>X of the right edge.</summary>
    public float Right => Left + Width;

    /// <summary>Y of the middle of the opening.</summary>
    public float GapCenter { get; }

    /// <summary>Height of the opening.</summary>
    public float GapSize { get; }

    /// <summary>Bottom of the hanging block (top of the opening).</summary>
    public float GapTop => GapCenter - GapSize / 2f;

    /// <summary>Top of the standing pillar (bottom of the opening).</summary>
    public float GapBottom => GapCenter + GapSize / 2f;

    /// <summary>Drawing variation (window pattern, tree shape...).</summary>
    public int Variant { get; }

    /// <summary>
    /// True if a circle touches either pillar. Circle-rectangle test: clamp the center to the
    /// rectangle and compare the distance to that closest point with the radius.
    /// </summary>
    /// <param name="center">Center of the circle.</param>
    /// <param name="radius">Radius of the circle.</param>
    public bool Hits(Vector2 center, float radius) =>
        CircleHitsRect(center, radius, Left, FlightWorld.CeilingY - 1000f, Right, GapTop)
        || CircleHitsRect(center, radius, Left, GapBottom, Right, FlightWorld.GroundY);

    /// <summary>True if a point is inside the standing or the hanging pillar.</summary>
    /// <param name="point">Point to test.</param>
    public bool Contains(Vector2 point) =>
        point.X >= Left && point.X <= Right && (point.Y <= GapTop || point.Y >= GapBottom);

    /// <summary>Circle against axis-aligned rectangle.</summary>
    private static bool CircleHitsRect(Vector2 center, float radius, float left, float top, float right, float bottom)
    {
        var closestX = Math.Clamp(center.X, left, right);
        var closestY = Math.Clamp(center.Y, top, bottom);
        var dx = center.X - closestX;
        var dy = center.Y - closestY;
        return dx * dx + dy * dy < radius * radius;
    }
}

/// <summary>What walks (or stands) below and can be bombed.</summary>
public enum TargetKind
{
    /// <summary>A person walking: small and moving, worth a lot.</summary>
    Pedestrian,

    /// <summary>A car: wide and fast.</summary>
    Car,

    /// <summary>A statue: big and still, easy but cheap.</summary>
    Statue,

    /// <summary>A rare VIP in fancy clothes, worth the most.</summary>
    Vip,
}

/// <summary>Size, speed and value of each kind of target.</summary>
/// <param name="Width">Width of the hit box.</param>
/// <param name="Height">Height of the hit box, from the ground up.</param>
/// <param name="Speed">Walking or driving speed (before the rules' scale).</param>
/// <param name="Points">Base points of a hit.</param>
public readonly record struct TargetSpec(float Width, float Height, float Speed, int Points)
{
    /// <summary>Returns the data of a target kind.</summary>
    /// <param name="kind">Which kind.</param>
    public static TargetSpec Of(TargetKind kind) => kind switch
    {
        TargetKind.Pedestrian => new(30f, 58f, 45f, 25),
        TargetKind.Car => new(100f, 42f, 95f, 15),
        TargetKind.Statue => new(64f, 112f, 0f, 10),
        TargetKind.Vip => new(32f, 62f, 35f, 60),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown target kind."),
    };
}

/// <summary>Something on the ground that can be bombed. It walks back and forth inside its lane.</summary>
public sealed class Target
{
    /// <summary>Creates a target.</summary>
    /// <param name="id">Unique number inside the course (the CPU uses it to remember decisions).</param>
    /// <param name="kind">What it is.</param>
    /// <param name="x">Starting X of its center.</param>
    /// <param name="laneLeft">Leftmost X its center may reach.</param>
    /// <param name="laneRight">Rightmost X its center may reach.</param>
    /// <param name="velocityX">Starting horizontal speed (sign = direction).</param>
    /// <param name="variant">Random number that picks a drawing variation.</param>
    public Target(int id, TargetKind kind, float x, float laneLeft, float laneRight, float velocityX, int variant)
    {
        Id = id;
        Kind = kind;
        X = x;
        LaneLeft = laneLeft;
        LaneRight = laneRight;
        VelocityX = velocityX;
        Variant = variant;
        var spec = TargetSpec.Of(kind);
        Width = spec.Width;
        Height = spec.Height;
    }

    /// <summary>Unique number inside the course.</summary>
    public int Id { get; }

    /// <summary>What it is.</summary>
    public TargetKind Kind { get; }

    /// <summary>X of the center.</summary>
    public float X { get; private set; }

    /// <summary>Leftmost X of the center.</summary>
    public float LaneLeft { get; }

    /// <summary>Rightmost X of the center.</summary>
    public float LaneRight { get; }

    /// <summary>Horizontal speed (negative = walking left).</summary>
    public float VelocityX { get; private set; }

    /// <summary>Width of the hit box.</summary>
    public float Width { get; }

    /// <summary>Height of the hit box.</summary>
    public float Height { get; }

    /// <summary>Y of the top of the hit box.</summary>
    public float Top => FlightWorld.GroundY - Height;

    /// <summary>Drawing variation (clothes color, car model...).</summary>
    public int Variant { get; }

    /// <summary>Index of the bird that hit it, or null while clean.</summary>
    public int? SplattedBy { get; private set; }

    /// <summary>True once hit: a target can only be hit once.</summary>
    public bool IsSplatted => SplattedBy is not null;

    /// <summary>Seconds since it was hit (drives the "shocked" animation).</summary>
    public float SinceSplat { get; private set; }

    /// <summary>
    /// Walks or drives, turning around at the ends of the lane. A hit target stops for a
    /// moment in shock, then storms off twice as fast.
    /// </summary>
    /// <param name="deltaSeconds">Step duration.</param>
    public void Update(float deltaSeconds)
    {
        if (IsSplatted)
        {
            SinceSplat += deltaSeconds;
            if (SinceSplat < 0.8f)
            {
                return;
            }
        }

        var speed = IsSplatted ? VelocityX * 2f : VelocityX;
        X += speed * deltaSeconds;
        if (X < LaneLeft || X > LaneRight)
        {
            X = Math.Clamp(X, LaneLeft, LaneRight);
            VelocityX = -VelocityX;
        }
    }

    /// <summary>True if a point is inside the hit box.</summary>
    /// <param name="point">Point to test.</param>
    public bool Contains(Vector2 point) =>
        MathF.Abs(point.X - X) <= Width / 2f && point.Y >= Top && point.Y <= FlightWorld.GroundY;

    /// <summary>Marks the target as hit.</summary>
    /// <param name="flyerIndex">Index of the bird that hit it.</param>
    internal void Splat(int flyerIndex)
    {
        SplattedBy = flyerIndex;
        SinceSplat = 0f;
    }
}

/// <summary>A bread crumb floating in the air: points and one more bomb in the belly.</summary>
public sealed class Crumb
{
    /// <summary>Collision radius of every crumb.</summary>
    public const float Radius = 13f;

    /// <summary>Creates a crumb.</summary>
    /// <param name="position">Where it floats.</param>
    public Crumb(Vector2 position)
    {
        Position = position;
    }

    /// <summary>Where it floats.</summary>
    public Vector2 Position { get; }

    /// <summary>True once eaten.</summary>
    public bool IsEaten { get; private set; }

    /// <summary>Marks the crumb as eaten.</summary>
    internal void Eat() => IsEaten = true;
}

/// <summary>
/// A hawk flying against the birds. Its position is a pure function of the flight time, so it
/// does not matter when the course generator created it: every replay is identical.
/// </summary>
public sealed class Hawk
{
    /// <summary>Collision radius of every hawk.</summary>
    public const float Radius = 20f;

    private const float Amplitude = 35f;
    private const float Frequency = 1.6f;

    /// <summary>Creates a hawk.</summary>
    /// <param name="spawnX">X at time zero.</param>
    /// <param name="baseY">Middle of its up-and-down movement.</param>
    /// <param name="speed">Speed toward the left.</param>
    /// <param name="phase">Starting point of the up-and-down movement, in radians.</param>
    public Hawk(float spawnX, float baseY, float speed, float phase)
    {
        SpawnX = spawnX;
        BaseY = baseY;
        Speed = speed;
        Phase = phase;
        Position = new Vector2(spawnX, baseY);
    }

    /// <summary>X at time zero.</summary>
    public float SpawnX { get; }

    /// <summary>Middle of its up-and-down movement.</summary>
    public float BaseY { get; }

    /// <summary>Speed toward the left.</summary>
    public float Speed { get; }

    /// <summary>Starting point of the up-and-down movement.</summary>
    public float Phase { get; }

    /// <summary>Current center.</summary>
    public Vector2 Position { get; private set; }

    /// <summary>Moves the hawk to where it is at a given flight time.</summary>
    /// <param name="time">Seconds since the flight started.</param>
    public void MoveTo(float time) =>
        Position = new Vector2(SpawnX - Speed * time, BaseY + Amplitude * MathF.Sin(Frequency * time + Phase));

    /// <summary>Where the hawk will be at a given time, without moving it (used by the CPU).</summary>
    /// <param name="time">Seconds since the flight started.</param>
    public Vector2 PositionAt(float time) =>
        new(SpawnX - Speed * time, BaseY + Amplitude * MathF.Sin(Frequency * time + Phase));
}
