using MonJeu.Core.Common;
using MonJeu.Core.Map;

namespace MonJeu.Core.Enemies;

/// <summary>
/// Walks along the path tiles. The path is computed by a path finder
/// received in the constructor (it depends on the interface only).
/// </summary>
public class GroundMovement : IMovementStrategy
{
    private readonly IPathFinder pathFinder;

    public GroundMovement(IPathFinder pathFinder)
    {
        this.pathFinder = pathFinder;
    }

    public string Id { get { return "ground"; } }

    public bool IsFlying { get { return false; } }

    public List<Vector2D> BuildWaypoints(GameMap map)
    {
        List<Vector2D> waypoints = new List<Vector2D>();
        foreach (GridPosition cell in pathFinder.FindPath(map))
        {
            waypoints.Add(Vector2D.FromCell(cell));
        }

        return waypoints;
    }
}
