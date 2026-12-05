using MonJeu.Core.Map;

namespace MonJeu.Tests.Map;

public class BreadthFirstPathFinderTests
{
    private readonly TextMapLoader loader = new TextMapLoader();
    private readonly BreadthFirstPathFinder pathFinder = new BreadthFirstPathFinder();

    [Fact]
    public void FindPath_OnStraightLine_ReturnsEveryTileFromSpawnToBase()
    {
        GameMap map = loader.Parse("line", "S##B\n");

        List<GridPosition> path = pathFinder.FindPath(map);

        Assert.Equal(
            new[] { new GridPosition(0, 0), new GridPosition(0, 1), new GridPosition(0, 2), new GridPosition(0, 3) },
            path);
    }

    [Fact]
    public void FindPath_FollowsTurns()
    {
        const string content =
            "S#.\n" +
            ".#.\n" +
            ".#B\n";
        GameMap map = loader.Parse("turns", content);

        List<GridPosition> path = pathFinder.FindPath(map);

        Assert.Equal(
            new[]
            {
                new GridPosition(0, 0), new GridPosition(0, 1), new GridPosition(1, 1),
                new GridPosition(2, 1), new GridPosition(2, 2),
            },
            path);
    }

    [Fact]
    public void FindPath_IgnoresDeadEnds()
    {
        const string content =
            "S##B\n" +
            ".#..\n" +
            ".#..\n";
        GameMap map = loader.Parse("dead-end", content);

        List<GridPosition> path = pathFinder.FindPath(map);

        Assert.Equal(4, path.Count);
        Assert.DoesNotContain(new GridPosition(1, 1), path);
    }

    [Fact]
    public void FindPath_ReturnsAdjacentPositions()
    {
        const string content =
            "S#..\n" +
            ".##.\n" +
            "..#B\n";
        GameMap map = loader.Parse("zigzag", content);

        List<GridPosition> path = pathFinder.FindPath(map);

        Assert.Equal(map.Spawn, path[0]);
        Assert.Equal(map.Base, path[^1]);
        for (int i = 1; i < path.Count; i++)
        {
            Assert.Contains(path[i], path[i - 1].GetNeighbors());
        }
    }

    [Fact]
    public void FindPath_WhenSpawnAndBaseAreNotConnected_Throws()
    {
        GameMap map = loader.Parse("blocked", "S#.#B\n");

        Assert.Throws<InvalidOperationException>(() => pathFinder.FindPath(map));
    }
}
