namespace MonJeu.Core.Enemies;

/// <summary>
/// Creates the enemies of a game from their type identifier (Factory pattern):
/// the concrete enemy is only known at run time, from the level file.
/// </summary>
public interface IEnemyFactory
{
    /// <exception cref="Data.GameDataException">The enemy type is unknown.</exception>
    Enemy Create(string enemyId, double healthMultiplier);
}
