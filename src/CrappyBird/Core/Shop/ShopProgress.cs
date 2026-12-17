using System;
using System.Collections.Generic;
using System.Linq;

namespace CrappyBird.Core.Shop;

/// <summary>Why a purchase did not happen.</summary>
public enum PurchaseResult
{
    /// <summary>Bought and worn.</summary>
    Bought,

    /// <summary>Already owned: it was just worn.</summary>
    AlreadyOwned,

    /// <summary>Not enough coins.</summary>
    TooExpensive,
}

/// <summary>
/// The player's wallet and wardrobe: coins, items bought and what the pigeon is wearing.
/// Saved as JSON (simple settable properties), separately from the career, so resetting the
/// career never takes away what the player bought.
/// </summary>
public sealed class ShopProgress
{
    /// <summary>Coins available to spend.</summary>
    public int Coins { get; set; }

    /// <summary>Every coin ever earned (statistics on the shop screen).</summary>
    public int TotalEarned { get; set; }

    /// <summary>Ids of the items bought (free items are always owned and not listed).</summary>
    public List<string> Owned { get; set; } = new();

    /// <summary>What the pigeon is wearing.</summary>
    public BirdLook Look { get; set; } = BirdLook.Plain;

    /// <summary>True if the item is free or was bought.</summary>
    /// <param name="item">The item.</param>
    public bool Owns(ShopItem item) => item.IsFree || Owned.Contains(item.Id);

    /// <summary>True if the pigeon wears the item.</summary>
    /// <param name="item">The item.</param>
    public bool IsWearing(ShopItem item) => ShopCatalog.ItemOf(Look, item.Category) == item;

    /// <summary>Adds coins earned in a flight.</summary>
    /// <param name="amount">Coins earned (negative values are ignored).</param>
    public void Earn(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Coins += amount;
        TotalEarned += amount;
    }

    /// <summary>
    /// Buys an item and wears it at once (that is why it was bought). An owned item is
    /// simply worn.
    /// </summary>
    /// <param name="item">The item.</param>
    public PurchaseResult Buy(ShopItem item)
    {
        if (Owns(item))
        {
            Wear(item);
            return PurchaseResult.AlreadyOwned;
        }

        if (Coins < item.Price)
        {
            return PurchaseResult.TooExpensive;
        }

        Coins -= item.Price;
        Owned.Add(item.Id);
        Wear(item);
        return PurchaseResult.Bought;
    }

    /// <summary>Wears an owned item; does nothing if it is not owned.</summary>
    /// <param name="item">The item.</param>
    public void Wear(ShopItem item)
    {
        if (Owns(item))
        {
            Look = ShopCatalog.Wear(Look, item);
        }
    }

    /// <summary>
    /// Fixes values that may have been hand-edited or saved by an older version: unknown ids
    /// are dropped, and anything worn but not owned goes back to the free item of its shelf.
    /// </summary>
    public void Sanitize()
    {
        Coins = Math.Max(0, Coins);
        TotalEarned = Math.Max(Coins, TotalEarned);
        Owned = (Owned ?? new List<string>()).Where(id => ShopCatalog.Find(id) is not null).Distinct().ToList();

        var look = new BirdLook(
            Enum.IsDefined(Look.Plumage) ? Look.Plumage : Plumage.Gray,
            Enum.IsDefined(Look.Hat) ? Look.Hat : Hat.None,
            Enum.IsDefined(Look.Eyewear) ? Look.Eyewear : Eyewear.None,
            Enum.IsDefined(Look.Bomb) ? Look.Bomb : BombStyle.Classic,
            Enum.IsDefined(Look.Trail) ? Look.Trail : Trail.None);

        foreach (var category in Enum.GetValues<ShopCategory>())
        {
            if (!Owns(ShopCatalog.ItemOf(look, category)))
            {
                look = ShopCatalog.Wear(look, ShopCatalog.ItemOf(BirdLook.Plain, category));
            }
        }

        Look = look;
    }
}
