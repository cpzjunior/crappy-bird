using System;
using Microsoft.Xna.Framework;
using CrappyBird.Core;
using CrappyBird.Localization;
using CrappyBird.Rendering;

namespace CrappyBird.Scenes;

/// <summary>
/// The heads-up display of a flight: score, distance, combo, belly, the rival or the personal
/// best, the progress to the finish line, the wind, the countdown and status messages.
/// It only reads the flight; it never changes it.
/// </summary>
public sealed class FlightHud
{
    private const float PanelHeight = 78f;
    private const float GoSeconds = 0.8f;

    /// <summary>Background of the controls hint: near-black, mostly opaque.</summary>
    private static readonly Color HintPanel = new Color(12, 12, 20) * 0.8f;

    /// <summary>Text of the controls hint: a bright yellow that reads on the dark panel.</summary>
    private static readonly Color HintText = new(255, 214, 64);

    private readonly GameServices _services;
    private readonly FlightSetup _setup;
    private readonly int _personalBest;
    private float _bellyFlash;
    private float _playerPulse;
    private float _rivalPulse;

    /// <summary>Creates the HUD of a flight.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">The flight's setup (rival, caption).</param>
    /// <param name="personalBest">Best free flight score of the scenery (0 in duels).</param>
    public FlightHud(GameServices services, FlightSetup setup, int personalBest)
    {
        _services = services;
        _setup = setup;
        _personalBest = personalBest;
    }

    private Localizer Text => _services.Localizer;

    /// <summary>Makes the belly blink red: the player tried to drop with an empty belly.</summary>
    public void FlashBelly() => _bellyFlash = 1f;

    /// <summary>Makes a score grow for a moment after a hit.</summary>
    /// <param name="flyerIndex">Whose score.</param>
    public void Pulse(int flyerIndex)
    {
        if (flyerIndex == 0)
        {
            _playerPulse = 1f;
        }
        else
        {
            _rivalPulse = 1f;
        }
    }

    /// <summary>Fades the flashes.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds)
    {
        _bellyFlash = MathF.Max(0f, _bellyFlash - 2f * deltaSeconds);
        _playerPulse = MathF.Max(0f, _playerPulse - 4f * deltaSeconds);
        _rivalPulse = MathF.Max(0f, _rivalPulse - 4f * deltaSeconds);
    }

    /// <summary>Draws the HUD over the world.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="flight">The flight.</param>
    /// <param name="spectating">True while the player watches the rival after crashing.</param>
    public void Draw(Renderer renderer, Flight flight, bool spectating)
    {
        var theme = renderer.Theme;
        renderer.FillRect(0f, 0f, 1280f, PanelHeight, theme.Panel * 0.6f);

        var player = flight.Player;
        var scoreScale = 0.38f + 0.06f * _playerPulse;
        renderer.DrawText(renderer.ScoreFont, player.Score.ToString(Text.Culture), new Vector2(24f, 2f), _services.PlayerColor, TextAlign.Left, scoreScale);
        var meters = (int)(player.Distance / FlightWorld.UnitsPerMeter);
        renderer.DrawText(renderer.UiFont, Text.Format("flight.meters", meters), new Vector2(26f, 50f), theme.TextDim, TextAlign.Left, 0.6f);

        DrawCombo(renderer, player);
        DrawBelly(renderer, flight, player);
        DrawRightSide(renderer, flight);
        DrawCenter(renderer, flight);
        DrawMessages(renderer, flight, spectating);
    }

    /// <summary>"COMBO x3": the multiplier the next hit will get.</summary>
    private void DrawCombo(Renderer renderer, Flyer player)
    {
        if (player.Combo < 1)
        {
            return;
        }

        var next = Scoring.ComboMultiplier(player.Combo);
        renderer.DrawText(renderer.UiFont, Text.Format("flight.combo", next), new Vector2(190f, 12f), renderer.Theme.Accent, TextAlign.Left, 0.75f);
    }

    /// <summary>The belly: one bomb icon per bomb left (or "unlimited").</summary>
    private void DrawBelly(Renderer renderer, Flight flight, Flyer player)
    {
        const float x = 190f;
        const float y = 56f;
        var rules = flight.Rules;
        var flash = _bellyFlash > 0f && (int)(_bellyFlash * 8f) % 2 == 0;

        if (rules.UnlimitedAmmo)
        {
            BirdArt.DrawBomb(renderer, new Vector2(x + 8f, y), _services.PlayerLook.Bomb, 0f);
            renderer.DrawText(renderer.UiFont, Text.Get("flight.unlimited"), new Vector2(x + 24f, y - 10f), renderer.Theme.TextDim, TextAlign.Left, 0.55f);
            return;
        }

        for (var i = 0; i < rules.AmmoCapacity; i++)
        {
            var center = new Vector2(x + 8f + i * 22f, y);
            if (i < player.Ammo)
            {
                BirdArt.DrawBomb(renderer, center, _services.PlayerLook.Bomb, 0f);
            }
            else
            {
                renderer.FillEllipse(center, 6f, 7.5f, (flash ? renderer.Theme.Bad : renderer.Theme.TextDim) * 0.35f);
            }
        }
    }

    /// <summary>The rival's name and score in a duel; the personal best in a free flight.</summary>
    private void DrawRightSide(Renderer renderer, Flight flight)
    {
        var theme = renderer.Theme;
        if (_setup.Rival is { } rival && flight.Flyers.Count > 1)
        {
            var flyer = flight.Flyers[1];
            var scale = 0.38f + 0.06f * _rivalPulse;
            renderer.DrawText(renderer.ScoreFont, flyer.Score.ToString(Text.Culture), new Vector2(1256f, 2f), theme.Rival, TextAlign.Right, scale);
            var status = flyer.Status switch
            {
                FlyerStatus.Crashed => $"{rival.Name}  ·  {Text.Get("flight.crashed")}",
                FlyerStatus.Finished => $"{rival.Name}  ·  {Text.Get("flight.finished")}",
                _ => rival.Name,
            };
            renderer.DrawText(renderer.UiFont, status, new Vector2(1254f, 50f), theme.Rival * 0.85f, TextAlign.Right, 0.55f);
            return;
        }

        if (_setup.IsFreeFlight && _personalBest > 0)
        {
            renderer.DrawText(renderer.UiFont, Text.Format("flight.best", _personalBest), new Vector2(1254f, 14f), theme.TextDim, TextAlign.Right, 0.7f);
            if (flight.Player.Score > _personalBest)
            {
                renderer.DrawText(renderer.UiFont, Text.Get("flight.newRecord"), new Vector2(1254f, 46f), theme.Good, TextAlign.Right, 0.6f);
            }
        }
    }

    /// <summary>Caption, then the progress to the finish line (duels) and the wind.</summary>
    private void DrawCenter(Renderer renderer, Flight flight)
    {
        var theme = renderer.Theme;
        if (_setup.Caption is { } caption)
        {
            renderer.DrawText(renderer.UiFont, caption, new Vector2(640f, 6f), theme.TextDim, TextAlign.Center, 0.55f);
        }

        if (flight.Rules.HasFinishLine)
        {
            // Progress bar: where each bird is between the start and the finish line.
            const float left = 470f;
            const float width = 340f;
            const float y = 40f;
            renderer.FillRect(left, y, width, 6f, theme.TextDim * 0.4f);
            renderer.FillRect(left + width - 3f, y - 6f, 6f, 18f, Color.White);
            for (var i = flight.Flyers.Count - 1; i >= 0; i--)
            {
                var progress = Math.Clamp(flight.Flyers[i].Distance / flight.FinishX, 0f, 1f);
                var color = i == 0 ? _services.PlayerColor : theme.Rival;
                renderer.FillCircle(new Vector2(left + width * progress, y + 3f), i == 0 ? 8f : 6f, color);
            }
        }

        if (flight.Rules.WindStrength > 0f)
        {
            DrawWind(renderer, flight.WindSpeed, flight.Rules.WindStrength);
        }
    }

    /// <summary>A wind sock: an arrow whose length and direction follow the wind.</summary>
    private void DrawWind(Renderer renderer, float wind, float strength)
    {
        var center = new Vector2(640f, 64f);
        var length = 60f * Math.Clamp(MathF.Abs(wind) / strength, 0.05f, 1f);
        var direction = MathF.Sign(wind) == 0 ? 1f : MathF.Sign(wind);
        var color = renderer.Theme.Text * 0.85f;
        var tip = center + new Vector2(direction * length / 2f, 0f);
        renderer.DrawLine(center - new Vector2(direction * length / 2f, 0f), tip, color, 3f);
        renderer.DrawLine(tip, tip + new Vector2(-direction * 8f, -6f), color, 3f);
        renderer.DrawLine(tip, tip + new Vector2(-direction * 8f, 6f), color, 3f);
        renderer.DrawText(renderer.UiFont, Text.Get("flight.wind"), new Vector2(center.X - 80f, center.Y - 9f), renderer.Theme.TextDim, TextAlign.Right, 0.45f);
    }

    /// <summary>
    /// The controls hint shown during the countdown. It sits on its own dark panel with bright
    /// yellow text, fixed for every theme, because the sky behind it changes with each scenery
    /// (light in the park, black on a stormy night) and must never decide whether it can be read.
    /// </summary>
    private void DrawControlsHint(Renderer renderer)
    {
        const float scale = 0.8f;
        const float maxWidth = 1000f;
        const float top = 470f;
        const float padding = 14f;

        var hint = Text.Get($"control.help.{_services.Settings.Control.ToString().ToLowerInvariant()}");
        var font = renderer.UiFont;
        var lines = Renderer.WrapLines(font, hint, maxWidth, scale);
        var width = 0f;
        foreach (var line in lines)
        {
            width = MathF.Max(width, renderer.MeasureWidth(font, line, scale));
        }

        var height = lines.Count * font.LineSpacing * scale;
        var panel = new Rectangle(
            (int)(640f - width / 2f - padding * 1.5f),
            (int)(top - padding),
            (int)(width + padding * 3f),
            (int)(height + padding * 2f));
        renderer.FillRect(panel, HintPanel);
        renderer.DrawRectOutline(panel, HintText * 0.6f, 2);
        renderer.DrawWrapped(font, hint, 640f, top, maxWidth, HintText, scale);
    }

    /// <summary>Countdown, "GO!", spectating banner and the end-of-flight message.</summary>
    private void DrawMessages(Renderer renderer, Flight flight, bool spectating)
    {
        var theme = renderer.Theme;
        if (flight.Phase == FlightPhase.Countdown)
        {
            var number = (int)MathF.Ceiling(Flight.CountdownSeconds - flight.PhaseElapsed);
            DrawBig(renderer, number.ToString(Text.Culture), theme.Text);
            DrawControlsHint(renderer);
            return;
        }

        if (flight.Phase == FlightPhase.Flying && flight.PhaseElapsed < GoSeconds && flight.Time < GoSeconds)
        {
            DrawBig(renderer, Text.Get("flight.go"), theme.Accent);
        }

        if (spectating)
        {
            renderer.FillRect(0f, 640f, 1280f, 50f, theme.Panel * 0.8f);
            var name = _setup.Rival?.Name ?? string.Empty;
            renderer.DrawText(renderer.UiFont, Text.Format(_services.HintKey("flight.spectating"), name), new Vector2(640f, 652f), theme.Text, TextAlign.Center, 0.65f);
        }

        if (flight.Phase == FlightPhase.Over && flight.Result is { } result)
        {
            var message = result.WinnerIndex switch
            {
                0 => Text.Get("flight.youWin"),
                1 => Text.Get("flight.youLose"),
                _ => result.Player.Finished ? Text.Get("flight.finished") : Text.Get("flight.over"),
            };
            var color = result.WinnerIndex == 1 ? theme.Bad : theme.Accent;
            DrawBig(renderer, message, color);
        }
    }

    /// <summary>A big centered word with a shadow.</summary>
    private static void DrawBig(Renderer renderer, string text, Color color)
    {
        renderer.DrawTextCentered(renderer.TitleFont, text, new Vector2(643f, 323f), Color.Black * 0.45f, 1.2f);
        renderer.DrawTextCentered(renderer.TitleFont, text, new Vector2(640f, 320f), color, 1.2f);
    }
}
