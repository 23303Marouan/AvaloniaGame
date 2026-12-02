namespace MonJeu.Core.Map;

/// <summary>
/// Kind of a map tile.
/// </summary>
public enum TileType
{
    /// <summary>Scenery: nothing can be built and enemies cannot walk on it.</summary>
    Empty,

    /// <summary>A tower can be built on this tile.</summary>
    Buildable,

    /// <summary>Part of the path followed by the enemies.</summary>
    Path,

    /// <summary>Tile where the enemies appear.</summary>
    Spawn,

    /// <summary>The player's base, at the end of the path.</summary>
    Base,
}
