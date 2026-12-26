using System;
using Microsoft.Xna.Framework;
using CrappyBird.Rendering;
using CrappyBird.Scenes.Career;
using CrappyBird.UI;

namespace CrappyBird.Scenes;

/// <summary>Title screen: career, free flight, shop, options and quit. The player's pigeon shows off its outfit.</summary>
public sealed class MainMenuScene : Scene
{
    private readonly Menu _menu;
    private readonly Menu _quitMenu;
    private bool _askingToQuit;
    private float _time;
    private float _sinceFlap = 1f;

    /// <summary>Builds the menu.</summary>
    /// <param name="services">Shared game services.</param>
    public MainMenuScene(GameServices services)
        : base(services)
    {
        // The "back" of a phone asks to quit too; elsewhere it does nothing here.
        _menu = new Menu { Top = 380f, RowHeight = 54f, OnBack = services.Platform.AsksBeforeQuitting ? Quit : null }
            .Add(new ButtonItem(() => Text.Get("menu.career"), OpenCareer))
            .Add(new ButtonItem(() => Text.Get("menu.freeFlight"), () => Services.Scenes.Switch(new FreeFlightScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("menu.shop"), () => Services.Scenes.Switch(new ShopScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("menu.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))));

        if (services.Platform.CanQuit)
        {
            _menu.Add(new ButtonItem(() => Text.Get("menu.quit"), Quit));
        }

        // "Cancel" comes first, so it is the one selected.
        _quitMenu = new Menu { Top = 350f, Width = 520f, OnBack = CancelQuit }
            .Add(new ButtonItem(() => Text.Get("quit.no"), CancelQuit))
            .Add(new ButtonItem(() => Text.Get("quit.yes"), Services.Quit));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        _sinceFlap += deltaSeconds;
        if (_sinceFlap > 0.9f)
        {
            _sinceFlap = 0f;
        }

        Services.Backdrop.Update(deltaSeconds);
        (_askingToQuit ? _quitMenu : _menu).Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);

        ScreenDrawing.DrawShadowedText(renderer, renderer.TitleFont, GameInfo.Title, new Vector2(640f, 60f), renderer.Theme.Text, 1f);
        ScreenDrawing.DrawShadowedText(renderer, renderer.UiFont, Text.Get("menu.subtitle"), new Vector2(640f, 150f), renderer.Theme.Accent, 1f);

        var bob = MathF.Sin(_time * 2.2f) * 8f;
        BirdArt.DrawBird(renderer, new Vector2(640f, 300f + bob), -0.1f, _sinceFlap, Services.PlayerLook, _time, 1f, 2.2f);

        _menu.Draw(renderer);

        renderer.DrawText(renderer.UiFont, Text.Format("shop.coins", Services.Shop.Coins), new Vector2(20f, 690f), renderer.Theme.Accent, TextAlign.Left, 0.6f);
        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
        renderer.DrawText(renderer.UiFont, GameInfo.Version, new Vector2(1260f, 695f), renderer.Theme.TextDim * 0.7f, TextAlign.Right, 0.55f);

        if (_askingToQuit)
        {
            ScreenDrawing.Dim(renderer, 0.7f);
            renderer.FillRect(300f, 260f, 680f, 230f, renderer.Theme.Panel);
            renderer.DrawText(renderer.UiFont, Text.Get("quit.confirm"), new Vector2(640f, 285f), renderer.Theme.Accent, TextAlign.Center);
            _quitMenu.Draw(renderer);
        }
    }

    /// <summary>Closes the game, after a question on systems that need it.</summary>
    private void Quit()
    {
        if (!Services.Platform.AsksBeforeQuitting)
        {
            Services.Quit();
            return;
        }

        _quitMenu.Select(0);
        _askingToQuit = true;
    }

    /// <summary>Closes the question and goes back to the menu.</summary>
    private void CancelQuit() => _askingToQuit = false;

    /// <summary>Goes to the career hub, or to the profile screen if the player has no profile yet.</summary>
    private void OpenCareer()
    {
        var career = new CareerScene(Services, this);
        Services.Scenes.Switch(Services.Career.Profile is null
            ? new ProfileScene(Services, next: career, back: this)
            : career);
    }
}
