using MonJeu.Core.Common;
using MonJeu.Core.Enemies;
using MonJeu.Core.Map;

namespace MonJeu.Tests;

/// <summary>
/// Test helpers: movements and maps.
/// </summary>
internal static partial class TestData
{
    public static Catalog<IMovementStrategy> Movements()
    {
        List<IMovementStrategy> movements = new List<IMovementStrategy>();
        movements.Add(new GroundMovement(new BreadthFirstPathFinder()));
        movements.Add(new FlyingMovement());
        return new Catalog<IMovementStrategy>(movements, "movement");
    }

    /// <summary>
    /// A 6x3 map: the path is on the middle row, buildable tiles above and below.
    /// </summary>
    public static GameMap StraightMap()
    {
        return new TextMapLoader().Parse("straight", "......\nS####B\n......\n");
    }
}
