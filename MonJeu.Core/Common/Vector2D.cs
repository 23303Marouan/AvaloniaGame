using MonJeu.Core.Map;

namespace MonJeu.Core.Common;

/// <summary>
/// Point on the board, expressed in tile units: the tile at row r
/// and column c covers [c, c + 1] x [r, r + 1].
/// Immutable: every operation returns a new point.
/// </summary>
public class Vector2D
{
    private readonly double x, y;

    public Vector2D(double x, double y)
    {
        this.x = x;
        this.y = y;
    }

    public double X { get { return x; } }

    public double Y { get { return y; } }

    /// <summary>Center of a tile.</summary>
    public static Vector2D FromCell(GridPosition cell)
    {
        return new Vector2D(cell.Column + 0.5, cell.Row + 0.5);
    }

    public Vector2D Translate(double dx, double dy)
    {
        return new Vector2D(x + dx, y + dy);
    }

    public double DistanceTo(Vector2D other)
    {
        double dx = other.x - x;
        double dy = other.y - y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    /// <summary>Moves from this point toward <paramref name="target"/> by at most <paramref name="distance"/>.</summary>
    public Vector2D MoveToward(Vector2D target, double distance)
    {
        double length = DistanceTo(target);
        if (length <= distance || length == 0)
        {
            return target;
        }

        double ratio = distance / length;
        return Translate((target.x - x) * ratio, (target.y - y) * ratio);
    }

    public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        Vector2D other = (Vector2D)obj;
        return x == other.x && y == other.y;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(x, y);
    }

    public override string ToString()
    {
        return String.Format("({0:0.##}, {1:0.##})", x, y);
    }
}
