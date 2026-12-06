using MonJeu.Core.Common;
using MonJeu.Core.Map;

namespace MonJeu.Core.Enemies;

/// <summary>
/// Flies in a straight line from the spawn to the base, over every tile.
/// </summary>
public class FlyingMovement : IMovementStrategy
{
    public string Id { get { return "flying"; } }

    public bool IsFlying { get { return true; } }

    public List<Vector2D> BuildWaypoints(GameMap map)
    {
        List<Vector2D> waypoints = new List<Vector2D>();
        waypoints.Add(Vector2D.FromCell(map.Spawn));
        waypoints.Add(Vector2D.FromCell(map.Base));
        return waypoints;
    }
}
