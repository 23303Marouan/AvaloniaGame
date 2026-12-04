namespace MonJeu.Core.Map;

/// <summary>
/// Computes the route followed by the ground enemies.
/// </summary>
public interface IPathFinder
{
    /// <summary>
    /// Returns the ordered positions from the spawn (first) to the base (last).
    /// </summary>
    /// <exception cref="InvalidOperationException">No walkable path connects the spawn to the base.</exception>
    IReadOnlyList<GridPosition> FindPath(GameMap map);
}
