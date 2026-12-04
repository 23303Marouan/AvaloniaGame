namespace MonJeu.Core.Map;

/// <summary>
/// Finds the shortest walkable path with a breadth-first search.
/// Only orthogonal moves are allowed.
/// </summary>
public sealed class BreadthFirstPathFinder : IPathFinder
{
    public IReadOnlyList<GridPosition> FindPath(GameMap map)
    {
        ArgumentNullException.ThrowIfNull(map);

        var previous = new Dictionary<GridPosition, GridPosition>();
        var visited = new HashSet<GridPosition> { map.Spawn };
        var queue = new Queue<GridPosition>();
        queue.Enqueue(map.Spawn);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current == map.Base)
            {
                return BuildPath(previous, map.Spawn, map.Base);
            }

            foreach (var neighbor in current.GetNeighbors())
            {
                if (!map.Contains(neighbor) || !map[neighbor].IsWalkable || !visited.Add(neighbor))
                {
                    continue;
                }

                previous[neighbor] = current;
                queue.Enqueue(neighbor);
            }
        }

        throw new InvalidOperationException($"No path connects the spawn {map.Spawn} to the base {map.Base}.");
    }

    private static List<GridPosition> BuildPath(
        Dictionary<GridPosition, GridPosition> previous, GridPosition start, GridPosition end)
    {
        var path = new List<GridPosition> { end };
        while (path[^1] != start)
        {
            path.Add(previous[path[^1]]);
        }

        path.Reverse();
        return path;
    }
}
