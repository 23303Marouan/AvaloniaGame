using MonJeu.Core.Game;

namespace MonJeu.Core.Data;

/// <summary>
/// Gives the levels the player can choose.
/// </summary>
public interface ILevelCatalog
{
    /// <exception cref="GameDataException">A level file is invalid.</exception>
    List<LevelDefinition> GetLevels();
}
