using System;
using System.Linq;
using CrappyBird.Core;
using CrappyBird.Core.Controllers;
using CrappyBird.Core.Events;
using CrappyBird.Core.Shop;
using Xunit;

namespace CrappyBird.Tests;

public class ShopTests
{
    private static ShopItem Item(string id) => ShopCatalog.Find(id)!;

    [Fact]
    public void Every_shelf_has_one_free_item_and_every_enum_value_is_for_sale()
    {
        foreach (var category in Enum.GetValues<ShopCategory>())
        {
            Assert.Single(ShopCatalog.InCategory(category), item => item.IsFree);
        }

        var expected = Enum.GetValues<Plumage>().Length + Enum.GetValues<Hat>().Length + Enum.GetValues<Eyewear>().Length
            + Enum.GetValues<BombStyle>().Length + Enum.GetValues<Trail>().Length;
        Assert.Equal(expected, ShopCatalog.All.Count);
        Assert.Equal(ShopCatalog.All.Count, ShopCatalog.All.Select(item => item.Id).Distinct().Count());
    }

    [Fact]
    public void The_free_items_make_the_plain_look()
    {
        var shop = new ShopProgress();

        Assert.Equal(BirdLook.Plain, shop.Look);
        Assert.All(Enum.GetValues<ShopCategory>(), category => Assert.True(shop.IsWearing(ShopCatalog.ItemOf(BirdLook.Plain, category))));
    }

    [Fact]
    public void Buying_spends_coins_and_wears_the_item()
    {
        var shop = new ShopProgress();
        shop.Earn(500);

        Assert.Equal(PurchaseResult.Bought, shop.Buy(Item("Hat.TopHat")));

        Assert.Equal(100, shop.Coins);
        Assert.Equal(Hat.TopHat, shop.Look.Hat);
        Assert.True(shop.Owns(Item("Hat.TopHat")));
    }

    [Fact]
    public void Items_cost_their_price_only_once()
    {
        var shop = new ShopProgress();
        shop.Earn(500);
        shop.Buy(Item("Hat.TopHat"));
        shop.Wear(Item("Hat.None"));

        Assert.Equal(PurchaseResult.AlreadyOwned, shop.Buy(Item("Hat.TopHat")));
        Assert.Equal(100, shop.Coins);
        Assert.Equal(Hat.TopHat, shop.Look.Hat);
    }

    [Fact]
    public void Nothing_happens_without_enough_coins()
    {
        var shop = new ShopProgress();
        shop.Earn(100);

        Assert.Equal(PurchaseResult.TooExpensive, shop.Buy(Item("Hat.Crown")));
        Assert.Equal(100, shop.Coins);
        Assert.Equal(Hat.None, shop.Look.Hat);
    }

    [Fact]
    public void Items_not_owned_cannot_be_worn()
    {
        var shop = new ShopProgress();

        shop.Wear(Item("Plumage.Gold"));

        Assert.Equal(Plumage.Gray, shop.Look.Plumage);
    }

    [Fact]
    public void Sanitize_removes_unknown_items_and_takes_off_what_is_not_owned()
    {
        var shop = new ShopProgress
        {
            Coins = -5,
            Owned = { "Hat.Crown", "Hat.Jetpack" },
            Look = new BirdLook(Plumage.Gold, Hat.Crown, (Eyewear)77, BombStyle.Classic, Trail.None),
        };

        shop.Sanitize();

        Assert.Equal(0, shop.Coins);
        Assert.Equal(new[] { "Hat.Crown" }, shop.Owned);
        Assert.Equal(new BirdLook(Plumage.Gray, Hat.Crown, Eyewear.None, BombStyle.Classic, Trail.None), shop.Look);
    }

    [Fact]
    public void Coins_come_from_points_plus_a_bonus_for_duel_victories()
    {
        var result = new FlyerResult(845, 300, 5, 4, 1, 3, 2, true, null);

        Assert.Equal(84, Coins.ForFlight(result, wonDuel: false));
        Assert.Equal(84 + Coins.DuelVictoryBonus, Coins.ForFlight(result, wonDuel: true));
    }

    [Fact]
    public void The_whole_shop_can_be_bought_in_a_few_hours()
    {
        // A steady player (the "challenger" CPU) on a standard course: coins per flight. A
        // flight takes about 30 s, plus about 15 s of menus between flights.
        var rules = FlightRules.Default with { CourseLength = 8000f };
        var coinsPerFlight = Enumerable.Range(1, 6)
            .Average(seed => Coins.ForFlight(Simulation.Run(rules, Scenery.Downtown, seed, CpuProfile.Challenger).Player, false));
        var flightMinutes = rules.TimeToReach(rules.CourseLength) / 60f + 0.25f;

        var hours = ShopCatalog.TotalPrice / coinsPerFlight * flightMinutes / 60.0;

        Assert.InRange(hours, 1.0, 4.0);
    }
}
