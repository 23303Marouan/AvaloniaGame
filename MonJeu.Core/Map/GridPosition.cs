namespace MonJeu.Core.Map;

/// <summary>
/// Position of a tile on the map grid, expressed as a row and a column.
/// </summary>
public readonly record struct GridPosition(int Row, int Column)
{
    /// <summary>
    /// Returns the four orthogonal neighbors (up, right, down, left).
    /// The neighbors may be outside the map: the caller must check it.
    /// </summary>
    public IEnumerable<GridPosition> GetNeighbors()
    {
        yield return new GridPosition(Row - 1, Column);
        yield return new GridPosition(Row, Column + 1);
        yield return new GridPosition(Row + 1, Column);
        yield return new GridPosition(Row, Column - 1);
    }

    public override string ToString() => $"({Row}, {Column})";
}
