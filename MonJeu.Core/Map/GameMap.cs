namespace MonJeu.Core.Map;

/// <summary>
/// Grid of tiles on which a game takes place.
/// A valid map contains exactly one spawn tile and exactly one base tile.
/// </summary>
public class GameMap
{
    private readonly string name;
    private readonly Tile[,] tiles;
    private readonly int width, height;
    private readonly GridPosition spawn;
    private readonly GridPosition basePosition;

    /// <param name="name">Display name of the map.</param>
    /// <param name="layout">Tile types indexed by [row, column].</param>
    /// <exception cref="ArgumentException">The layout is empty or does not contain exactly one spawn and one base.</exception>
    public GameMap(string name, TileType[,] layout)
    {
        height = layout.GetLength(0);
        width = layout.GetLength(1);
        if (width == 0 || height == 0)
        {
            throw new ArgumentException("The map must contain at least one tile.", nameof(layout));
        }

        this.name = name;
        tiles = new Tile[height, width];

        List<GridPosition> spawns = new List<GridPosition>();
        List<GridPosition> bases = new List<GridPosition>();
        for (int row = 0; row < height; row++)
        {
            for (int column = 0; column < width; column++)
            {
                GridPosition position = new GridPosition(row, column);
                TileType type = layout[row, column];
                tiles[row, column] = new Tile(position, type);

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

        spawn = GetSingle(spawns, "spawn");
        basePosition = GetSingle(bases, "base");
    }

    public string Name { get { return name; } }

    /// <summary>Number of columns.</summary>
    public int Width { get { return width; } }

    /// <summary>Number of rows.</summary>
    public int Height { get { return height; } }

    /// <summary>Position where the enemies appear.</summary>
    public GridPosition Spawn { get { return spawn; } }

    /// <summary>Position of the base the player has to defend.</summary>
    public GridPosition Base { get { return basePosition; } }

    /// <summary>All the tiles, row by row (a new list: the grid itself stays hidden).</summary>
    public List<Tile> Tiles
    {
        get
        {
            List<Tile> list = new List<Tile>();
            foreach (Tile tile in tiles)
            {
                list.Add(tile);
            }

            return list;
        }
    }

    /// <exception cref="ArgumentOutOfRangeException">The position is outside the map.</exception>
    public Tile this[GridPosition position]
    {
        get
        {
            if (!Contains(position))
            {
                throw new ArgumentOutOfRangeException(nameof(position), position, "The position is outside the map.");
            }

            return tiles[position.Row, position.Column];
        }
    }

    /// <summary>True when the position is inside the map.</summary>
    public bool Contains(GridPosition position)
    {
        return position.Row >= 0 && position.Row < height
            && position.Column >= 0 && position.Column < width;
    }

    private static GridPosition GetSingle(List<GridPosition> positions, string tileName)
    {
        if (positions.Count != 1)
        {
            throw new ArgumentException(String.Format(
                "The map must contain exactly one {0} tile, but {1} were found.", tileName, positions.Count));
        }

        return positions[0];
    }
}
