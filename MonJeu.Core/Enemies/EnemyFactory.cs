using MonJeu.Core.Common;
using MonJeu.Core.Map;

namespace MonJeu.Core.Enemies;

/// <summary>
/// Creates enemies for one map: the definition and the movement strategy
/// are chosen from their identifiers, and the route of each movement is
/// computed once and shared by all the enemies using it.
/// </summary>
public class EnemyFactory : IEnemyFactory
{
    private readonly Catalog<EnemyDefinition> definitions;
    private readonly Catalog<IMovementStrategy> movements;
    private readonly GameMap map;
    private readonly Dictionary<string, List<Vector2D>> waypointsByMovement;

    public EnemyFactory(Catalog<EnemyDefinition> definitions, Catalog<IMovementStrategy> movements, GameMap map)
    {
        this.definitions = definitions;
        this.movements = movements;
        this.map = map;
        waypointsByMovement = new Dictionary<string, List<Vector2D>>();
    }

    public Enemy Create(string enemyId, double healthMultiplier)
    {
        EnemyDefinition definition = definitions.Get(enemyId);
        IMovementStrategy movement = movements.Get(definition.Movement);

        List<Vector2D>? waypoints;
        if (!waypointsByMovement.TryGetValue(movement.Id, out waypoints))
        {
            waypoints = movement.BuildWaypoints(map);
            waypointsByMovement[movement.Id] = waypoints;
        }

        return new Enemy(definition, new Route(waypoints), movement.IsFlying, healthMultiplier);
    }
}
