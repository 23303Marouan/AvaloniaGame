using MonJeu.Core.Map;

namespace MonJeu.Tests.Map;

public class TileTests
{
    [Theory]
    [InlineData(TileType.Empty, false)]
    [InlineData(TileType.Buildable, true)]
    [InlineData(TileType.Path, false)]
    [InlineData(TileType.Spawn, false)]
    [InlineData(TileType.Base, false)]
    public void IsBuildable_IsTrueOnlyForBuildableTiles(TileType type, bool expected)
    {
        Tile tile = new Tile(new GridPosition(0, 0), type);

        Assert.Equal(expected, tile.IsBuildable);
    }

    [Theory]
    [InlineData(TileType.Empty, false)]
    [InlineData(TileType.Buildable, false)]
    [InlineData(TileType.Path, true)]
    [InlineData(TileType.Spawn, true)]
    [InlineData(TileType.Base, true)]
    public void IsWalkable_IsTrueForPathSpawnAndBase(TileType type, bool expected)
    {
        Tile tile = new Tile(new GridPosition(0, 0), type);

        Assert.Equal(expected, tile.IsWalkable);
    }
}
