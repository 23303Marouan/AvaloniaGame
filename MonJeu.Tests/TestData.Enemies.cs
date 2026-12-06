using MonJeu.Core.Common;
using MonJeu.Core.Enemies;

namespace MonJeu.Tests;

/// <summary>
/// Test helpers: enemies.
/// </summary>
internal static partial class TestData
{
    public static EnemyDefinition Enemy(
        string id = "grunt",
        double health = 100,
        double speed = 1,
        int reward = 5,
        int baseDamage = 1,
        string movement = "ground",
        Dictionary<DamageType, double>? resistances = null)
    {
        return new EnemyDefinition(id, id, health, speed, reward, baseDamage, movement, resistances);
    }

    /// <summary>An enemy standing at <paramref name="position"/>, on a route of the given length.</summary>
    public static Enemy EnemyAt(Vector2D position, double health = 100, bool isFlying = false, double routeLength = 10)
    {
        List<Vector2D> waypoints = new List<Vector2D>();
        waypoints.Add(position);
        waypoints.Add(position.Translate(routeLength, 0));
        return new Enemy(Enemy(health: health), new Route(waypoints), isFlying);
    }
}
