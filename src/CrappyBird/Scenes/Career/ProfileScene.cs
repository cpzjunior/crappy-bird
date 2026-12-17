using Microsoft.Xna.Framework;
using CrappyBird.Core.Career;
using CrappyBird.Rendering;
using CrappyBird.UI;

namespace CrappyBird.Scenes.Career;

/// <summary>Creates or edits the player's career profile: the pigeon's name.</summary>
public sealed class ProfileScene : Scene
{
    private readonly IScene _next;
    private readonly IScene _back;
    private readonly TextInputItem _nameItem;
    private readonly Menu _menu;
    private float _blinkTimer;

    /// <summary>Builds the form, prefilled with the current profile (if any).</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="next">Scene shown after confirming.</param>
    /// <param name="back">Scene shown when going back without saving.</param>
    public ProfileScene(GameServices services, IScene next, IScene back)
        : base(services)
    {
        _next = next;
        _back = back;

        var profile = services.Career.Profile;
        _nameItem = new TextInputItem(() => Text.Get("profile.name"), profile?.Name ?? string.Empty, PlayerProfile.MaxNameLength, IsAllowed);
        _menu = new Menu { Top = 240f, Width = 760f, OnBack = () => Services.Scenes.Switch(_back) }
            .Add(_nameItem)
            .Add(new ButtonItem(() => Text.Get("profile.confirm"), Confirm));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);

        _blinkTimer += deltaSeconds;
        _nameItem.ShowCursor = _menu.Selected == _nameItem && (int)(_blinkTimer * 2f) % 2 == 0;
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.DrawTitle(renderer, Text.Get("profile.title"), 100f);
        _menu.Draw(renderer);
        renderer.DrawText(renderer.UiFont, Text.Get("profile.help"), new Vector2(640f, 450f), renderer.Theme.TextDim, TextAlign.Center, 0.8f);
        ScreenDrawing.DrawFooter(renderer, Text.Get("menu.hint"));
    }

    /// <summary>Only characters the font can draw (Latin-1), and no leading spaces.</summary>
    private bool IsAllowed(char character) =>
        character is >= ' ' and <= '~' or >= ' ' and <= 'ÿ'
        && !(character == ' ' && _nameItem.Text.Length == 0);

    /// <summary>Saves the profile (an empty name becomes the default name).</summary>
    private void Confirm()
    {
        var name = _nameItem.Text.Trim();
        if (name.Length == 0)
        {
            name = Text.Get("profile.defaultName");
        }

        var career = Services.Career;
        career.Profile = new PlayerProfile(name);
        Services.SaveCareer();
        Services.Scenes.Switch(_next);
    }
}
