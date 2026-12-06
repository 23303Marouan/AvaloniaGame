using MonJeu.Core.Enemies;

namespace MonJeu.Core.Effects;

/// <summary>
/// Temporary effect applied to an enemy (slow, burn…).
/// New effects can be added by implementing this interface,
/// without changing <see cref="Enemy"/> (open/closed principle).
/// </summary>
public interface IStatusEffect
{
    /// <summary>
    /// Effects with the same identifier do not stack:
    /// a new one replaces the previous one.
    /// </summary>
    string Id { get; }

    /// <summary>Factor applied to the enemy speed (1 = no change).</summary>
    double SpeedMultiplier { get; }

    bool IsExpired { get; }

    /// <summary>Called once per game update while the effect is active.</summary>
    void Update(Enemy enemy, double deltaSeconds);
}
