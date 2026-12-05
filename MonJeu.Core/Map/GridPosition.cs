namespace MonJeu.Core.Map;

/// <summary>
/// Position of a tile on the map grid, expressed as a row and a column.
/// Immutable, and compared by value so it can be used as a dictionary key.
/// </summary>
public class GridPosition
{
    private readonly int row, column;

    public GridPosition(int row, int column)
    {
        this.row = row;
        this.column = column;
    }

    public int Row { get { return row; } }

    public int Column { get { return column; } }

    /// <summary>
    /// Returns the four orthogonal neighbors (up, right, down, left).
    /// The neighbors may be outside the map: the caller must check it.
    /// </summary>
    public List<GridPosition> GetNeighbors()
    {
        List<GridPosition> neighbors = new List<GridPosition>();
        neighbors.Add(new GridPosition(row - 1, column));
        neighbors.Add(new GridPosition(row, column + 1));
        neighbors.Add(new GridPosition(row + 1, column));
        neighbors.Add(new GridPosition(row, column - 1));
        return neighbors;
    }

    public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        GridPosition other = (GridPosition)obj;
        return row == other.row && column == other.column;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(row, column);
    }

    public override string ToString()
    {
        return String.Format("({0}, {1})", row, column);
    }
}
