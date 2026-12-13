namespace MonJeu.Core.Game;

/// <summary>
/// Creates a new game for a level.
/// </summary>
public interface IGameSessionFactory
{
    /// <exception cref="Data.GameDataException">The level or its map is invalid.</exception>
    GameSession Create(LevelDefinition level);
}
