using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using CrappyBird.Audio;
using CrappyBird.Core.Shop;
using CrappyBird.Rendering;
using CrappyBird.UI;

namespace CrappyBird.Scenes;

/// <summary>
/// The cosmetics shop: coins earned in flights buy feathers, hats, glasses, bomb styles and
/// trails. Highlighting an item previews it on the big pigeon; activating it buys it (and wears
/// it) or, if it is already owned, wears it.
/// </summary>
public sealed class ShopScene : Scene
{
    private const float MessageSeconds = 1.6f;

    private readonly IScene _returnTo;
    private readonly List<ShopItem> _shelfItems = new();
    private Menu _menu = new();
    private ShopCategory _category = ShopCategory.Plumage;
    private string? _message;
    private Color _messageColor;
    private float _messageTimer;
    private bool _touchLayout;
    private float _time;
    private float _sinceFlap = 1f;

    /// <summary>Opens the shop on the first shelf.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="returnTo">Scene to go back to.</param>
    public ShopScene(GameServices services, IScene returnTo)
        : base(services)
    {
        _returnTo = returnTo;
        BuildMenu(selectRow: 0);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        _sinceFlap += deltaSeconds;
        if (_sinceFlap > 1.1f)
        {
            _sinceFlap = 0f;
        }

        _messageTimer = MathF.Max(0f, _messageTimer - deltaSeconds);
        Services.Backdrop.Update(deltaSeconds);
        if (_touchLayout != Input.UsingTouch)
        {
            // The buttons for fingers need the sides of the screen, so everything moves closer.
            BuildMenu(_menu.SelectedIndex);
        }

        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        var theme = renderer.Theme;
        ScreenDrawing.DrawTitle(renderer, Text.Get("shop.title"), 14f);
        renderer.DrawText(renderer.UiFont, Text.Format("shop.coins", Services.Shop.Coins), new Vector2(1250f, 30f), theme.Accent, TextAlign.Right, 0.85f);

        // The preview: the pigeon wearing the highlighted item over what it already wears.
        var preview = SelectedItem() is { } item ? ShopCatalog.Wear(Services.PlayerLook, item) : Services.PlayerLook;
        var (left, width) = _touchLayout ? (212f, 260f) : (60f, 400f);
        var center = left + width / 2f;
        renderer.FillRect(left, 120f, width, 440f, theme.Panel * 0.6f);
        var bob = MathF.Sin(_time * 2f) * 6f;
        BirdArt.DrawBird(renderer, new Vector2(center, 320f + bob), -0.08f, _sinceFlap, preview, _time, 1f, _touchLayout ? 2.2f : 3.2f);
        renderer.FillRect(left, 450f, width, 110f, theme.Panel * 0.5f);
        BirdArt.DrawBomb(renderer, new Vector2(_touchLayout ? left + 30f : 150f, 505f), preview.Bomb, _time);
        renderer.DrawText(renderer.UiFont, Text.Get($"item.Bomb.{preview.Bomb}"), new Vector2(_touchLayout ? left + 54f : 180f, 490f), theme.TextDim, TextAlign.Left, 0.6f);

        _menu.Draw(renderer);

        var stats = Text.Format("shop.progress", OwnedCount(), ShopCatalog.All.Count, Services.Shop.TotalEarned);
        renderer.DrawText(renderer.UiFont, stats, new Vector2(center, 575f), theme.TextDim, TextAlign.Center, 0.55f);

        if (_messageTimer > 0f && _message is not null)
        {
            renderer.DrawText(renderer.UiFont, _message, new Vector2(_touchLayout ? 640f : 860f, 612f), _messageColor * MathF.Min(1f, _messageTimer * 2f), TextAlign.Center, 0.75f);
        }

        ScreenDrawing.DrawFooter(renderer, Services.Hint("shop.hint"));
    }

    /// <summary>
    /// Rebuilds the menu for the current shelf: a shelf selector, one row per item and "Back".
    /// Rows are fixed when a menu is built, so changing shelves builds a new menu.
    /// </summary>
    private void BuildMenu(int selectRow)
    {
        _shelfItems.Clear();
        _shelfItems.AddRange(ShopCatalog.InCategory(_category));

        _touchLayout = Input.UsingTouch;
        var menu = new Menu { CenterX = _touchLayout ? 780f : 860f, Top = 110f, Width = _touchLayout ? 580f : 700f, RowHeight = 44f, TextScale = 0.82f, OnBack = GoBack }
            .Add(new ChoiceItem<ShopCategory>(
                () => Text.Get("shop.shelf"),
                Enum.GetValues<ShopCategory>(),
                () => _category,
                ChangeShelf,
                category => Text.Get($"shelf.{category}")));

        foreach (var item in _shelfItems)
        {
            menu.Add(new ButtonItem(
                () => Text.Get($"item.{item.Id}"),
                () => Activate(item),
                () => StatusOf(item),
                () => Services.Shop.Owns(item) || Services.Shop.Coins >= item.Price));
        }

        menu.Add(new ButtonItem(() => Text.Get("shop.back"), GoBack));
        menu.Select(selectRow);
        _menu = menu;
    }

    /// <summary>Switches shelf, keeping the shelf selector highlighted.</summary>
    private void ChangeShelf(ShopCategory category)
    {
        _category = category;
        BuildMenu(selectRow: 0);
    }

    /// <summary>The item on the highlighted row, if the row is an item.</summary>
    private ShopItem? SelectedItem()
    {
        var index = _menu.SelectedIndex - 1;
        return index >= 0 && index < _shelfItems.Count ? _shelfItems[index] : null;
    }

    /// <summary>Right-hand text of an item row: wearing, owned or its price.</summary>
    private string StatusOf(ShopItem item)
    {
        var shop = Services.Shop;
        if (shop.IsWearing(item))
        {
            return Text.Get("shop.wearing");
        }

        return shop.Owns(item) ? Text.Get("shop.owned") : Text.Format("shop.price", item.Price);
    }

    /// <summary>Buys or wears an item, saves, and says what happened.</summary>
    private void Activate(ShopItem item)
    {
        var result = Services.Shop.Buy(item);
        Services.SaveShop();
        switch (result)
        {
            case PurchaseResult.Bought:
                Services.Audio.Play(SoundCue.Purchase);
                ShowMessage(Text.Format("shop.bought", Text.Get($"item.{item.Id}")), Services.Renderer.Theme.Good);
                break;
            case PurchaseResult.TooExpensive:
                ShowMessage(Text.Format("shop.missing", item.Price - Services.Shop.Coins), Services.Renderer.Theme.Bad);
                break;
        }
    }

    /// <summary>Shows a message under the list for a moment.</summary>
    private void ShowMessage(string message, Color color)
    {
        _message = message;
        _messageColor = color;
        _messageTimer = MessageSeconds;
    }

    /// <summary>Items owned, free ones included.</summary>
    private int OwnedCount() => ShopCatalog.All.Count(item => Services.Shop.Owns(item));

    /// <summary>Returns to the scene that opened the shop.</summary>
    private void GoBack() => Services.Scenes.Switch(_returnTo);
}
