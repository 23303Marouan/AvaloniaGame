namespace MonJeu.Core.Scores;

/// <summary>
/// Stores the best scores between two launches of the game.
/// </summary>
public interface IHighScoreRepository
{
    /// <summary>The best scores, best first.</summary>
    List<HighScore> GetBest();

    void Add(HighScore score);
}
