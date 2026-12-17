using System;
using Microsoft.Xna.Framework;
using CrappyBird.Core.Shop;

namespace CrappyBird.Rendering;

/// <summary>The four colors of a plumage.</summary>
/// <param name="Body">Head and body.</param>
/// <param name="Wing">Wings and tail.</param>
/// <param name="Belly">Lighter underside.</param>
/// <param name="Neck">The shiny patch on the neck.</param>
public readonly record struct PlumageColors(Color Body, Color Wing, Color Belly, Color Neck);

/// <summary>
/// Draws pigeons, their outfits and their bombs from ellipses and rectangles only. Every part
/// is placed in the bird's own coordinates (x forward, y down, origin at the body's center)
/// and then rotated by the bird's tilt, so the whole bird leans as one piece.
/// </summary>
public static class BirdArt
{
    private static readonly Color Beak = new(70, 60, 66);
    private static readonly Color Feet = new(230, 120, 110);
    private static readonly Color Iris = new(255, 150, 40);

    /// <summary>Colors of a plumage; the rainbow one changes with time.</summary>
    /// <param name="plumage">The plumage.</param>
    /// <param name="time">Seconds, for animated plumages.</param>
    public static PlumageColors ColorsOf(Plumage plumage, float time) => plumage switch
    {
        Plumage.Snow => new(new Color(245, 245, 248), new Color(222, 226, 234), Color.White, new Color(225, 232, 240)),
        Plumage.Sand => new(new Color(215, 190, 145), new Color(188, 162, 118), new Color(236, 216, 176), new Color(196, 154, 104)),
        Plumage.Sky => new(new Color(130, 190, 240), new Color(98, 158, 220), new Color(184, 222, 250), new Color(88, 136, 224)),
        Plumage.Rose => new(new Color(245, 160, 190), new Color(220, 128, 165), new Color(255, 202, 218), new Color(228, 106, 160)),
        Plumage.Mint => new(new Color(150, 225, 190), new Color(112, 198, 158), new Color(196, 246, 222), new Color(76, 188, 148)),
        Plumage.Midnight => new(new Color(48, 52, 72), new Color(32, 36, 52), new Color(74, 80, 104), new Color(64, 96, 180)),
        Plumage.Gold => new(new Color(240, 196, 60), new Color(206, 158, 38), new Color(255, 226, 124), new Color(255, 242, 172)),
        Plumage.Rainbow => Rainbow(time),
        _ => new(new Color(150, 156, 172), new Color(118, 124, 140), new Color(178, 182, 194), new Color(88, 158, 128)),
    };

    /// <summary>
    /// Draws a pigeon facing right.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Screen position of the body's center.</param>
    /// <param name="tilt">Lean in radians (positive = nose down).</param>
    /// <param name="sinceFlap">Seconds since the last flap (drives the wing).</param>
    /// <param name="look">What it wears.</param>
    /// <param name="time">Seconds, for idle animations.</param>
    /// <param name="alpha">Opacity: rivals are drawn as translucent "ghosts".</param>
    /// <param name="scale">Size multiplier (menus draw bigger pigeons).</param>
    public static void DrawBird(Renderer renderer, Vector2 center, float tilt, float sinceFlap, BirdLook look, float time, float alpha = 1f, float scale = 1f)
    {
        var colors = ColorsOf(look.Plumage, time);
        var cos = MathF.Cos(tilt);
        var sin = MathF.Sin(tilt);

        // Bird coordinates → screen: scale, rotate by the tilt, move to the center.
        Vector2 At(float x, float y) => center + new Vector2(x * cos - y * sin, x * sin + y * cos) * scale;
        Color Fade(Color color) => color * alpha;

        // Tail and feet first: the body covers their roots.
        renderer.FillEllipse(At(-21f, 1f), 11f * scale, 5f * scale, Fade(colors.Wing), tilt + 0.15f);
        renderer.FillEllipse(At(-27f, 2f), 4f * scale, 4.5f * scale, Fade(Darker(colors.Wing)), tilt);
        renderer.FillEllipse(At(-2f, 13f), 3.5f * scale, 2f * scale, Fade(Feet), tilt);
        renderer.FillEllipse(At(4f, 13f), 3.5f * scale, 2f * scale, Fade(Feet), tilt);

        renderer.FillEllipse(At(0f, 0f), 20f * scale, 14f * scale, Fade(colors.Body), tilt);
        renderer.FillEllipse(At(3f, 5f), 14f * scale, 8f * scale, Fade(colors.Belly), tilt);
        renderer.FillEllipse(At(11f, -4f), 7f * scale, 8f * scale, Fade(colors.Neck), tilt + 0.3f);

        // Head, eye and beak.
        renderer.FillCircle(At(15f, -10f), 9.5f * scale, Fade(colors.Body));
        renderer.FillCircle(At(18.5f, -12f), 3.4f * scale, Fade(Color.White));
        renderer.FillCircle(At(19.2f, -12f), 2.5f * scale, Fade(Iris));
        renderer.FillCircle(At(19.6f, -12f), 1.4f * scale, Fade(Color.Black));
        renderer.FillEllipse(At(25.5f, -8f), 5f * scale, 2.3f * scale, Fade(Beak), tilt + 0.15f);
        renderer.FillCircle(At(21.8f, -9.6f), 1.6f * scale, Fade(new Color(240, 236, 230)));

        DrawWing(renderer, At, tilt, sinceFlap, time, colors, alpha, scale);
        DrawEyewear(renderer, At, tilt, look.Eyewear, alpha, scale);
        DrawHat(renderer, At, tilt, look.Hat, alpha, scale);
    }

    /// <summary>
    /// Draws a bomb. The classic one is a white blob with a gray swirl; the others glow, cycle
    /// through colors or shine.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Screen position.</param>
    /// <param name="style">Bomb look.</param>
    /// <param name="time">Seconds, for animated styles.</param>
    /// <param name="alpha">Opacity.</param>
    public static void DrawBomb(Renderer renderer, Vector2 center, BombStyle style, float time, float alpha = 1f)
    {
        var (main, detail) = BombColors(style, time);
        if (style == BombStyle.Toxic)
        {
            renderer.FillCircle(center, 12f, new Color(120, 255, 90) * 0.25f * alpha);
        }

        renderer.FillEllipse(center, 7f, 8.5f, main * alpha);
        renderer.FillEllipse(center + new Vector2(-1.5f, 1.5f), 4f, 3f, detail * alpha);
        renderer.FillCircle(center + new Vector2(0f, -7f), 3f, main * alpha);

        if (style == BombStyle.Golden && (int)(time * 8f) % 2 == 0)
        {
            renderer.FillRotatedRect(center + new Vector2(6f, -6f), 6f, 1.5f, Color.White * alpha, MathF.PI / 4f);
            renderer.FillRotatedRect(center + new Vector2(6f, -6f), 6f, 1.5f, Color.White * alpha, -MathF.PI / 4f);
        }
    }

    /// <summary>Main and detail colors of a bomb style.</summary>
    /// <param name="style">Bomb look.</param>
    /// <param name="time">Seconds, for the rainbow.</param>
    public static (Color Main, Color Detail) BombColors(BombStyle style, float time) => style switch
    {
        BombStyle.Toxic => (new Color(150, 255, 110), new Color(70, 190, 60)),
        BombStyle.Rainbow => (FromHsv(time * 240f % 360f, 0.6f, 1f), FromHsv((time * 240f + 180f) % 360f, 0.6f, 0.9f)),
        BombStyle.Golden => (new Color(255, 214, 80), new Color(205, 150, 30)),
        _ => (new Color(246, 246, 240), new Color(170, 170, 160)),
    };

    /// <summary>Converts hue (0-360), saturation and value (0-1) to a color.</summary>
    /// <param name="hue">Hue in degrees.</param>
    /// <param name="saturation">Saturation.</param>
    /// <param name="value">Brightness.</param>
    public static Color FromHsv(float hue, float saturation, float value)
    {
        var c = value * saturation;
        var x = c * (1f - MathF.Abs(hue / 60f % 2f - 1f));
        var m = value - c;
        var (r, g, b) = (int)(hue / 60f) switch
        {
            0 => (c, x, 0f),
            1 => (x, c, 0f),
            2 => (0f, c, x),
            3 => (0f, x, c),
            4 => (x, 0f, c),
            _ => (c, 0f, x),
        };
        return new Color(r + m, g + m, b + m);
    }

    /// <summary>
    /// The wing, hinged at the shoulder. Right after a flap it sweeps from up to down; while
    /// gliding it only trembles a little.
    /// </summary>
    private static void DrawWing(Renderer renderer, Func<float, float, Vector2> at, float tilt, float sinceFlap, float time, PlumageColors colors, float alpha, float scale)
    {
        const float flapDuration = 0.28f;
        var angle = sinceFlap < flapDuration
            ? -1.2f + 1.6f * (sinceFlap / flapDuration)
            : 0.25f + 0.08f * MathF.Sin(time * 9f);

        // The wing's center sits 10 units from the shoulder, along the wing's angle (pointing back).
        var shoulder = new Vector2(-1f, -3f);
        var offset = new Vector2(-10f * MathF.Cos(angle), -10f * MathF.Sin(angle));
        var wingCenter = at(shoulder.X + offset.X, shoulder.Y + offset.Y);
        renderer.FillEllipse(wingCenter, 14f * scale, 6.5f * scale, colors.Wing * alpha, tilt + angle);

        // Two dark bars, the classic pigeon wing pattern.
        foreach (var distance in new[] { -15f, -9f })
        {
            var bar = at(shoulder.X + distance * MathF.Cos(angle), shoulder.Y + distance * MathF.Sin(angle));
            renderer.FillRotatedRect(bar, 1.6f * scale, 7f * scale, Darker(colors.Wing) * 0.8f * alpha, tilt + angle);
        }
    }

    /// <summary>Glasses and goggles, centered on the eye.</summary>
    private static void DrawEyewear(Renderer renderer, Func<float, float, Vector2> at, float tilt, Eyewear eyewear, float alpha, float scale)
    {
        var eye = at(18.5f, -12f);
        switch (eyewear)
        {
            case Eyewear.Sunglasses:
                renderer.DrawLine(at(10f, -12f), eye, new Color(30, 30, 34) * alpha, 1.6f * scale);
                renderer.FillEllipse(eye, 5.5f * scale, 4f * scale, new Color(25, 25, 30) * alpha, tilt);
                renderer.FillEllipse(at(17f, -13.5f), 1.6f * scale, 1f * scale, Color.White * 0.6f * alpha, tilt);
                break;

            case Eyewear.RoundGlasses:
                renderer.DrawLine(at(10f, -12f), eye, new Color(60, 40, 30) * alpha, 1.4f * scale);
                renderer.FillCircle(eye, 5f * scale, new Color(60, 40, 30) * alpha);
                renderer.FillCircle(eye, 3.8f * scale, new Color(210, 235, 255) * 0.55f * alpha);
                break;

            case Eyewear.Monocle:
                renderer.DrawLine(eye + new Vector2(0f, 5f) * scale, at(14f, 4f), new Color(230, 190, 60) * alpha, 1f * scale);
                renderer.FillCircle(eye, 5f * scale, new Color(230, 190, 60) * alpha);
                renderer.FillCircle(eye, 3.9f * scale, new Color(220, 240, 255) * 0.5f * alpha);
                break;

            case Eyewear.Goggles:
                renderer.FillRotatedRect(at(13f, -12f), 18f * scale, 3f * scale, new Color(110, 70, 40) * alpha, tilt);
                renderer.FillCircle(eye, 5.6f * scale, new Color(150, 110, 60) * alpha);
                renderer.FillCircle(eye, 4.2f * scale, new Color(255, 190, 80) * 0.75f * alpha);
                break;

            case Eyewear.StarGlasses:
                var pink = new Color(255, 90, 180) * alpha;
                renderer.FillRotatedRect(eye, 8f * scale, 8f * scale, pink, tilt);
                renderer.FillRotatedRect(eye, 8f * scale, 8f * scale, pink, tilt + MathF.PI / 4f);
                renderer.FillCircle(eye, 2.6f * scale, new Color(255, 220, 240) * alpha);
                break;
        }
    }

    /// <summary>Hats, sitting on top of the head.</summary>
    private static void DrawHat(Renderer renderer, Func<float, float, Vector2> at, float tilt, Hat hat, float alpha, float scale)
    {
        switch (hat)
        {
            case Hat.Cap:
                var red = new Color(220, 50, 50) * alpha;
                renderer.FillEllipse(at(14f, -18f), 9f * scale, 5.5f * scale, red, tilt);
                renderer.FillEllipse(at(23f, -16.5f), 6.5f * scale, 2f * scale, new Color(170, 30, 30) * alpha, tilt);
                break;

            case Hat.Beanie:
                renderer.FillEllipse(at(14f, -18f), 9.5f * scale, 6.5f * scale, new Color(60, 110, 200) * alpha, tilt);
                renderer.FillRotatedRect(at(14f, -14f), 19f * scale, 3f * scale, new Color(240, 240, 240) * alpha, tilt);
                renderer.FillCircle(at(14f, -25f), 3.2f * scale, Color.White * alpha);
                break;

            case Hat.PartyHat:
                // A cone drawn as a stack of shrinking stripes.
                for (var i = 0; i < 5; i++)
                {
                    var stripe = i % 2 == 0 ? new Color(255, 80, 160) : new Color(255, 220, 60);
                    renderer.FillRotatedRect(at(14f, -18f - i * 3.6f), (12f - i * 2.2f) * scale, 3.8f * scale, stripe * alpha, tilt);
                }

                renderer.FillCircle(at(14f, -36f), 2.6f * scale, new Color(80, 200, 255) * alpha);
                break;

            case Hat.TopHat:
                var black = new Color(24, 24, 28) * alpha;
                renderer.FillRotatedRect(at(14f, -18.5f), 22f * scale, 3f * scale, black, tilt);
                renderer.FillRotatedRect(at(14f, -26f), 13f * scale, 13f * scale, black, tilt);
                renderer.FillRotatedRect(at(14f, -21.5f), 13f * scale, 2.5f * scale, new Color(200, 40, 50) * alpha, tilt);
                break;

            case Hat.Pirate:
                renderer.FillEllipse(at(14f, -19f), 14f * scale, 5.5f * scale, new Color(28, 28, 32) * alpha, tilt);
                renderer.FillEllipse(at(14f, -22f), 8f * scale, 5f * scale, new Color(28, 28, 32) * alpha, tilt);
                renderer.FillCircle(at(14f, -21f), 2.2f * scale, Color.White * alpha);
                break;

            case Hat.Viking:
                var horn = new Color(240, 230, 200) * alpha;
                renderer.FillRotatedRect(at(6f, -22f), 3.5f * scale, 11f * scale, horn, tilt - 0.6f);
                renderer.FillRotatedRect(at(22f, -22f), 3.5f * scale, 11f * scale, horn, tilt + 0.6f);
                renderer.FillEllipse(at(14f, -17.5f), 10f * scale, 6.5f * scale, new Color(150, 156, 168) * alpha, tilt);
                renderer.FillRotatedRect(at(14f, -14f), 20f * scale, 2.5f * scale, new Color(120, 90, 50) * alpha, tilt);
                break;

            case Hat.Crown:
                var gold = new Color(255, 205, 50) * alpha;
                renderer.FillRotatedRect(at(14f, -19.5f), 16f * scale, 5f * scale, gold, tilt);
                foreach (var x in new[] { 8f, 14f, 20f })
                {
                    renderer.FillRotatedRect(at(x, -24f), 3.5f * scale, 6f * scale, gold, tilt + MathF.PI / 4f);
                }

                renderer.FillCircle(at(14f, -19.5f), 1.8f * scale, new Color(220, 40, 70) * alpha);
                break;
        }
    }

    /// <summary>The rainbow plumage: body, wing and belly hues a third of the circle apart, turning slowly.</summary>
    private static PlumageColors Rainbow(float time)
    {
        var hue = time * 40f % 360f;
        return new PlumageColors(
            FromHsv(hue, 0.5f, 0.97f),
            FromHsv((hue + 120f) % 360f, 0.5f, 0.9f),
            FromHsv((hue + 240f) % 360f, 0.3f, 1f),
            FromHsv((hue + 60f) % 360f, 0.6f, 0.95f));
    }

    /// <summary>A darker shade of a color, for shadows and stripes.</summary>
    private static Color Darker(Color color) => Color.Lerp(color, Color.Black, 0.28f);
}
