using MonJeu.Core.Map;

namespace MonJeu.Tests.Map;

public class GridPositionTests
{
    [Fact]
    public void GetNeighbors_ReturnsTheFourOrthogonalPositions()
    {
        GridPosition position = new GridPosition(2, 3);

        List<GridPosition> neighbors = position.GetNeighbors();

        Assert.Equal(4, neighbors.Count);
        Assert.Contains(new GridPosition(1, 3), neighbors);
        Assert.Contains(new GridPosition(2, 4), neighbors);
        Assert.Contains(new GridPosition(3, 3), neighbors);
        Assert.Contains(new GridPosition(2, 2), neighbors);
    }

    [Fact]
    public void Positions_WithSameRowAndColumn_AreEqual()
    {
        Assert.Equal(new GridPosition(1, 5), new GridPosition(1, 5));
        Assert.NotEqual(new GridPosition(1, 5), new GridPosition(5, 1));
    }
}
