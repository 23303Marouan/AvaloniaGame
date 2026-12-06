using MonJeu.Core.Common;
using MonJeu.Core.Map;

namespace MonJeu.Tests.Common;

public class Vector2DTests
{
    [Fact]
    public void FromCell_ReturnsTheCenterOfTheTile()
    {
        Assert.Equal(new Vector2D(3.5, 1.5), Vector2D.FromCell(new GridPosition(1, 3)));
    }

    [Fact]
    public void DistanceTo_ReturnsTheEuclideanDistance()
    {
        Assert.Equal(5, new Vector2D(0, 0).DistanceTo(new Vector2D(3, 4)), 6);
    }

    [Fact]
    public void MoveToward_StopsAtTheTarget()
    {
        Vector2D start = new Vector2D(0, 0);

        Assert.Equal(new Vector2D(1, 0), start.MoveToward(new Vector2D(4, 0), 1));
        Assert.Equal(new Vector2D(4, 0), start.MoveToward(new Vector2D(4, 0), 10));
    }
}
