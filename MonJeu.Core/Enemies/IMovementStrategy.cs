using MonJeu.Core.Common;
using MonJeu.Core.Map;

namespace MonJeu.Core.Enemies;

/// <summary>
/// How an enemy type travels from the spawn to the base (Strategy pattern).
/// A new way of moving only needs a new class registered in the catalog.
/// </summary>
public interface IMovementStrategy : IIdentifiable
{
    /// <summary>True when the enemies ignore the terrain (only some towers can hit them).</summary>
    bool IsFlying { get; }

    /// <summary>Points to follow, from the center of the spawn to the center of the base.</summary>
    /// <exception cref="InvalidOperationException">The base cannot be reached.</exception>
    List<Vector2D> BuildWaypoints(GameMap map);
}
