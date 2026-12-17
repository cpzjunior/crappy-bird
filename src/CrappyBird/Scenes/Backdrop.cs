using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CrappyBird.Core.Shop;
using CrappyBird.Rendering;

namespace CrappyBird.Scenes;

/// <summary>
/// The sky behind the menus: drifting clouds, a city skyline and a few pigeons flapping across.
/// It is shared by every menu screen, so it never restarts when the player moves between them.
/// </summary>
public sealed class Backdrop
{
    private readonly Pigeon[] _pigeons;
    private readonly Random _random = new();
    private float _time;

    /// <summary>A decorative pigeon crossing the sky.</summary>
    private sealed class Pigeon
    {
        public Vector2 Position;
        public float Speed;
        public float VerticalSpeed;
        public float BaseY;
        public float SinceFlap;
        public float Scale;
        public BirdLook Look;
    }

    /// <summary>Creates the backdrop for a screen size.</summary>
    /// <param name="width">Virtual screen width.</param>
    /// <param name="height">Virtual screen height.</param>
    public Backdrop(int width, int height)
    {
        Width = width;
        Height = height;
        _pigeons = new Pigeon[3];
        for (var i = 0; i < _pigeons.Length; i++)
        {
            _pigeons[i] = NewPigeon(startOnScreen: true);
        }
    }

    /// <summary>Virtual screen width.</summary>
    public int Width { get; }

    /// <summary>Virtual screen height.</summary>
    public int Height { get; }

    /// <summary>Moves the clouds and the pigeons; a pigeon flaps whenever it sinks below its cruising height.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        for (var i = 0; i < _pigeons.Length; i++)
        {
            var pigeon = _pigeons[i];
            pigeon.SinceFlap += deltaSeconds;
            pigeon.VerticalSpeed += 900f * deltaSeconds;
            if (pigeon.Position.Y > pigeon.BaseY && pigeon.VerticalSpeed > 0f)
            {
                pigeon.VerticalSpeed = -300f;
                pigeon.SinceFlap = 0f;
            }

            pigeon.Position += new Vector2(pigeon.Speed, pigeon.VerticalSpeed) * deltaSeconds;
            if (pigeon.Position.X > Width + 80f)
            {
                _pigeons[i] = NewPigeon(startOnScreen: false);
            }
        }
    }

    /// <summary>Draws the sky, clouds, skyline and pigeons with the theme's colors.</summary>
    /// <param name="renderer">Where to draw.</param>
    public void Draw(Renderer renderer)
    {
        var theme = renderer.Theme;
        renderer.FillVerticalGradient(new Rectangle(0, 0, Width, Height), theme.Background, theme.BackgroundLow);

        var cloud = Color.White * 0.22f;
        for (var i = 0; i < 6; i++)
        {
            var x = (i * 260f + _time * (14f + i * 3f)) % (Width + 300f) - 150f;
            var y = 90f + i * 47f % 220f;
            renderer.FillEllipse(new Vector2(x, y), 70f, 20f, cloud);
            renderer.FillEllipse(new Vector2(x + 40f, y - 10f), 44f, 18f, cloud);
        }

        // A quiet skyline at the bottom, darker than the sky.
        var skyline = Color.Lerp(theme.BackgroundLow, Color.Black, 0.4f) * 0.5f;
        for (var i = 0; i < 16; i++)
        {
            var h = 60f + WorldArt.Hash(i + 3) % 120;
            renderer.FillRect(i * 82f - 10f, Height - h, 76f, h, skyline);
        }

        foreach (var pigeon in _pigeons)
        {
            var tilt = Math.Clamp(pigeon.VerticalSpeed / 900f, -0.4f, 0.6f);
            BirdArt.DrawBird(renderer, pigeon.Position, tilt, pigeon.SinceFlap, pigeon.Look, _time, 0.6f, pigeon.Scale);
        }
    }

    /// <summary>A pigeon entering from the left (or anywhere, for the first frame).</summary>
    private Pigeon NewPigeon(bool startOnScreen)
    {
        var plumages = new[] { Plumage.Gray, Plumage.Gray, Plumage.Snow, Plumage.Sand, Plumage.Sky };
        var baseY = 140f + (float)_random.NextDouble() * 380f;
        return new Pigeon
        {
            Position = new Vector2(startOnScreen ? (float)_random.NextDouble() * Width : -80f, baseY),
            Speed = 70f + (float)_random.NextDouble() * 60f,
            BaseY = baseY,
            SinceFlap = 1f,
            Scale = 0.8f + (float)_random.NextDouble() * 0.5f,
            Look = BirdLook.Plain with { Plumage = plumages[_random.Next(plumages.Length)] },
        };
    }
}

/// <summary>Drawing helpers shared by every screen.</summary>
public static class ScreenDrawing
{
    /// <summary>Darkens everything drawn so far, for overlays and pause screens.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="amount">0 (no change) to 1 (black).</param>
    public static void Dim(Renderer renderer, float amount = 0.65f) =>
        renderer.FillRect(0f, 0f, renderer.Width, renderer.Height, Color.Black * amount);

    /// <summary>Screen title in the standard position.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="title">Text of the title.</param>
    /// <param name="y">Top of the title.</param>
    public static void DrawTitle(Renderer renderer, string title, float y = 60f) =>
        DrawShadowedText(renderer, renderer.TitleFont, title, new Vector2(renderer.Width / 2f, y), renderer.Theme.Text, 0.8f);

    /// <summary>
    /// Centered text with a soft dark shadow, so big words stay readable over the bright sky
    /// of the backdrop in every theme.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="font">Font to use.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="position">Top center of the text.</param>
    /// <param name="color">Text color.</param>
    /// <param name="scale">Size multiplier.</param>
    public static void DrawShadowedText(Renderer renderer, SpriteFont font, string text, Vector2 position, Color color, float scale)
    {
        renderer.DrawText(font, text, position + new Vector2(3f, 3f), Color.Black * 0.35f, TextAlign.Center, scale);
        renderer.DrawText(font, text, position, color, TextAlign.Center, scale);
    }

    /// <summary>Small dim text centered near the bottom of the screen (hints, help).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="y">Top of the text.</param>
    public static void DrawFooter(Renderer renderer, string text, float y = 665f) =>
        renderer.DrawText(renderer.UiFont, text, new Vector2(renderer.Width / 2f, y), renderer.Theme.TextDim, TextAlign.Center, 0.7f);
}
