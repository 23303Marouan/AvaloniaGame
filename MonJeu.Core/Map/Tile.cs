namespace MonJeu.Core.Map;

/// <summary>
/// A single cell of the map. A tile is immutable: what is built on it
/// is tracked elsewhere, so the map itself never changes during a game.
/// </summary>
public sealed class Tile
{
    public Tile(GridPosition position, TileType type)
    {
        Position = position;
        Type = type;
    }

    public GridPosition Position { get; }

    public TileType Type { get; }

    /// <summary>True when a tower can be placed on this tile.</summary>
    public bool IsBuildable => Type == TileType.Buildable;

    /// <summary>True when ground enemies can walk on this tile.</summary>
    public bool IsWalkable => Type is TileType.Path or TileType.Spawn or TileType.Base;

    public override string ToString() => $"{Type} {Position}";
}
