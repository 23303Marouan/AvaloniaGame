namespace MonJeu.Core.Scores;

/// <summary>
/// A saved result (immutable). Comparable, so a list of scores can be
/// sorted with <see cref="List{T}.Sort()"/>: the best score comes first.
/// </summary>
public class HighScore : IComparable<HighScore>
{
    private readonly string playerName;
    private readonly int score;
    private readonly string levelName;
    private readonly int wavesCleared;
    private readonly bool victory;
    private readonly DateTime date;

    public HighScore(string playerName, int score, string levelName, int wavesCleared, bool victory, DateTime date)
    {
        this.playerName = playerName;
        this.score = score;
        this.levelName = levelName;
        this.wavesCleared = wavesCleared;
        this.victory = victory;
        this.date = date;
    }

    public string PlayerName { get { return playerName; } }

    public int Score { get { return score; } }

    public string LevelName { get { return levelName; } }

    public int WavesCleared { get { return wavesCleared; } }

    public bool Victory { get { return victory; } }

    public DateTime Date { get { return date; } }

    /// <summary>Higher score first; for the same score, the oldest first.</summary>
    public int CompareTo(HighScore? other)
    {
        if (other == null)
        {
            return -1;
        }

        if (score != other.score)
        {
            return other.score.CompareTo(score);
        }

        return date.CompareTo(other.date);
    }

    public override string ToString()
    {
        return String.Format("{0} : {1} ({2})", playerName, score, levelName);
    }
}
