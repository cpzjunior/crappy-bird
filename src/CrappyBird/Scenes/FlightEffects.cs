using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using CrappyBird.Core.Shop;
using CrappyBird.Rendering;
using NVector2 = System.Numerics.Vector2;

namespace CrappyBird.Scenes;

/// <summary>
/// Purely visual feedback of a flight: floating score texts, splats left on the ground, the
/// player's trail, screen shake and lightning. Nothing here affects the simulation, so it can
/// be changed freely (or turned off with the motion effects option).
/// </summary>
public sealed class FlightEffects
{
    private const int MaxSplats = 40;
    private const int MaxParticles = 80;
    private const float FloatingTextSeconds = 1.1f;
    private const float ParticleSeconds = 0.9f;

    private readonly List<FloatingText> _texts = new();
    private readonly List<Splat> _splats = new();
    private readonly List<Particle> _particles = new();
    private readonly Random _random = new();
    private float _shake;
    private float _sinceTrail;
    private float _nextLightning = 4f;

    /// <summary>A short text that rises and fades: "+60 PERFECT x3".</summary>
    private sealed record FloatingText(NVector2 Position, string Text, Color Color, float Scale)
    {
        public float Age { get; set; }
    }

    /// <summary>A splat left in the world.</summary>
    private sealed record Splat(NVector2 Position, Color Color, int Variant);

    /// <summary>One piece of the trail.</summary>
    private sealed record Particle(NVector2 Position, NVector2 Velocity, Trail Kind, float Spin)
    {
        public float Age { get; set; }
    }

    /// <summary>Brightness of the lightning flash (0 = none, 1 = full).</summary>
    public float Lightning { get; private set; }

    /// <summary>Current screen shake offset.</summary>
    public Vector2 ShakeOffset { get; private set; }

    /// <summary>Shows a rising text at a world position.</summary>
    /// <param name="position">World position.</param>
    /// <param name="text">Text to show.</param>
    /// <param name="color">Text color.</param>
    /// <param name="scale">Text size.</param>
    public void AddText(NVector2 position, string text, Color color, float scale = 0.7f) =>
        _texts.Add(new FloatingText(position, text, color, scale));

    /// <summary>Leaves a splat in the world; the oldest disappear first.</summary>
    /// <param name="position">World position.</param>
    /// <param name="color">Splat color.</param>
    public void AddSplat(NVector2 position, Color color)
    {
        _splats.Add(new Splat(position, color, _random.Next(1000)));
        if (_splats.Count > MaxSplats)
        {
            _splats.RemoveAt(0);
        }
    }

    /// <summary>Shakes the screen, if motion effects are on.</summary>
    /// <param name="strength">Pixels of the shake.</param>
    /// <param name="enabled">The motion effects option.</param>
    public void Shake(float strength, bool enabled)
    {
        if (enabled)
        {
            _shake = MathF.Max(_shake, strength);
        }
    }

    /// <summary>Ages every effect and spawns the player's trail.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    /// <param name="trail">The trail the player wears.</param>
    /// <param name="birdPosition">World position of the player's bird (null when it no longer flies).</param>
    /// <param name="stormy">True if lightning may strike.</param>
    /// <param name="motionEffects">The motion effects option.</param>
    public void Update(float deltaSeconds, Trail trail, NVector2? birdPosition, bool stormy, bool motionEffects)
    {
        foreach (var text in _texts)
        {
            text.Age += deltaSeconds;
        }

        _texts.RemoveAll(text => text.Age > FloatingTextSeconds);

        foreach (var particle in _particles)
        {
            particle.Age += deltaSeconds;
        }

        _particles.RemoveAll(particle => particle.Age > ParticleSeconds);

        _sinceTrail += deltaSeconds;
        if (trail != Trail.None && birdPosition is { } bird && _sinceTrail > 0.06f && _particles.Count < MaxParticles)
        {
            _sinceTrail = 0f;
            var drift = new NVector2(-30f - (float)_random.NextDouble() * 40f, (float)(_random.NextDouble() - 0.5) * 40f);
            _particles.Add(new Particle(bird + new NVector2(-22f, 0f), drift, trail, (float)_random.NextDouble() * 6f));
        }

        _shake = MathF.Max(0f, _shake - 30f * deltaSeconds);
        ShakeOffset = _shake > 0f
            ? new Vector2(((float)_random.NextDouble() * 2f - 1f) * _shake, ((float)_random.NextDouble() * 2f - 1f) * _shake)
            : Vector2.Zero;

        Lightning = MathF.Max(0f, Lightning - 2.5f * deltaSeconds);
        if (stormy && motionEffects)
        {
            _nextLightning -= deltaSeconds;
            if (_nextLightning <= 0f)
            {
                Lightning = 1f;
                _nextLightning = 5f + (float)_random.NextDouble() * 7f;
            }
        }
    }

    /// <summary>Draws the splats (behind the targets).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="camera">The camera.</param>
    public void DrawSplats(Renderer renderer, FlightCamera camera)
    {
        foreach (var splat in _splats)
        {
            if (camera.IsVisible(splat.Position.X - 20f, splat.Position.X + 20f))
            {
                WorldArt.DrawSplat(renderer, camera.ToScreen(splat.Position), splat.Color, splat.Variant);
            }
        }
    }

    /// <summary>Draws the trail (behind the birds).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="camera">The camera.</param>
    /// <param name="featherColor">Color of feather trails (the plumage's wing color).</param>
    public void DrawTrail(Renderer renderer, FlightCamera camera, Color featherColor)
    {
        foreach (var particle in _particles)
        {
            var life = 1f - particle.Age / ParticleSeconds;
            var position = camera.ToScreen(particle.Position + particle.Velocity * particle.Age);
            var spin = particle.Spin + particle.Age * 4f;
            switch (particle.Kind)
            {
                case Trail.Feathers:
                    renderer.FillEllipse(position, 7f, 2.5f, featherColor * life, spin);
                    break;
                case Trail.Sparkles:
                    renderer.FillRotatedRect(position, 8f * life, 2f, new Color(255, 250, 200) * life, spin);
                    renderer.FillRotatedRect(position, 8f * life, 2f, new Color(255, 250, 200) * life, spin + MathF.PI / 2f);
                    break;
                case Trail.Hearts:
                    var pink = new Color(255, 90, 140) * life;
                    renderer.FillCircle(position + new Vector2(-2.5f, -1.5f), 3.2f, pink);
                    renderer.FillCircle(position + new Vector2(2.5f, -1.5f), 3.2f, pink);
                    renderer.FillRotatedRect(position + new Vector2(0f, 1.5f), 6f, 6f, pink, MathF.PI / 4f);
                    break;
                case Trail.Notes:
                    var ink = new Color(40, 40, 60) * life;
                    renderer.FillEllipse(position, 4f, 3f, ink, -0.3f);
                    renderer.FillRect(position.X + 3f, position.Y - 12f, 1.6f, 12f, ink);
                    break;
            }
        }
    }

    /// <summary>Draws the floating texts (on top of everything in the world).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="camera">The camera.</param>
    public void DrawTexts(Renderer renderer, FlightCamera camera)
    {
        foreach (var text in _texts)
        {
            var life = 1f - text.Age / FloatingTextSeconds;
            var position = camera.ToScreen(text.Position) - new Vector2(0f, 30f + text.Age * 50f);
            renderer.DrawText(renderer.UiFont, text.Text, position + new Vector2(2f, 2f), Color.Black * 0.5f * life, TextAlign.Center, text.Scale);
            renderer.DrawText(renderer.UiFont, text.Text, position, text.Color * life, TextAlign.Center, text.Scale);
        }
    }

    /// <summary>
    /// Darkness of a night flight: everything is dark except a circle of light around the
    /// player's bird. SpriteBatch has no masks, so the dark area is drawn as horizontal bands
    /// that leave out the circle; a second, fainter pass with a bigger circle softens the edge.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Screen position of the light.</param>
    /// <param name="radius">Radius of the lit circle.</param>
    public void DrawDarkness(Renderer renderer, Vector2 center, float radius)
    {
        var darkness = MathF.Max(0f, 0.86f - Lightning * 0.75f);
        DrawDarkBands(renderer, center, radius * 1.35f, Color.Black * (darkness * 0.5f));
        DrawDarkBands(renderer, center, radius, Color.Black * (darkness * 0.5f));
        DrawDarkBands(renderer, center, radius * 0.75f, Color.Black * (darkness * 0.2f));

        if (Lightning > 0.6f)
        {
            renderer.FillRect(0f, 0f, 1280f, 720f, Color.White * ((Lightning - 0.6f) * 0.5f));
        }
    }

    /// <summary>Fills the screen except a circle, band by band.</summary>
    private static void DrawDarkBands(Renderer renderer, Vector2 center, float radius, Color color)
    {
        const float band = 8f;
        for (var y = 0f; y < 720f; y += band)
        {
            var middle = y + band / 2f;
            var dy = middle - center.Y;
            if (MathF.Abs(dy) >= radius)
            {
                renderer.FillRect(0f, y, 1280f, band, color);
                continue;
            }

            // Half width of the circle at this height: sqrt(r² - dy²).
            var half = MathF.Sqrt(radius * radius - dy * dy);
            renderer.FillRect(0f, y, MathF.Max(0f, center.X - half), band, color);
            renderer.FillRect(center.X + half, y, MathF.Max(0f, 1280f - center.X - half), band, color);
        }
    }
}
