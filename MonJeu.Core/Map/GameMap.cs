namespace MonJeu.Core.Map;

/// <summary>
/// Grid of tiles on which a game takes place.
/// A valid map contains exactly one spawn tile and exactly one base tile.
/// </summary>
public sealed class GameMap
{
    private readonly Tile[,] _tiles;

    /// <param name="name">Display name of the map.</param>
    /// <param name="layout">Tile types indexed by [row, column].</param>
    /// <exception cref="ArgumentException">The layout is empty or does not contain exactly one spawn and one base.</exception>
    public GameMap(string name, TileType[,] layout)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(layout);

        Height = layout.GetLength(0);
        Width = layout.GetLength(1);
        if (Width == 0 || Height == 0)
        {
            throw new ArgumentException("The map must contain at least one tile.", nameof(layout));
        }

        Name = name;
        _tiles = new Tile[Height, Width];

        var spawns = new List<GridPosition>();
        var bases = new List<GridPosition>();
        for (var row = 0; row < Height; row++)
        {
            for (var column = 0; column < Width; column++)
            {
                var position = new GridPosition(row, column);
                var type = layout[row, column];
                _tiles[row, column] = new Tile(position, type);

                if (type == TileType.Spawn)
                {
                    spawns.Add(position);
                }
                else if (type == TileType.Base)
                {
                    bases.Add(position);
                }
            }
        }

        Spawn = GetSingle(spawns, "spawn", nameof(layout));
        Base = GetSingle(bases, "base", nameof(layout));
    }

    public string Name { get; }

    /// <summary>Number of columns.</summary>
    public int Width { get; }

    /// <summary>Number of rows.</summary>
    public int Height { get; }

    /// <summary>Position where the enemies appear.</summary>
    public GridPosition Spawn { get; }

    /// <summary>Position of the base the player has to defend.</summary>
    public GridPosition Base { get; }

    /// <summary>All the tiles, row by row.</summary>
    public IEnumerable<Tile> Tiles => _tiles.Cast<Tile>();

    /// <exception cref="ArgumentOutOfRangeException">The position is outside the map.</exception>
    public Tile this[GridPosition position]
    {
        get
        {
            if (!Contains(position))
            {
                throw new ArgumentOutOfRangeException(nameof(position), position, "The position is outside the map.");
            }

            return _tiles[position.Row, position.Column];
        }
    }

    /// <summary>True when the position is inside the map.</summary>
    public bool Contains(GridPosition position) =>
        position.Row >= 0 && position.Row < Height &&
        position.Column >= 0 && position.Column < Width;

    private static GridPosition GetSingle(List<GridPosition> positions, string tileName, string paramName)
    {
        if (positions.Count != 1)
        {
            throw new ArgumentException(
                $"The map must contain exactly one {tileName} tile, but {positions.Count} were found.", paramName);
        }

        return positions[0];
    }
}
