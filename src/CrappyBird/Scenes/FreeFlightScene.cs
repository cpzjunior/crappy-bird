using System;
using Microsoft.Xna.Framework;
using CrappyBird.Core;
using CrappyBird.Rendering;
using CrappyBird.Settings;
using CrappyBird.UI;

namespace CrappyBird.Scenes;

/// <summary>
/// Lets the player customize an endless solo flight. The choices are remembered (saved in the
/// settings) for next time; the best score of each scenery is shown as the goal to beat.
/// </summary>
public sealed class FreeFlightScene : Scene
{
    private static readonly bool[] OnOff = { false, true };

    private readonly IScene _returnTo;
    private readonly Menu _menu;
    private readonly MenuItem _speedUpItem;
    private readonly MenuItem _bombsItem;
    private readonly MenuItem _aimItem;
    private readonly MenuItem _modifierItem;

    /// <summary>Builds the setup menu.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="returnTo">Scene to go back to.</param>
    public FreeFlightScene(GameServices services, IScene returnTo)
        : base(services)
    {
        _returnTo = returnTo;
        var free = services.Settings.FreeFlight;

        _speedUpItem = Choice("free.speedUp", OnOff, () => free.SpeedUp, v => free.SpeedUp = v, OnOffText);
        _bombsItem = Choice("free.bombs", OnOff, () => free.UnlimitedBombs, v => free.UnlimitedBombs = v,
            v => Text.Get(v ? "free.bombs.unlimited" : "free.bombs.belly"));
        _aimItem = Choice("free.aimGuide", OnOff, () => free.AimGuide, v => free.AimGuide = v, OnOffText);
        _modifierItem = Choice("free.modifier", Enum.GetValues<FlightModifier>(), () => free.Modifier, v => free.Modifier = v,
            v => Text.Get($"modifier.{v}"));

        _menu = new Menu { Top = 100f, Width = 820f, RowHeight = 46f, TextScale = 0.88f, OnBack = GoBack }
            .Add(new ButtonItem(() => Text.Get("free.start"), Start))
            .Add(Choice("free.scenery", Enum.GetValues<Scenery>(), () => free.Scenery, v => free.Scenery = v,
                v => Text.Get($"scenery.{v}")))
            .Add(Choice("free.speed", Enum.GetValues<FlightSpeed>(), () => free.Speed, v => free.Speed = v,
                v => Text.Get($"speed.{v}")))
            .Add(_speedUpItem)
            .Add(Choice("free.gapSize", Enum.GetValues<SizeOption>(), () => free.GapSize, v => free.GapSize = v,
                v => Text.Get($"size.{v}")))
            .Add(_bombsItem)
            .Add(_aimItem)
            .Add(_modifierItem)
            .Add(new ButtonItem(() => Text.Get("free.back"), GoBack));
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
        ScreenDrawing.DrawTitle(renderer, Text.Get("free.title"), 14f);
        _menu.Draw(renderer);

        var free = Services.Settings.FreeFlight;
        var best = Services.Records.BestOf(free.Scenery);
        var bestLine = best > 0
            ? Text.Format("free.best", Text.Get($"scenery.{free.Scenery}"), best)
            : Text.Format("free.noBest", Text.Get($"scenery.{free.Scenery}"));
        renderer.DrawText(renderer.UiFont, bestLine, new Vector2(640f, 528f), renderer.Theme.Accent, TextAlign.Center, 0.75f);

        var help = _menu.Selected == _speedUpItem ? Text.Get("free.speedUp.help")
            : _menu.Selected == _bombsItem ? Text.Get("free.bombs.help")
            : _menu.Selected == _aimItem ? Text.Get("free.aimGuide.help")
            : _menu.Selected == _modifierItem ? Text.Get($"modifier.{free.Modifier}.help")
            : Text.Get("free.help");
        renderer.DrawWrapped(renderer.UiFont, help, 640f, 580f, 1160f, renderer.Theme.TextDim, 0.7f);

        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
    }

    /// <summary>Shortcut for a choice row that saves the settings after every change.</summary>
    private ChoiceItem<T> Choice<T>(string labelKey, T[] options, Func<T> get, Action<T> set, Func<T, string> format) =>
        new(() => Text.Get(labelKey), options, get, value => Change(() => set(value)), format);

    /// <summary>Applies a change and saves, so the choices survive a restart.</summary>
    private void Change(Action apply)
    {
        apply();
        Services.SaveSettings();
    }

    /// <summary>"On" or "Off" in the current language.</summary>
    private string OnOffText(bool value) => Text.Get(value ? "options.on" : "options.off");

    /// <summary>Starts the flight; afterwards the result screen offers another one with the same setup.</summary>
    private void Start() => Services.Scenes.Switch(new FlightScene(Services, CreateSetup()));

    /// <summary>A setup with the current choices and a new course.</summary>
    private FlightSetup CreateSetup()
    {
        var free = Services.Settings.FreeFlight;
        var caption = free.Modifier == FlightModifier.None
            ? Text.Get($"scenery.{free.Scenery}")
            : $"{Text.Get($"scenery.{free.Scenery}")}  ·  {Text.Get($"modifier.{free.Modifier}")}";

        return new FlightSetup(
            free.ToRules(),
            free.Scenery,
            GameServices.NewSeed(),
            Rival: null,
            caption,
            IsFreeFlight: true,
            (result, reward) => new ResultScene(Services, result, reward, new[]
            {
                new ResultAction("result.again", () => new FlightScene(Services, CreateSetup())),
                new ResultAction("free.title", () => this),
                new ResultAction("result.menu", () => new MainMenuScene(Services)),
            }));
    }

    /// <summary>Returns to the main menu.</summary>
    private void GoBack() => Services.Scenes.Switch(_returnTo);
}
