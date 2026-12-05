using MonJeu.Core.Map;

namespace MonJeu.Tests.Map;

public class GameMapTests
{
    private const TileType E = TileType.Empty;
    private const TileType O = TileType.Buildable;
    private const TileType P = TileType.Path;
    private const TileType S = TileType.Spawn;
    private const TileType B = TileType.Base;

    private static GameMap CreateValidMap()
    {
        TileType[,] layout = new TileType[,]
        {
            { O, O, O, E },
            { S, P, P, B },
        };
        return new GameMap("test", layout);
    }

    [Fact]
    public void Constructor_SetsNameAndDimensions()
    {
        GameMap map = CreateValidMap();

        Assert.Equal("test", map.Name);
        Assert.Equal(4, map.Width);
        Assert.Equal(2, map.Height);
    }

    [Fact]
    public void Constructor_FindsSpawnAndBase()
    {
        GameMap map = CreateValidMap();

        Assert.Equal(new GridPosition(1, 0), map.Spawn);
        Assert.Equal(new GridPosition(1, 3), map.Base);
    }

    [Fact]
    public void Indexer_ReturnsTheTileAtThePosition()
    {
        GameMap map = CreateValidMap();

        Tile tile = map[new GridPosition(0, 3)];

        Assert.Equal(TileType.Empty, tile.Type);
        Assert.Equal(new GridPosition(0, 3), tile.Position);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(2, 0)]
    [InlineData(0, 4)]
    public void Indexer_OutsideTheMap_Throws(int row, int column)
    {
        GameMap map = CreateValidMap();

        Assert.Throws<ArgumentOutOfRangeException>(() => map[new GridPosition(row, column)]);
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(1, 3, true)]
    [InlineData(-1, 0, false)]
    [InlineData(2, 3, false)]
    [InlineData(1, 4, false)]
    public void Contains_ChecksTheMapBounds(int row, int column, bool expected)
    {
        GameMap map = CreateValidMap();

        Assert.Equal(expected, map.Contains(new GridPosition(row, column)));
    }

    [Fact]
    public void Tiles_EnumeratesEveryTileRowByRow()
    {
        GameMap map = CreateValidMap();

        List<Tile> tiles = map.Tiles;

        Assert.Equal(8, tiles.Count);
        Assert.Equal(new GridPosition(0, 0), tiles[0].Position);
        Assert.Equal(new GridPosition(0, 1), tiles[1].Position);
        Assert.Equal(new GridPosition(1, 3), tiles[^1].Position);
    }

    [Fact]
    public void Constructor_WithoutSpawn_Throws()
    {
        TileType[,] layout = new[,] { { P, P, B } };

        ArgumentException exception = Assert.Throws<ArgumentException>(() => new GameMap("test", layout));
        Assert.Contains("spawn", exception.Message);
    }

    [Fact]
    public void Constructor_WithTwoBases_Throws()
    {
        TileType[,] layout = new[,] { { S, P, B, B } };

        ArgumentException exception = Assert.Throws<ArgumentException>(() => new GameMap("test", layout));
        Assert.Contains("base", exception.Message);
    }

    [Fact]
    public void Constructor_WithEmptyLayout_Throws()
    {
        Assert.Throws<ArgumentException>(() => new GameMap("test", new TileType[0, 0]));
    }
}
