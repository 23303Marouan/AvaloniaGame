using System.Collections.Immutable;
using MonJeu.Core.Common;

namespace MonJeu.Core.Enemies;

/// <summary>
/// Follows a list of waypoints at the speed it is given.
/// </summary>
public class Route
{
    private readonly ImmutableList<Vector2D> waypoints;
    private int nextIndex;
    private double remainingDistance;
    private Vector2D position;

    /// <exception cref="ArgumentException">The list does not contain any waypoint.</exception>
    public Route(IReadOnlyList<Vector2D> waypoints)
    {
        if (waypoints.Count == 0)
        {
            throw new ArgumentException("A route needs at least one waypoint.", nameof(waypoints));
        }

        // The points are immutable, so an immutable list of them can be shared by many enemies.
        this.waypoints = waypoints.ToImmutableList();
        nextIndex = 1;
        position = waypoints[0];
        remainingDistance = 0;
        for (int i = 1; i < waypoints.Count; i++)
        {
            remainingDistance += waypoints[i - 1].DistanceTo(waypoints[i]);
        }
    }

    public Vector2D Position { get { return position; } }

    /// <summary>Distance left before the end of the route.</summary>
    public double RemainingDistance { get { return Math.Max(0, remainingDistance); } }

    public bool IsFinished { get { return nextIndex >= waypoints.Count; } }

    /// <summary>Moves forward along the route.</summary>
    public void Advance(double distance)
    {
        while (distance > 0 && !IsFinished)
        {
            Vector2D target = waypoints[nextIndex];
            double toTarget = position.DistanceTo(target);
            if (toTarget <= distance)
            {
                position = target;
                distance -= toTarget;
                remainingDistance -= toTarget;
                nextIndex++;
            }
            else
            {
                position = position.MoveToward(target, distance);
                remainingDistance -= distance;
                distance = 0;
            }
        }
    }
}
