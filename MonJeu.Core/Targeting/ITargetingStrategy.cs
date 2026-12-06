using MonJeu.Core.Common;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Targeting;

/// <summary>
/// Chooses which enemy a tower shoots at (Strategy pattern).
/// The strategy of a tower can be changed during the game.
/// </summary>
public interface ITargetingStrategy : IIdentifiable
{
    /// <summary>Name shown to the player.</summary>
    string Name { get; }

    /// <param name="candidates">Enemies the tower can hit (alive and in range).</param>
    /// <param name="towerPosition">Position of the tower.</param>
    /// <returns>The chosen enemy, or null when there is no candidate.</returns>
    Enemy? SelectTarget(List<Enemy> candidates, Vector2D towerPosition);
}
