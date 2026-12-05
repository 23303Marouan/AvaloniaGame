namespace MonJeu.Core.Map;

/// <summary>
/// A single cell of the map. A tile is immutable: what is built on it
/// is tracked by the game session, so the map never changes during a game.
/// </summary>
public class Tile
{
    private readonly GridPosition position;
    private readonly TileType type;

    public Tile(GridPosition position, TileType type)
    {
        this.position = position;
        this.type = type;
    }

    public GridPosition Position { get { return position; } }

    public TileType Type { get { return type; } }

    /// <summary>True when a tower can be placed on this tile.</summary>
    public bool IsBuildable
    {
        get { return type == TileType.Buildable; }
    }

    /// <summary>True when ground enemies can walk on this tile.</summary>
    public bool IsWalkable
    {
        get { return type == TileType.Path || type == TileType.Spawn || type == TileType.Base; }
    }

    public override string ToString()
    {
        return String.Format("{0} {1}", type, position);
    }
}
