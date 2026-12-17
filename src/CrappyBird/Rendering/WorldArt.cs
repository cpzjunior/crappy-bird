using System;
using Microsoft.Xna.Framework;
using CrappyBird.Core;

namespace CrappyBird.Rendering;

/// <summary>
/// Draws the world of a flight from primitive shapes: sky, background layers, ground, gates,
/// targets, crumbs and hawks. Background layers move slower than the ground (parallax), which
/// gives depth with flat shapes. Every "random" detail comes from a hash of a position, so it
/// is the same on every frame without storing anything.
/// </summary>
public static class WorldArt
{
    private static readonly Color[] Shirts =
    {
        new(220, 70, 70), new(70, 130, 220), new(250, 200, 60), new(90, 180, 110),
        new(170, 90, 200), new(250, 140, 60), new(60, 190, 200), new(240, 240, 240),
    };

    private static readonly Color[] Skins =
    {
        new(255, 220, 190), new(236, 188, 150), new(200, 150, 110), new(150, 100, 70), new(100, 66, 46),
    };

    private static readonly Color[] CarPaints =
    {
        new(220, 50, 50), new(50, 110, 220), new(245, 210, 60), new(240, 240, 240), new(60, 60, 70), new(80, 180, 120),
    };

    /// <summary>Sky, sun or moon, clouds or stars, and the two background layers.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="scenery">The scenery.</param>
    /// <param name="cameraLeft">World X of the left edge of the screen.</param>
    /// <param name="time">Seconds, for twinkling and drifting.</param>
    public static void DrawBackground(Renderer renderer, Scenery scenery, float cameraLeft, float time)
    {
        var palette = SceneryPalette.Of(scenery);
        renderer.FillVerticalGradient(new Rectangle(0, 0, 1280, (int)FlightWorld.GroundY), palette.SkyTop, palette.SkyBottom);

        switch (scenery)
        {
            case Scenery.Moon:
                DrawStars(renderer, time, palette.Glow);
                DrawEarth(renderer, new Vector2(1060f - cameraLeft * 0.02f % 1500f, 150f));
                DrawLayer(renderer, cameraLeft, 0.15f, 380f, (x, h) => renderer.FillDome(new Vector2(x, 560f), 200f + h % 60, 50f + h % 40, palette.Far));
                DrawLayer(renderer, cameraLeft, 0.4f, 300f, (x, h) => DrawMoonBase(renderer, x, h, palette, time));
                break;

            case Scenery.StormyNight:
                DrawClouds(renderer, cameraLeft, time, palette.Far * 0.9f, 0.08f);
                DrawLayer(renderer, cameraLeft, 0.2f, 140f, (x, h) => DrawTower(renderer, x, 380f + h % 140, 110f, palette.Far, palette.Glow * 0.25f, h));
                DrawLayer(renderer, cameraLeft, 0.45f, 220f, (x, h) => DrawTower(renderer, x, 460f + h % 100, 140f, palette.Near, palette.Glow * 0.5f, h));
                break;

            case Scenery.Beach:
                renderer.FillCircle(new Vector2(980f, 170f), 70f, new Color(255, 236, 150));
                DrawClouds(renderer, cameraLeft, time, Color.White * 0.8f, 0.05f);
                DrawSea(renderer, cameraLeft, time, palette.Far);
                DrawLayer(renderer, cameraLeft, 0.45f, 330f, (x, h) => DrawPalm(renderer, x, h, palette));
                break;

            case Scenery.Downtown:
                DrawClouds(renderer, cameraLeft, time, Color.White * 0.85f, 0.06f);
                DrawLayer(renderer, cameraLeft, 0.2f, 120f, (x, h) => DrawTower(renderer, x, 300f + h % 180, 100f, palette.Far, Color.Transparent, h));
                DrawLayer(renderer, cameraLeft, 0.45f, 200f, (x, h) => DrawTower(renderer, x, 420f + h % 120, 150f, palette.Near, palette.Glow * 0.18f, h));
                break;

            default:
                renderer.FillCircle(new Vector2(1060f, 120f), 50f, new Color(255, 240, 150));
                DrawClouds(renderer, cameraLeft, time, Color.White * 0.9f, 0.05f);
                DrawLayer(renderer, cameraLeft, 0.2f, 420f, (x, h) => renderer.FillDome(new Vector2(x, 600f), 230f + h % 80, 110f + h % 60, palette.Far));
                DrawLayer(renderer, cameraLeft, 0.45f, 230f, (x, h) => DrawTree(renderer, x, h, palette.Near));
                break;
        }
    }

    /// <summary>The ground strip with details scrolling at full speed.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="scenery">The scenery.</param>
    /// <param name="camera">The camera.</param>
    public static void DrawGround(Renderer renderer, Scenery scenery, FlightCamera camera)
    {
        var palette = SceneryPalette.Of(scenery);
        var top = camera.ToScreenY(FlightWorld.GroundY);
        renderer.FillRect(-20f, top, 1320f, 720f - top + 20f, palette.Ground);
        renderer.FillRect(-20f, top, 1320f, 6f, palette.GroundTop);

        // One detail every 80 world units, from the first one left of the screen.
        const float spacing = 80f;
        var first = MathF.Floor(camera.Left / spacing) * spacing;
        for (var worldX = first; worldX < camera.Right + spacing; worldX += spacing)
        {
            var x = camera.ToScreenX(worldX);
            var h = Hash((int)(worldX / spacing));
            switch (scenery)
            {
                case Scenery.Downtown:
                case Scenery.StormyNight:
                    renderer.FillRect(x, top + 40f, 40f, 4f, new Color(240, 220, 120) * 0.7f);
                    break;
                case Scenery.Beach:
                    renderer.FillEllipse(new Vector2(x + h % 60, top + 30f + h % 40), 4f, 2.5f, new Color(255, 250, 240));
                    break;
                case Scenery.Moon:
                    renderer.FillEllipse(new Vector2(x + h % 60, top + 25f + h % 45), 10f + h % 8, 3f, palette.GroundTop * 0.6f);
                    break;
                default:
                    var flower = h % 3 == 0 ? new Color(255, 230, 90) : new Color(255, 130, 170);
                    renderer.FillCircle(new Vector2(x + h % 60, top + 18f + h % 50), 3f, flower);
                    break;
            }
        }
    }

    /// <summary>
    /// A gate: the standing pillar and the hanging block, each drawn to fill exactly its
    /// collision rectangle, so what the player sees is what the bird hits.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="scenery">The scenery.</param>
    /// <param name="camera">The camera.</param>
    /// <param name="gate">The gate.</param>
    /// <param name="time">Seconds, for blinking lights.</param>
    public static void DrawGate(Renderer renderer, Scenery scenery, FlightCamera camera, Gate gate, float time)
    {
        var palette = SceneryPalette.Of(scenery);
        var x = camera.ToScreenX(gate.Left);
        var w = gate.Width;
        var groundY = camera.ToScreenY(FlightWorld.GroundY);
        var bottomTop = camera.ToScreenY(gate.GapBottom);
        var topBottom = camera.ToScreenY(gate.GapTop);
        var screenTop = camera.ToScreenY(0f) - 20f;

        switch (scenery)
        {
            case Scenery.Downtown:
                DrawBuilding(renderer, x, bottomTop, w, groundY - bottomTop, palette, gate.Variant, lit: false);
                DrawGirder(renderer, x, screenTop, w, topBottom - screenTop, palette);
                Outline(renderer, x, bottomTop, w, groundY - bottomTop, palette.Pillar);
                break;

            case Scenery.Beach:
                DrawLighthouse(renderer, x, bottomTop, w, groundY - bottomTop, palette, time);
                DrawBanner(renderer, x, screenTop, w, topBottom - screenTop, palette);
                break;

            case Scenery.StormyNight:
                DrawBuilding(renderer, x, bottomTop, w, groundY - bottomTop, palette, gate.Variant, lit: true);
                DrawStormCloud(renderer, x, screenTop, w, topBottom - screenTop, palette);
                Outline(renderer, x, bottomTop, w, groundY - bottomTop, Color.Lerp(palette.Pillar, Color.White, 0.25f));
                break;

            case Scenery.Moon:
                DrawPylon(renderer, x, bottomTop, w, groundY - bottomTop, palette, time);
                DrawModule(renderer, x, screenTop, w, topBottom - screenTop, palette, time);
                Outline(renderer, x, bottomTop, w, groundY - bottomTop, palette.Pillar);
                Outline(renderer, x, screenTop, w, topBottom - screenTop, palette.Hanging);
                break;

            default:
                DrawHedge(renderer, x, bottomTop, w, groundY - bottomTop, palette);
                DrawCanopy(renderer, x, screenTop, w, topBottom - screenTop, palette);
                break;
        }
    }

    /// <summary>A target: a person, a car, a statue or a VIP, dressed for the scenery.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="scenery">The scenery.</param>
    /// <param name="camera">The camera.</param>
    /// <param name="target">The target.</param>
    /// <param name="time">Seconds, for the walking animation.</param>
    /// <param name="splatColor">Color of the splat when hit (the bomb style of whoever hit it).</param>
    public static void DrawTarget(Renderer renderer, Scenery scenery, FlightCamera camera, Target target, float time, Color splatColor)
    {
        var x = camera.ToScreenX(target.X);
        var ground = camera.ToScreenY(FlightWorld.GroundY);
        var facing = target.VelocityX < 0f ? -1f : 1f;
        var walking = MathF.Abs(target.VelocityX) > 1f && (!target.IsSplatted || target.SinceSplat > 0.8f);
        var step = walking ? MathF.Sin(time * 11f + target.Id) : 0f;

        switch (target.Kind)
        {
            case TargetKind.Car:
                DrawCar(renderer, x, ground, target, scenery, step);
                break;
            case TargetKind.Statue:
                DrawStatue(renderer, x, ground, target, scenery);
                break;
            default:
                DrawPerson(renderer, x, ground, target, scenery, facing, step, time);
                break;
        }

        if (target.IsSplatted)
        {
            var top = camera.ToScreenY(target.Top);
            renderer.FillEllipse(new Vector2(x, top + 3f), target.Width * 0.35f, 6f, splatColor);
            renderer.FillEllipse(new Vector2(x - target.Width * 0.18f, top + 10f), 2.5f, 6f, splatColor);
            renderer.FillEllipse(new Vector2(x + target.Width * 0.12f, top + 12f), 2.5f, 7f, splatColor);

            // Shock lines for a moment after the hit.
            if (target.SinceSplat < 0.8f && target.Kind != TargetKind.Statue && target.Kind != TargetKind.Car)
            {
                foreach (var side in new[] { -1f, 1f })
                {
                    renderer.DrawLine(new Vector2(x + side * 12f, top - 4f), new Vector2(x + side * 22f, top - 14f), Color.White, 2f);
                }
            }
        }
    }

    /// <summary>A bread crumb, bobbing gently.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="position">Screen position.</param>
    /// <param name="time">Seconds.</param>
    public static void DrawCrumb(Renderer renderer, Vector2 position, float time)
    {
        var center = position + new Vector2(0f, MathF.Sin(time * 3f + position.X * 0.01f) * 3f);
        renderer.FillCircle(center, Crumb.Radius + 5f, new Color(255, 240, 180) * 0.25f);
        renderer.FillEllipse(center, 11f, 8f, new Color(214, 160, 80), 0.3f);
        renderer.FillEllipse(center + new Vector2(-1f, -1f), 8f, 5.5f, new Color(250, 220, 150), 0.3f);
    }

    /// <summary>A hawk (a seagull at the beach, a meteor on the moon), facing the birds.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="scenery">The scenery.</param>
    /// <param name="position">Screen position.</param>
    /// <param name="time">Seconds, for the wing beat.</param>
    public static void DrawHawk(Renderer renderer, Scenery scenery, Vector2 position, float time)
    {
        if (scenery == Scenery.Moon)
        {
            // A meteor: a rock with a fiery tail behind it (it flies left, so the tail is on the right).
            for (var i = 3; i >= 1; i--)
            {
                renderer.FillEllipse(position + new Vector2(i * 14f, -i * 3f), 18f - i * 3f, 10f - i * 2f, new Color(255, 140 + i * 25, 60) * (0.25f + 0.12f * (3 - i)));
            }

            renderer.FillCircle(position, 17f, new Color(120, 104, 96));
            renderer.FillCircle(position + new Vector2(-5f, -4f), 4f, new Color(90, 78, 72));
            renderer.FillCircle(position + new Vector2(6f, 5f), 3f, new Color(90, 78, 72));
            return;
        }

        var gull = scenery == Scenery.Beach;
        var body = gull ? new Color(245, 245, 245) : new Color(130, 90, 60);
        var wing = gull ? new Color(170, 180, 190) : new Color(96, 64, 42);
        var beat = MathF.Sin(time * 12f);

        renderer.FillEllipse(position + new Vector2(14f, 0f), 9f, 5f, wing);
        renderer.FillEllipse(position, 18f, 9f, body);
        renderer.FillCircle(position + new Vector2(-15f, -5f), 7.5f, gull ? Color.White : new Color(240, 230, 210));
        renderer.FillEllipse(position + new Vector2(-24f, -3f), 5f, 2.2f, new Color(250, 200, 40), 0.2f);
        renderer.FillCircle(position + new Vector2(-17f, -7f), 1.8f, Color.Black);

        // Angry eyebrow: hawks mean business.
        renderer.FillRotatedRect(position + new Vector2(-17f, -10f), 7f, 1.8f, Color.Black, 0.4f);

        renderer.FillEllipse(position + new Vector2(2f, -6f - beat * 9f), 15f, 5f, wing, -0.3f - beat * 0.5f);
    }

    /// <summary>A checkered finish line with a banner, across the whole screen height.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="camera">The camera.</param>
    /// <param name="finishX">World X of the line.</param>
    /// <param name="label">Text of the banner.</param>
    public static void DrawFinishLine(Renderer renderer, FlightCamera camera, float finishX, string label)
    {
        var x = camera.ToScreenX(finishX);
        if (x < -60f || x > 1340f)
        {
            return;
        }

        const float square = 12f;
        var ground = camera.ToScreenY(FlightWorld.GroundY);
        for (var row = 0; row * square < ground; row++)
        {
            for (var column = 0; column < 2; column++)
            {
                var color = (row + column) % 2 == 0 ? Color.White : Color.Black;
                renderer.FillRect(x + column * square, row * square, square, square, color * 0.8f);
            }
        }

        renderer.FillRect(x - 70f, 60f, 164f, 34f, new Color(220, 40, 60));
        renderer.DrawText(renderer.UiFont, label, new Vector2(x + 12f, 63f), Color.White, TextAlign.Center, 0.7f);
    }

    /// <summary>A splat left on the ground or on a gate by a missed bomb.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="position">Screen position.</param>
    /// <param name="color">Splat color.</param>
    /// <param name="variant">Shape variation.</param>
    public static void DrawSplat(Renderer renderer, Vector2 position, Color color, int variant)
    {
        renderer.FillEllipse(position, 12f, 4f, color);
        renderer.FillCircle(position + new Vector2(-12f - variant % 5, -3f), 2.5f, color);
        renderer.FillCircle(position + new Vector2(11f + variant % 7, -2f), 2f, color);
    }

    /// <summary>
    /// A dark border around a pillar, so obstacles always stand out from the background
    /// buildings of a similar color.
    /// </summary>
    private static void Outline(Renderer renderer, float x, float y, float w, float h, Color color)
    {
        var border = Color.Lerp(color, Color.Black, 0.55f);
        renderer.DrawRectOutline(new Rectangle((int)x, (int)y, (int)w, (int)h), border, 3);
    }

    /// <summary>A small, stable pseudo-random number from an integer (no state, same input → same output).</summary>
    /// <param name="value">Any integer, e.g. a tile index.</param>
    public static int Hash(int value)
    {
        unchecked
        {
            var h = (uint)value * 2654435761u;
            h ^= h >> 15;
            h *= 2246822519u;
            h ^= h >> 13;
            return (int)(h & 0x7FFFFFFF);
        }
    }

    /// <summary>
    /// Draws a repeating layer: one shape every <paramref name="spacing"/> pixels of the layer,
    /// which moves at <paramref name="parallax"/> times the camera speed.
    /// </summary>
    private static void DrawLayer(Renderer renderer, float cameraLeft, float parallax, float spacing, Action<float, int> drawShape)
    {
        var offset = cameraLeft * parallax;
        var firstTile = (int)MathF.Floor((offset - 300f) / spacing);
        var lastTile = (int)MathF.Ceiling((offset + 1280f + 300f) / spacing);
        for (var tile = firstTile; tile <= lastTile; tile++)
        {
            drawShape(tile * spacing - offset, Hash(tile + (int)(parallax * 1000f)));
        }
    }

    /// <summary>Drifting clouds made of overlapping ellipses.</summary>
    private static void DrawClouds(Renderer renderer, float cameraLeft, float time, Color color, float parallax)
    {
        DrawLayer(renderer, cameraLeft + time * 12f / parallax, parallax, 360f, (x, h) =>
        {
            var y = 70f + h % 170;
            renderer.FillEllipse(new Vector2(x, y), 60f, 20f, color);
            renderer.FillEllipse(new Vector2(x - 30f, y + 4f), 36f, 16f, color);
            renderer.FillEllipse(new Vector2(x + 28f, y - 8f), 40f, 20f, color);
        });
    }

    /// <summary>Fixed, twinkling stars.</summary>
    private static void DrawStars(Renderer renderer, float time, Color color)
    {
        for (var i = 0; i < 90; i++)
        {
            var h = Hash(i + 7);
            var twinkle = 0.5f + 0.5f * MathF.Sin(time * (1f + h % 3) + h);
            renderer.FillCircle(new Vector2(h % 1280, h / 1280 % 520), 1f + h % 2, color * (0.3f + 0.6f * twinkle));
        }
    }

    /// <summary>The Earth seen from the moon.</summary>
    private static void DrawEarth(Renderer renderer, Vector2 center)
    {
        renderer.FillCircle(center, 52f, new Color(80, 150, 255) * 0.25f);
        renderer.FillCircle(center, 46f, new Color(50, 110, 220));
        renderer.FillEllipse(center + new Vector2(-12f, -8f), 18f, 12f, new Color(80, 180, 90), 0.4f);
        renderer.FillEllipse(center + new Vector2(16f, 14f), 14f, 9f, new Color(80, 180, 90), -0.3f);
        renderer.FillEllipse(center + new Vector2(4f, -30f), 22f, 5f, Color.White * 0.8f);
    }

    /// <summary>The sea along the horizon, with sparkling waves.</summary>
    private static void DrawSea(Renderer renderer, float cameraLeft, float time, Color color)
    {
        renderer.FillRect(0f, 470f, 1280f, 170f, color);
        DrawLayer(renderer, cameraLeft + time * 20f, 0.25f, 90f, (x, h) =>
            renderer.FillRect(x, 490f + h % 120, 30f + h % 30, 3f, Color.White * 0.5f));
    }

    /// <summary>A palm tree on a little dune.</summary>
    private static void DrawPalm(Renderer renderer, float x, int h, SceneryPalette palette)
    {
        renderer.FillDome(new Vector2(x, 640f), 90f, 30f, palette.Near);
        if (h % 2 != 0)
        {
            return;
        }

        var top = new Vector2(x + 18f, 470f + h % 50);
        renderer.DrawLine(new Vector2(x, 625f), top, new Color(150, 110, 70), 9f);
        foreach (var angle in new[] { -2.6f, -2.0f, -1.1f, -0.5f, 0.1f })
        {
            var tip = top + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 48f;
            renderer.FillEllipse((top + tip) / 2f, 28f, 6f, new Color(60, 150, 70), angle);
        }
    }

    /// <summary>A background tree: trunk and round crown.</summary>
    private static void DrawTree(Renderer renderer, float x, int h, Color color)
    {
        var height = 90f + h % 80;
        renderer.FillRect(x - 6f, 640f - height * 0.5f, 12f, height * 0.5f, new Color(110, 80, 50));
        renderer.FillCircle(new Vector2(x, 640f - height * 0.6f), 36f + h % 18, color);
    }

    /// <summary>A background tower (skyline), with a few lit windows.</summary>
    private static void DrawTower(Renderer renderer, float x, float top, float width, Color color, Color windows, int h)
    {
        renderer.FillRect(x, top, width * (0.7f + h % 30 / 100f), 640f - top, color);
        if (windows.A == 0)
        {
            return;
        }

        for (var row = 0; row < 8; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                if (Hash(h + row * 7 + column) % 3 == 0)
                {
                    renderer.FillRect(x + 10f + column * 28f, top + 14f + row * 26f, 12f, 12f, windows);
                }
            }
        }
    }

    /// <summary>Domes and antennas of the moon base, in the background.</summary>
    private static void DrawMoonBase(Renderer renderer, float x, int h, SceneryPalette palette, float time)
    {
        if (h % 3 == 0)
        {
            renderer.FillDome(new Vector2(x, 640f), 70f, 60f, palette.Near);
            renderer.FillDome(new Vector2(x, 640f), 54f, 46f, palette.Near * 0.8f);
        }
        else
        {
            renderer.FillRect(x - 3f, 520f, 6f, 120f, palette.Near);
            var blink = (int)(time * 2f + h) % 2 == 0 ? new Color(255, 80, 80) : new Color(120, 40, 40);
            renderer.FillCircle(new Vector2(x, 518f), 5f, blink);
        }
    }

    /// <summary>Park pillar: a trimmed hedge tower with a rounded top.</summary>
    private static void DrawHedge(Renderer renderer, float x, float top, float w, float h, SceneryPalette palette)
    {
        renderer.FillRect(x, top + 16f, w, h - 16f, palette.Hanging);
        renderer.FillDome(new Vector2(x + w / 2f, top + 17f), w / 2f, 17f, palette.Hanging);
        for (var y = top + 30f; y < top + h - 10f; y += 34f)
        {
            renderer.FillEllipse(new Vector2(x + w * 0.3f, y), 12f, 8f, palette.HangingDetail);
            renderer.FillEllipse(new Vector2(x + w * 0.7f, y + 17f), 12f, 8f, palette.HangingDetail);
        }

        renderer.FillRect(x + w / 2f - 14f, top + h - 22f, 28f, 22f, palette.Pillar);
    }

    /// <summary>Park hanging block: a mass of leaves from a giant branch.</summary>
    private static void DrawCanopy(Renderer renderer, float x, float top, float w, float h, SceneryPalette palette)
    {
        renderer.FillRect(x, top, w, h - 16f, palette.Hanging);
        renderer.FillEllipse(new Vector2(x + w / 2f, top + h - 16f), w / 2f, 16f, palette.Hanging);
        renderer.FillRect(x + w / 2f - 8f, top, 16f, h * 0.6f, palette.Pillar);
        for (var y = top + 20f; y < top + h - 20f; y += 36f)
        {
            renderer.FillEllipse(new Vector2(x + w * 0.25f, y), 13f, 9f, palette.HangingDetail);
            renderer.FillEllipse(new Vector2(x + w * 0.75f, y + 18f), 13f, 9f, palette.HangingDetail);
        }
    }

    /// <summary>A building with a grid of windows; at night some of them are lit.</summary>
    private static void DrawBuilding(Renderer renderer, float x, float top, float w, float h, SceneryPalette palette, int variant, bool lit)
    {
        renderer.FillRect(x, top, w, h, palette.Pillar);
        renderer.FillRect(x - 0f, top, w, 8f, Color.Lerp(palette.Pillar, Color.White, 0.25f));
        for (var y = top + 18f; y < top + h - 24f; y += 30f)
        {
            for (var column = 0; column < 3; column++)
            {
                var on = !lit || Hash(variant + (int)y * 3 + column) % 3 != 0;
                var color = on ? palette.PillarDetail : Color.Lerp(palette.Pillar, Color.Black, 0.3f);
                renderer.FillRect(x + 12f + column * 26f, y, 18f, 16f, lit && on ? palette.Glow * 0.85f : color);
            }
        }
    }

    /// <summary>Downtown hanging block: a steel girder on a crane cable, with hazard stripes.</summary>
    private static void DrawGirder(Renderer renderer, float x, float top, float w, float h, SceneryPalette palette)
    {
        renderer.FillRect(x, top, w, h, palette.Hanging);
        for (var y = top; y < top + h - 20f; y += 40f)
        {
            renderer.DrawLine(new Vector2(x + 4f, y + 4f), new Vector2(x + w - 4f, y + 36f), palette.HangingDetail, 4f);
            renderer.DrawLine(new Vector2(x + w - 4f, y + 4f), new Vector2(x + 4f, y + 36f), palette.HangingDetail, 4f);
        }

        // Hazard stripes along the bottom edge: the edge the bird must clear.
        renderer.FillRect(x, top + h - 14f, w, 14f, palette.HangingDetail);
        for (var i = 0; i < w / 16f; i++)
        {
            renderer.FillRotatedRect(new Vector2(x + 8f + i * 16f, top + h - 7f), 7f, 16f, palette.Hanging, 0.6f);
        }
    }

    /// <summary>Beach pillar: a striped lighthouse with a blinking lamp.</summary>
    private static void DrawLighthouse(Renderer renderer, float x, float top, float w, float h, SceneryPalette palette, float time)
    {
        renderer.FillRect(x, top + 24f, w, h - 24f, palette.Pillar);
        for (var y = top + 50f; y < top + h; y += 60f)
        {
            renderer.FillRect(x, y, w, 26f, palette.PillarDetail);
        }

        renderer.FillRect(x + 8f, top + 6f, w - 16f, 22f, new Color(60, 60, 70));
        var lamp = (int)(time * 2f) % 2 == 0 ? palette.Glow : palette.Glow * 0.5f;
        renderer.FillRect(x + 14f, top + 10f, w - 28f, 14f, lamp);
        renderer.FillRect(x + 4f, top, w - 8f, 8f, palette.PillarDetail);
    }

    /// <summary>Beach hanging block: a striped banner pulled by an (unseen) plane.</summary>
    private static void DrawBanner(Renderer renderer, float x, float top, float w, float h, SceneryPalette palette)
    {
        for (var y = top; y < top + h; y += 28f)
        {
            var stripe = (int)((y - top) / 28f) % 2 == 0 ? palette.Hanging : palette.HangingDetail;
            renderer.FillRect(x, y, w, MathF.Min(28f, top + h - y), stripe);
        }

        renderer.FillRect(x, top + h - 4f, w, 4f, Color.White);
    }

    /// <summary>Stormy hanging block: a heavy dark cloud with a puffy bottom.</summary>
    private static void DrawStormCloud(Renderer renderer, float x, float top, float w, float h, SceneryPalette palette)
    {
        renderer.FillRect(x, top, w, h - 14f, palette.Hanging);
        foreach (var fraction in new[] { 0.2f, 0.5f, 0.8f })
        {
            renderer.FillEllipse(new Vector2(x + w * fraction, top + h - 14f), w * 0.22f, 14f, palette.Hanging);
        }

        renderer.FillEllipse(new Vector2(x + w * 0.35f, top + h - 40f), w * 0.3f, 18f, palette.HangingDetail * 0.6f);
    }

    /// <summary>Moon pillar: a metal pylon with panels and a warning light.</summary>
    private static void DrawPylon(Renderer renderer, float x, float top, float w, float h, SceneryPalette palette, float time)
    {
        renderer.FillRect(x, top, w, h, palette.Pillar);
        for (var y = top + 20f; y < top + h - 20f; y += 44f)
        {
            renderer.FillRect(x + 10f, y, w - 20f, 30f, Color.Lerp(palette.Pillar, Color.Black, 0.18f));
        }

        var blink = (int)(time * 3f) % 2 == 0 ? palette.PillarDetail : palette.PillarDetail * 0.3f;
        renderer.FillRect(x + w / 2f - 8f, top + 4f, 16f, 8f, blink);
    }

    /// <summary>Moon hanging block: a station module with solar panels.</summary>
    private static void DrawModule(Renderer renderer, float x, float top, float w, float h, SceneryPalette palette, float time)
    {
        renderer.FillRect(x, top, w, h, palette.Hanging);
        for (var y = top + 16f; y < top + h - 40f; y += 52f)
        {
            renderer.FillRect(x + 6f, y, w - 12f, 36f, palette.HangingDetail);
            renderer.FillRect(x + w / 2f - 1f, y, 2f, 36f, palette.Hanging);
        }

        renderer.FillRect(x, top + h - 10f, w, 10f, Color.Lerp(palette.Hanging, Color.White, 0.3f));
        var blink = (int)(time * 2f) % 2 == 0 ? new Color(80, 255, 120) : new Color(30, 90, 50);
        renderer.FillCircle(new Vector2(x + 12f, top + h - 18f), 3f, blink);
    }

    /// <summary>A walking person; the scenery decides the outfit (swimsuit, umbrella, space suit...).</summary>
    private static void DrawPerson(Renderer renderer, float x, float ground, Target target, Scenery scenery, float facing, float step, float time)
    {
        var vip = target.Kind == TargetKind.Vip;
        var variant = target.Variant;
        var height = target.Height;
        var shirt = vip ? new Color(30, 30, 40) : Shirts[variant % Shirts.Length];
        var skin = Skins[variant / 7 % Skins.Length];
        var legs = vip ? new Color(30, 30, 40) : new Color(60, 70, 110);
        var shocked = target.IsSplatted && target.SinceSplat < 0.8f;

        if (scenery == Scenery.Moon)
        {
            shirt = vip ? new Color(110, 220, 110) : Color.White;
            legs = vip ? new Color(90, 200, 90) : new Color(220, 220, 225);
            skin = vip ? new Color(130, 240, 130) : new Color(40, 60, 90);
        }
        else if (scenery == Scenery.Beach && !vip)
        {
            shirt = skin;
            legs = Shirts[variant % Shirts.Length];
        }

        var hipY = ground - height * 0.42f;
        var shoulderY = ground - height * 0.78f;

        // Legs swing in opposite directions while walking.
        renderer.FillRotatedRect(new Vector2(x - 4f + step * 3f, (hipY + ground) / 2f), 6f, ground - hipY, legs, step * 0.25f);
        renderer.FillRotatedRect(new Vector2(x + 4f - step * 3f, (hipY + ground) / 2f), 6f, ground - hipY, legs, -step * 0.25f);
        renderer.FillRect(x - 10f, shoulderY, 20f, hipY - shoulderY + 2f, shirt);

        // Arms: down and swinging, or up in shock after a hit.
        foreach (var side in new[] { -1f, 1f })
        {
            var arm = shocked
                ? new Vector2(x + side * 13f, shoulderY - 6f)
                : new Vector2(x + side * 12f - step * 2f * side, shoulderY + 12f);
            renderer.FillRotatedRect(arm, 5f, 18f, shirt, shocked ? side * 0.5f : 0f);
        }

        var head = new Vector2(x + facing * 1f, shoulderY - 9f);
        renderer.FillCircle(head, 9f, skin);

        if (scenery == Scenery.Moon && !vip)
        {
            renderer.FillCircle(head, 11f, Color.White * 0.9f);
            renderer.FillEllipse(head + new Vector2(facing * 3f, 0f), 6f, 5f, new Color(60, 120, 200));
        }
        else if (scenery == Scenery.Moon)
        {
            renderer.DrawLine(head + new Vector2(-4f, -8f), head + new Vector2(-7f, -18f), skin, 2f);
            renderer.DrawLine(head + new Vector2(4f, -8f), head + new Vector2(7f, -18f), skin, 2f);
            renderer.FillCircle(head + new Vector2(-7f, -18f), 2.5f, new Color(255, 230, 90));
            renderer.FillCircle(head + new Vector2(7f, -18f), 2.5f, new Color(255, 230, 90));
        }
        else
        {
            renderer.FillCircle(head + new Vector2(facing * 4f, -2f), 1.5f, Color.Black);
        }

        if (vip && scenery != Scenery.Moon)
        {
            // Top hat, gold chain and a glint: clearly someone important.
            renderer.FillRect(head.X - 9f, head.Y - 10f, 18f, 3f, Color.Black);
            renderer.FillRect(head.X - 6f, head.Y - 22f, 12f, 13f, Color.Black);
            renderer.FillRect(x - 6f, shoulderY + 6f, 12f, 2f, new Color(255, 205, 50));
            if ((int)(time * 3f) % 3 == 0)
            {
                renderer.FillRotatedRect(head + new Vector2(10f, -18f), 7f, 1.5f, Color.White, 0.8f);
                renderer.FillRotatedRect(head + new Vector2(10f, -18f), 7f, 1.5f, Color.White, -0.8f);
            }
        }
        else if (scenery == Scenery.StormyNight)
        {
            // An umbrella. It does not protect from anything; it only looks responsible.
            var umbrella = Shirts[(variant + 3) % Shirts.Length];
            renderer.DrawLine(new Vector2(x + 10f, shoulderY + 10f), new Vector2(x + 10f, head.Y - 20f), new Color(50, 50, 50), 2f);
            renderer.FillDome(new Vector2(x + 10f, head.Y - 16f), 24f, 14f, umbrella);
        }
        else if (scenery == Scenery.Beach)
        {
            renderer.FillEllipse(head + new Vector2(0f, -6f), 14f, 3f, new Color(240, 220, 150));
            renderer.FillDome(head + new Vector2(0f, -6f), 8f, 6f, new Color(240, 220, 150));
        }
        else if (variant % 3 == 0)
        {
            renderer.FillDome(head + new Vector2(0f, -3f), 9f, 7f, new Color(70, 50, 40));
        }
    }

    /// <summary>A car (a rover on the moon), with bouncing wheels.</summary>
    private static void DrawCar(Renderer renderer, float x, float ground, Target target, Scenery scenery, float step)
    {
        var w = target.Width;
        var bounce = MathF.Abs(step) * 1.5f;
        var paint = scenery == Scenery.Moon ? new Color(210, 210, 220) : CarPaints[target.Variant % CarPaints.Length];
        var bodyTop = ground - target.Height + 14f - bounce;

        renderer.FillRect(x - w / 2f, bodyTop, w, target.Height - 26f, paint);
        if (scenery == Scenery.Moon)
        {
            renderer.FillRect(x - 14f, bodyTop - 12f, 28f, 12f, new Color(70, 90, 130));
            renderer.DrawLine(new Vector2(x + 30f, bodyTop), new Vector2(x + 38f, bodyTop - 24f), Color.White, 2f);
            renderer.FillCircle(new Vector2(x + 38f, bodyTop - 26f), 4f, new Color(255, 80, 80));
        }
        else
        {
            renderer.FillRect(x - w * 0.28f, bodyTop - 14f, w * 0.5f, 16f, paint);
            renderer.FillRect(x - w * 0.24f, bodyTop - 11f, w * 0.18f, 10f, new Color(180, 220, 240));
            renderer.FillRect(x - w * 0.02f, bodyTop - 11f, w * 0.18f, 10f, new Color(180, 220, 240));
            var lightX = target.VelocityX < 0f ? x - w / 2f : x + w / 2f - 6f;
            renderer.FillRect(lightX, bodyTop + 4f, 6f, 6f, new Color(255, 240, 160));
        }

        foreach (var side in new[] { -0.3f, 0.3f })
        {
            var wheel = new Vector2(x + side * w, ground - 11f);
            renderer.FillCircle(wheel, 11f, new Color(30, 30, 34));
            renderer.FillCircle(wheel, 4.5f, new Color(170, 170, 178));
        }
    }

    /// <summary>A statue on a pedestal (a flag and dish on the moon).</summary>
    private static void DrawStatue(Renderer renderer, float x, float ground, Target target, Scenery scenery)
    {
        var w = target.Width;
        var stone = scenery == Scenery.Moon ? new Color(170, 170, 180) : new Color(150, 160, 150);
        var dark = Color.Lerp(stone, Color.Black, 0.25f);
        var top = ground - target.Height;

        renderer.FillRect(x - w / 2f, ground - 34f, w, 34f, dark);
        renderer.FillRect(x - w / 2f - 4f, ground - 38f, w + 8f, 6f, stone);

        if (scenery == Scenery.Moon)
        {
            // The flag of the moon pigeons: a white banner with a gray pigeon.
            renderer.FillRect(x - 2f, top, 4f, target.Height - 38f, Color.White);
            renderer.FillRect(x + 2f, top, 32f, 22f, new Color(240, 240, 250));
            renderer.FillEllipse(new Vector2(x + 17f, top + 12f), 7f, 5f, new Color(130, 136, 150));
            renderer.FillCircle(new Vector2(x + 23f, top + 8f), 3.5f, new Color(130, 136, 150));
            return;
        }

        // A proud figure with a raised arm (pointing at the sky, which seems unwise).
        renderer.FillRect(x - 10f, top + 22f, 20f, target.Height - 60f, stone);
        renderer.FillCircle(new Vector2(x, top + 13f), 11f, stone);
        renderer.FillRotatedRect(new Vector2(x + 14f, top + 14f), 6f, 26f, stone, 0.5f);
        renderer.FillRect(x - 12f, top + 40f, 6f, 20f, stone);
    }
}
