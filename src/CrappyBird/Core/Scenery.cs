namespace CrappyBird.Core;

/// <summary>
/// Where the flight takes place. The scenery decides the look of the world and which targets
/// walk below; the physics comes from <see cref="FlightRules"/>, so any scenery can be played
/// with any rules in free flight.
/// </summary>
public enum Scenery
{
    /// <summary>A sunny city park: trees, statues and people having picnics.</summary>
    Park,

    /// <summary>Downtown streets: office towers, cranes and traffic.</summary>
    Downtown,

    /// <summary>The beach boardwalk: lighthouses, kites and sunbathers.</summary>
    Beach,

    /// <summary>A stormy night: dark towers, storm clouds and people under umbrellas.</summary>
    StormyNight,

    /// <summary>A moon base: space station modules, astronauts and rovers.</summary>
    Moon,
}
