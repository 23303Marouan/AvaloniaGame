namespace MonJeu.Core.Game;

/// <summary>
/// Computes the score of a game (single responsibility: the scoring rules).
/// </summary>
public class ScoreCounter
{
    public const int PointsPerRewardGold = 10;
    public const int PointsPerWaveNumber = 100;
    public const int PointsPerBaseHealthOnVictory = 50;

    private int score;

    public ScoreCounter()
    {
        score = 0;
    }

    public int Score { get { return score; } }

    public void EnemyKilled(int reward)
    {
        score += reward * PointsPerRewardGold;
    }

    /// <summary>Later waves give more points.</summary>
    public void WaveCleared(int waveNumber)
    {
        score += waveNumber * PointsPerWaveNumber;
    }

    public void Victory(int remainingBaseHealth)
    {
        score += remainingBaseHealth * PointsPerBaseHealthOnVictory;
    }
}
