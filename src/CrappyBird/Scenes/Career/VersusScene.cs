using Microsoft.Xna.Framework;
using CrappyBird.Core;
using CrappyBird.Core.Career;
using CrappyBird.Core.Shop;
using CrappyBird.Rendering;
using CrappyBird.UI;

namespace CrappyBird.Scenes.Career;

/// <summary>
/// The face-off before a career duel: who the rival is, how they fly, the special rule of the
/// duel and what they have to say. Champions get a gold frame.
/// </summary>
public sealed class VersusScene : Scene
{
    private static readonly Color Gold = new(250, 196, 60);

    private readonly Rival _rival;
    private readonly string _roundName;
    private readonly string _introKey;
    private readonly Menu _menu;
    private float _time;

    /// <summary>Creates the face-off screen.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="rival">The opponent.</param>
    /// <param name="roundName">Translated name of the round.</param>
    /// <param name="match">Scene of the duel itself.</param>
    /// <param name="back">Scene shown when going back (the bracket).</param>
    public VersusScene(GameServices services, Rival rival, string roundName, IScene match, IScene back)
        : base(services)
    {
        _rival = rival;
        _roundName = roundName;

        // Drawn once: picking in Draw would show a different line every frame.
        _introKey = CareerText.PickIntroKey(rival);
        _menu = new Menu { Top = 560f, Width = 520f, RowHeight = 50f, OnBack = () => Services.Scenes.Switch(back) }
            .Add(new ButtonItem(() => Text.Get("versus.play"), () => Services.Scenes.Switch(match)))
            .Add(new ButtonItem(() => Text.Get("bracket.back"), () => Services.Scenes.Switch(back)));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        var theme = renderer.Theme;
        var profile = Services.Career.Profile;

        renderer.DrawText(renderer.UiFont, _roundName, new Vector2(640f, 30f), theme.TextDim, TextAlign.Center, 0.8f);

        // Player on the left, rival on the right, "VS" in between.
        var rank = CareerText.RankName(Text, Services.Career.Rank);
        DrawCard(renderer, new Rectangle(80, 90, 440, 220), profile?.Name ?? Text.Get("result.you"), rank, Services.PlayerLook, Services.PlayerColor, null, facingRival: true);
        var frame = _rival.IsBoss ? Gold : (Color?)null;
        DrawCard(renderer, new Rectangle(760, 90, 440, 220), _rival.Name, Text.Get($"persona.{_rival.Persona}"), _rival.Look, theme.Rival, frame, facingRival: false);

        var pulse = 1f + 0.06f * System.MathF.Sin(_time * 4f);
        renderer.DrawTextCentered(renderer.TitleFont, "VS", new Vector2(640f, 200f), theme.Accent, pulse);

        var style = Text.Get($"persona.{_rival.Persona}.help");

        // How the rival flies, then (on its own line, translations can be long) the special rule.
        var details = _rival.IsBoss ? $"{Text.Get("versus.champion")}  ·  {style}" : style;
        renderer.DrawText(renderer.UiFont, details, new Vector2(640f, 330f), _rival.IsBoss ? Gold : theme.Text, TextAlign.Center, 0.8f);
        if (_rival.Modifier != FlightModifier.None)
        {
            var rule = Text.Format("bracket.rule", CareerText.ModifierName(Text, _rival.Modifier));
            renderer.DrawText(renderer.UiFont, rule, new Vector2(640f, 362f), theme.Accent, TextAlign.Center, 0.8f);
        }

        var quote = $"\"{Text.Get(_introKey)}\"";
        renderer.DrawWrapped(renderer.UiFont, quote, 640f, 410f, 940f, theme.Text, 0.85f);

        if (_rival.Modifier != FlightModifier.None)
        {
            ScreenDrawing.DrawFooter(renderer, Text.Get($"modifier.{_rival.Modifier}.help"), 520f);
        }

        _menu.Draw(renderer);
    }

    /// <summary>A name card: the pigeon in its outfit, its name and a subtitle.</summary>
    private void DrawCard(Renderer renderer, Rectangle area, string name, string subtitle, BirdLook look, Color color, Color? frame, bool facingRival)
    {
        renderer.FillRect(area, renderer.Theme.Panel);
        renderer.DrawRectOutline(area, frame ?? color * 0.5f, frame is null ? 2 : 4);

        // Pigeons always face right; the rival's card shows it from a little higher, glaring down.
        var tilt = facingRival ? -0.1f : 0.15f;
        var bob = System.MathF.Sin(_time * 3f + (facingRival ? 0f : 1.5f)) * 4f;
        BirdArt.DrawBird(renderer, new Vector2(area.Center.X, area.Y + 70f + bob), tilt, 1f, look, _time, 1f, 1.8f);

        renderer.DrawText(renderer.UiFont, name, new Vector2(area.Center.X, area.Y + 125f), color, TextAlign.Center);
        renderer.DrawText(renderer.UiFont, subtitle, new Vector2(area.Center.X, area.Y + 168f), renderer.Theme.TextDim, TextAlign.Center, 0.75f);
    }
}
