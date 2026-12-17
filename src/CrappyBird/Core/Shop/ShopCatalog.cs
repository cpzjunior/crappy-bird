using System;
using System.Collections.Generic;
using System.Linq;

namespace CrappyBird.Core.Shop;

/// <summary>The shelves of the shop.</summary>
public enum ShopCategory
{
    /// <summary>Feather colors.</summary>
    Plumage,

    /// <summary>Hats.</summary>
    Hat,

    /// <summary>Glasses and goggles.</summary>
    Eyewear,

    /// <summary>Bomb looks.</summary>
    Bomb,

    /// <summary>Trails.</summary>
    Trail,
}

/// <summary>Something sold in the shop.</summary>
/// <param name="Category">Shelf it is on.</param>
/// <param name="Name">Name of the enum value (e.g. "Crown"); with the category it forms the id.</param>
/// <param name="Price">Cost in coins; 0 for the free starting items.</param>
public sealed record ShopItem(ShopCategory Category, string Name, int Price)
{
    /// <summary>Unique id, also the end of its translation key ("Hat.Crown" → "item.Hat.Crown").</summary>
    public string Id => $"{Category}.{Name}";

    /// <summary>True for the items every player owns from the start.</summary>
    public bool IsFree => Price == 0;
}

/// <summary>
/// Everything for sale, with prices. Prices are data: they were chosen so a player who flies
/// normally can buy the whole shop in a few hours (see <see cref="Coins"/> and the career and
/// shop chapter of the docs for the numbers).
/// </summary>
public static class ShopCatalog
{
    private static readonly Dictionary<Plumage, int> PlumagePrices = new()
    {
        [Plumage.Gray] = 0,
        [Plumage.Snow] = 150,
        [Plumage.Sand] = 150,
        [Plumage.Sky] = 250,
        [Plumage.Rose] = 250,
        [Plumage.Mint] = 300,
        [Plumage.Midnight] = 450,
        [Plumage.Rainbow] = 1200,
        [Plumage.Gold] = 1500,
    };

    private static readonly Dictionary<Hat, int> HatPrices = new()
    {
        [Hat.None] = 0,
        [Hat.Cap] = 150,
        [Hat.Beanie] = 200,
        [Hat.PartyHat] = 250,
        [Hat.TopHat] = 400,
        [Hat.Pirate] = 500,
        [Hat.Viking] = 600,
        [Hat.Crown] = 1000,
    };

    private static readonly Dictionary<Eyewear, int> EyewearPrices = new()
    {
        [Eyewear.None] = 0,
        [Eyewear.Sunglasses] = 200,
        [Eyewear.RoundGlasses] = 200,
        [Eyewear.Monocle] = 350,
        [Eyewear.Goggles] = 450,
        [Eyewear.StarGlasses] = 500,
    };

    private static readonly Dictionary<BombStyle, int> BombPrices = new()
    {
        [BombStyle.Classic] = 0,
        [BombStyle.Toxic] = 350,
        [BombStyle.Rainbow] = 700,
        [BombStyle.Golden] = 900,
    };

    private static readonly Dictionary<Trail, int> TrailPrices = new()
    {
        [Trail.None] = 0,
        [Trail.Feathers] = 250,
        [Trail.Sparkles] = 400,
        [Trail.Hearts] = 400,
        [Trail.Notes] = 450,
    };

    /// <summary>Every item, shelf by shelf, cheapest first inside each shelf.</summary>
    public static IReadOnlyList<ShopItem> All { get; } =
        Items(ShopCategory.Plumage, PlumagePrices)
            .Concat(Items(ShopCategory.Hat, HatPrices))
            .Concat(Items(ShopCategory.Eyewear, EyewearPrices))
            .Concat(Items(ShopCategory.Bomb, BombPrices))
            .Concat(Items(ShopCategory.Trail, TrailPrices))
            .ToArray();

    /// <summary>Coins needed to buy everything.</summary>
    public static int TotalPrice => All.Sum(item => item.Price);

    /// <summary>Items of one shelf.</summary>
    /// <param name="category">The shelf.</param>
    public static IEnumerable<ShopItem> InCategory(ShopCategory category) => All.Where(item => item.Category == category);

    /// <summary>Finds an item by id, or null.</summary>
    /// <param name="id">Item id, e.g. "Hat.Crown".</param>
    public static ShopItem? Find(string id) => All.FirstOrDefault(item => item.Id == id);

    /// <summary>The item that a look wears on a shelf.</summary>
    /// <param name="look">The look.</param>
    /// <param name="category">The shelf.</param>
    public static ShopItem ItemOf(BirdLook look, ShopCategory category) => category switch
    {
        ShopCategory.Plumage => Get(category, look.Plumage.ToString()),
        ShopCategory.Hat => Get(category, look.Hat.ToString()),
        ShopCategory.Eyewear => Get(category, look.Eyewear.ToString()),
        ShopCategory.Bomb => Get(category, look.Bomb.ToString()),
        _ => Get(category, look.Trail.ToString()),
    };

    /// <summary>Returns the look with one item swapped in.</summary>
    /// <param name="look">Current look.</param>
    /// <param name="item">Item to wear.</param>
    public static BirdLook Wear(BirdLook look, ShopItem item) => item.Category switch
    {
        ShopCategory.Plumage => look with { Plumage = Enum.Parse<Plumage>(item.Name) },
        ShopCategory.Hat => look with { Hat = Enum.Parse<Hat>(item.Name) },
        ShopCategory.Eyewear => look with { Eyewear = Enum.Parse<Eyewear>(item.Name) },
        ShopCategory.Bomb => look with { Bomb = Enum.Parse<BombStyle>(item.Name) },
        _ => look with { Trail = Enum.Parse<Trail>(item.Name) },
    };

    /// <summary>One item per enum value, in enum order, with its price.</summary>
    private static IEnumerable<ShopItem> Items<T>(ShopCategory category, IReadOnlyDictionary<T, int> prices)
        where T : struct, Enum =>
        Enum.GetValues<T>().Select(value => new ShopItem(category, value.ToString(), prices[value]));

    /// <summary>An item that must exist.</summary>
    private static ShopItem Get(ShopCategory category, string name) =>
        Find($"{category}.{name}") ?? throw new InvalidOperationException($"No item {category}.{name}.");
}
