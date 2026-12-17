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
    private float _time;
    private float _sinceFlap = 1f;

    /// <summary>Builds the menu.</summary>
    /// <param name="services">Shared game services.</param>
    public MainMenuScene(GameServices services)
        : base(services)
    {
        _menu = new Menu { Top = 380f, RowHeight = 54f }
            .Add(new ButtonItem(() => Text.Get("menu.career"), OpenCareer))
            .Add(new ButtonItem(() => Text.Get("menu.freeFlight"), () => Services.Scenes.Switch(new FreeFlightScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("menu.shop"), () => Services.Scenes.Switch(new ShopScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("menu.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("menu.quit"), Services.Quit));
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
        _menu.Update(Input, Services.Audio);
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
        ScreenDrawing.DrawFooter(renderer, Text.Get("menu.hint"));
        renderer.DrawText(renderer.UiFont, GameInfo.Version, new Vector2(1260f, 695f), renderer.Theme.TextDim * 0.7f, TextAlign.Right, 0.55f);
    }

    /// <summary>Goes to the career hub, or to the profile screen if the player has no profile yet.</summary>
    private void OpenCareer()
    {
        var career = new CareerScene(Services, this);
        Services.Scenes.Switch(Services.Career.Profile is null
            ? new ProfileScene(Services, next: career, back: this)
            : career);
    }
}
