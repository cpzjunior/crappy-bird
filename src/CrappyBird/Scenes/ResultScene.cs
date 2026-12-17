using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using CrappyBird.Core.Career;
using CrappyBird.Core.Events;
using CrappyBird.Rendering;
using CrappyBird.UI;

namespace CrappyBird.Scenes;

/// <summary>A button of the result screen: translation key and the scene it leads to.</summary>
/// <param name="LabelKey">Translation key of the label.</param>
/// <param name="Next">Builds the scene to show.</param>
public sealed record ResultAction(string LabelKey, Func<IScene> Next);

/// <summary>Career information shown under the numbers: what the rival said and the reputation earned.</summary>
/// <param name="RivalName">Name of the rival.</param>
/// <param name="Quote">The rival's line after the duel (already translated).</param>
/// <param name="Reputation">Reputation earned, item by item.</param>
/// <param name="TotalReputation">Reputation after the duel.</param>
/// <param name="RankBefore">Rank before the duel, to announce a promotion.</param>
public sealed record CareerResult(string RivalName, string Quote, ReputationGain Reputation, int TotalReputation, CareerRank RankBefore);

/// <summary>
/// Shows how a flight went: who won (or whether it was a record), the numbers of each bird,
/// the coins earned and, in the career, the rival's words and the reputation earned.
/// </summary>
public sealed class ResultScene : Scene
{
    private const float RowHeight = 30f;

    private readonly FlightOver _result;
    private readonly FlightReward _reward;
    private readonly CareerResult? _career;
    private readonly Menu _menu;

    /// <summary>Creates the result screen.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="result">Outcome of the flight.</param>
    /// <param name="reward">Coins earned and record status.</param>
    /// <param name="actions">Buttons to offer (e.g. fly again, menu, continue).</param>
    /// <param name="career">Career details, or null for a free flight.</param>
    public ResultScene(GameServices services, FlightOver result, FlightReward reward, IReadOnlyList<ResultAction> actions, CareerResult? career = null)
        : base(services)
    {
        _result = result;
        _reward = reward;
        _career = career;
        var firstAction = actions[0];
        _menu = new Menu { Top = career is null ? 470f : 600f, RowHeight = 54f, OnBack = () => Services.Scenes.Switch(firstAction.Next()) };

        foreach (var action in actions)
        {
            _menu.Add(new ButtonItem(() => Text.Get(action.LabelKey), () => Services.Scenes.Switch(action.Next())));
        }
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        var theme = renderer.Theme;

        var (title, color) = Headline(theme);
        ScreenDrawing.DrawShadowedText(renderer, renderer.TitleFont, title, new Vector2(640f, 24f), color, 0.9f);
        renderer.DrawText(renderer.UiFont, Ending(_result.Player), new Vector2(640f, 100f), theme.TextDim, TextAlign.Center, 0.75f);

        var bottom = DrawTable(renderer, 140f);

        var coins = Text.Format("result.coins", _reward.Coins, Services.Shop.Coins);
        renderer.DrawText(renderer.UiFont, coins, new Vector2(640f, bottom + 8f), theme.Accent, TextAlign.Center, 0.8f);

        if (_career is not null)
        {
            DrawCareer(renderer, _career, bottom + 50f);
        }

        _menu.Draw(renderer);
    }

    /// <summary>The big title: victory or defeat in a duel; record or plain end in a free flight.</summary>
    private (string Text, Color Color) Headline(Theme theme)
    {
        if (_result.WinnerIndex is { } winner)
        {
            return winner == 0
                ? (Text.Get("result.won"), theme.Accent)
                : (Text.Get("result.lost"), theme.Rival);
        }

        return _reward.NewRecord
            ? (Text.Get("result.record"), theme.Good)
            : (Text.Get("result.over"), theme.Text);
    }

    /// <summary>How the player's flight ended: finish line or what they crashed into.</summary>
    private string Ending(FlyerResult player) =>
        player.Crash is { } cause ? Text.Get($"crash.{cause}") : Text.Get("result.finishedLine");

    /// <summary>One row per statistic; a second column for the rival in a duel.</summary>
    /// <returns>Y below the table.</returns>
    private float DrawTable(Renderer renderer, float top)
    {
        var theme = renderer.Theme;
        var duel = _result.Flyers.Count > 1;
        var labelX = duel ? 330f : 420f;
        var playerX = duel ? 790f : 860f;
        const float rivalX = 1010f;
        const float scale = 0.72f;

        if (duel)
        {
            renderer.DrawText(renderer.UiFont, Text.Get("result.you"), new Vector2(playerX, top), Services.PlayerColor, TextAlign.Right, scale);
            renderer.DrawText(renderer.UiFont, _career?.RivalName ?? string.Empty, new Vector2(rivalX, top), theme.Rival, TextAlign.Right, scale);
            top += RowHeight;
        }

        var rows = new (string Key, Func<FlyerResult, string> Value)[]
        {
            ("result.score", r => r.Score.ToString(Text.Culture)),
            ("result.distance", r => Text.Format("flight.meters", r.Meters)),
            ("result.hits", r => Text.Format("result.hitsValue", r.Hits, r.BombsDropped, (int)MathF.Round(r.Accuracy * 100f))),
            ("result.perfects", r => r.Perfects.ToString(Text.Culture)),
            ("result.bestCombo", r => r.BestCombo.ToString(Text.Culture)),
            ("result.crumbs", r => r.Crumbs.ToString(Text.Culture)),
        };

        foreach (var (key, value) in rows)
        {
            var emphasis = key == "result.score" ? 0.82f : scale;
            renderer.DrawText(renderer.UiFont, Text.Get(key), new Vector2(labelX, top), theme.TextDim, TextAlign.Left, scale);
            renderer.DrawText(renderer.UiFont, value(_result.Player), new Vector2(playerX, top), theme.Text, TextAlign.Right, emphasis);
            if (duel)
            {
                renderer.DrawText(renderer.UiFont, value(_result.Flyers[1]), new Vector2(rivalX, top), theme.Text, TextAlign.Right, emphasis);
            }

            top += RowHeight;
        }

        if (!duel && _reward.PreviousBest > 0)
        {
            renderer.DrawText(renderer.UiFont, Text.Format("result.previousBest", _reward.PreviousBest), new Vector2(640f, top + 2f), theme.TextDim, TextAlign.Center, 0.6f);
            top += RowHeight;
        }

        return top;
    }

    /// <summary>The rival's quote, the reputation earned and, if it happened, the new rank.</summary>
    private void DrawCareer(Renderer renderer, CareerResult career, float top)
    {
        var theme = renderer.Theme;
        var quote = $"\"{career.Quote}\" - {career.RivalName}";
        var height = renderer.DrawWrapped(renderer.UiFont, quote, 640f, top, 1000f, theme.Text, 0.7f);

        var gain = career.Reputation;
        var parts = new List<string>();
        if (gain.Victory > 0)
        {
            parts.Add(Text.Format("reputation.victory", gain.Victory));
        }

        if (gain.Sharpshooter > 0)
        {
            parts.Add(Text.Format("reputation.sharpshooter", gain.Sharpshooter));
        }

        if (gain.Title > 0)
        {
            parts.Add(Text.Format("reputation.title", gain.Title));
        }

        if (gain.Effort > 0)
        {
            parts.Add(Text.Format("reputation.effort", gain.Effort));
        }

        var lineY = top + height + 8f;
        renderer.DrawText(renderer.UiFont, Text.Format("reputation.gained", gain.Total, career.TotalReputation), new Vector2(640f, lineY), theme.Accent, TextAlign.Center, 0.75f);
        renderer.DrawText(renderer.UiFont, string.Join("  ·  ", parts), new Vector2(640f, lineY + 28f), theme.TextDim, TextAlign.Center, 0.6f);

        var rank = Reputation.RankOf(career.TotalReputation);
        if (rank != career.RankBefore)
        {
            renderer.DrawText(renderer.UiFont, Text.Format("reputation.promoted", Text.Get($"rank.{rank}")), new Vector2(640f, lineY + 52f), Services.PlayerColor, TextAlign.Center, 0.7f);
        }
    }
}
