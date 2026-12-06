using MonJeu.Core.Common;
using MonJeu.Core.Enemies;

namespace MonJeu.Tests.Enemies;

public class RouteTests
{
    private static Route LShapedRoute()
    {
        List<Vector2D> waypoints = new List<Vector2D>();
        waypoints.Add(new Vector2D(0, 0));
        waypoints.Add(new Vector2D(2, 0));
        waypoints.Add(new Vector2D(2, 3));
        return new Route(waypoints);
    }

    [Fact]
    public void NewRoute_StartsAtTheFirstWaypoint()
    {
        Route route = LShapedRoute();

        Assert.Equal(new Vector2D(0, 0), route.Position);
        Assert.Equal(5, route.RemainingDistance, 6);
        Assert.False(route.IsFinished);
    }

    [Fact]
    public void Advance_TurnsAtTheWaypoints()
    {
        Route route = LShapedRoute();

        route.Advance(3);

        Assert.Equal(new Vector2D(2, 1), route.Position);
        Assert.Equal(2, route.RemainingDistance, 6);
    }

    [Fact]
    public void Advance_PastTheEnd_FinishesAtTheLastWaypoint()
    {
        Route route = LShapedRoute();

        route.Advance(100);

        Assert.True(route.IsFinished);
        Assert.Equal(new Vector2D(2, 3), route.Position);
        Assert.Equal(0, route.RemainingDistance);
    }

    [Fact]
    public void Constructor_WithoutWaypoint_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Route(new List<Vector2D>()));
    }
}
