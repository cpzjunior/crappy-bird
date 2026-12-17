namespace CrappyBird.Core.Shop;

/// <summary>Feather colors of a pigeon.</summary>
public enum Plumage
{
    /// <summary>City-pigeon gray with a green-purple neck (free).</summary>
    Gray,

    /// <summary>White as a wedding dove.</summary>
    Snow,

    /// <summary>Sandy beige.</summary>
    Sand,

    /// <summary>Sky blue.</summary>
    Sky,

    /// <summary>Pink.</summary>
    Rose,

    /// <summary>Mint green.</summary>
    Mint,

    /// <summary>Almost black, with a blue shine.</summary>
    Midnight,

    /// <summary>Slowly cycles through every color.</summary>
    Rainbow,

    /// <summary>Solid gold.</summary>
    Gold,
}

/// <summary>Something on the pigeon's head.</summary>
public enum Hat
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>A baseball cap.</summary>
    Cap,

    /// <summary>A wool beanie with a pompom.</summary>
    Beanie,

    /// <summary>A striped party cone.</summary>
    PartyHat,

    /// <summary>A tall black top hat.</summary>
    TopHat,

    /// <summary>A pirate hat.</summary>
    Pirate,

    /// <summary>A helmet with horns.</summary>
    Viking,

    /// <summary>A golden crown.</summary>
    Crown,
}

/// <summary>Something on the pigeon's eyes.</summary>
public enum Eyewear
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>Dark sunglasses.</summary>
    Sunglasses,

    /// <summary>Round glasses.</summary>
    RoundGlasses,

    /// <summary>A monocle.</summary>
    Monocle,

    /// <summary>Aviator goggles.</summary>
    Goggles,

    /// <summary>Star-shaped party glasses.</summary>
    StarGlasses,
}

/// <summary>How the pigeon's bombs look.</summary>
public enum BombStyle
{
    /// <summary>The classic white-and-gray splat (free).</summary>
    Classic,

    /// <summary>Glowing green.</summary>
    Toxic,

    /// <summary>Every color at once.</summary>
    Rainbow,

    /// <summary>Gold, with sparkles.</summary>
    Golden,
}

/// <summary>What the pigeon leaves in the air behind it.</summary>
public enum Trail
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>Loose feathers.</summary>
    Feathers,

    /// <summary>Twinkling sparkles.</summary>
    Sparkles,

    /// <summary>Little hearts.</summary>
    Hearts,

    /// <summary>Music notes.</summary>
    Notes,
}

/// <summary>Everything a pigeon wears: used for the player (from the shop) and for rivals.</summary>
/// <param name="Plumage">Feather color.</param>
/// <param name="Hat">Head item.</param>
/// <param name="Eyewear">Eye item.</param>
/// <param name="Bomb">Bomb look.</param>
/// <param name="Trail">Trail behind the bird.</param>
public readonly record struct BirdLook(Plumage Plumage, Hat Hat, Eyewear Eyewear, BombStyle Bomb, Trail Trail)
{
    /// <summary>A plain gray city pigeon.</summary>
    public static BirdLook Plain => new(Plumage.Gray, Hat.None, Eyewear.None, BombStyle.Classic, Trail.None);
}
