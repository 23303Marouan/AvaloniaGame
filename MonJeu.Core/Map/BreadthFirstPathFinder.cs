namespace MonJeu.Core.Map;

/// <summary>
/// Finds the shortest walkable path with a breadth-first search.
/// Only orthogonal moves are allowed.
/// </summary>
public class BreadthFirstPathFinder : IPathFinder
{
    public List<GridPosition> FindPath(GameMap map)
    {
        Dictionary<GridPosition, GridPosition> previous = new Dictionary<GridPosition, GridPosition>();
        HashSet<GridPosition> visited = new HashSet<GridPosition>();
        Queue<GridPosition> queue = new Queue<GridPosition>();
        visited.Add(map.Spawn);
        queue.Enqueue(map.Spawn);

        while (queue.Count > 0)
        {
            GridPosition current = queue.Dequeue();
            if (current.Equals(map.Base))
            {
                return BuildPath(previous, map.Spawn, map.Base);
            }

            foreach (GridPosition neighbor in current.GetNeighbors())
            {
                if (map.Contains(neighbor) && map[neighbor].IsWalkable && visited.Add(neighbor))
                {
                    previous[neighbor] = current;
                    queue.Enqueue(neighbor);
                }
            }
        }

        throw new InvalidOperationException(String.Format(
            "No path connects the spawn {0} to the base {1}.", map.Spawn, map.Base));
    }

    /// <summary>Walks back from the end to the start, then reverses the list.</summary>
    private static List<GridPosition> BuildPath(
        Dictionary<GridPosition, GridPosition> previous, GridPosition start, GridPosition end)
    {
        List<GridPosition> path = new List<GridPosition>();
        GridPosition current = end;
        path.Add(current);
        while (!current.Equals(start))
        {
            current = previous[current];
            path.Add(current);
        }

        path.Reverse();
        return path;
    }
}
