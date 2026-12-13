using MonJeu.Core.Enemies;
using MonJeu.Core.Game;
using MonJeu.Core.Towers;

namespace MonJeu.Core.Data;

/// <summary>
/// Reads the game configuration files.
/// </summary>
public interface IGameDataLoader
{
    /// <exception cref="GameDataException">The file is missing or invalid.</exception>
    List<EnemyDefinition> LoadEnemies(string filePath);

    /// <exception cref="GameDataException">The file is missing or invalid.</exception>
    List<TowerDefinition> LoadTowers(string filePath);

    /// <exception cref="GameDataException">The file is missing or invalid.</exception>
    LevelDefinition LoadLevel(string filePath);
}
