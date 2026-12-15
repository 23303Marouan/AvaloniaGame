using System.Text.Json;

namespace MonJeu.Core.Scores;

/// <summary>
/// Saves the best scores in a JSON file. Only the best entries are kept.
/// </summary>
public class JsonHighScoreRepository : IHighScoreRepository
{
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { WriteIndented = true };

    private readonly string filePath;
    private readonly int maxEntries;

    public JsonHighScoreRepository(string filePath, int maxEntries)
    {
        if (maxEntries <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxEntries), "At least one score must be kept.");
        }

        this.filePath = filePath;
        this.maxEntries = maxEntries;
    }

    public JsonHighScoreRepository(string filePath) : this(filePath, 10)
    {
    }

    /// <remarks>A missing or damaged file gives an empty list rather than an error.</remarks>
    public List<HighScore> GetBest()
    {
        if (!File.Exists(filePath))
        {
            return new List<HighScore>();
        }

        try
        {
            List<HighScore>? scores = JsonSerializer.Deserialize<List<HighScore>>(File.ReadAllText(filePath), Options);
            if (scores == null)
            {
                return new List<HighScore>();
            }

            return KeepBest(scores);
        }
        catch (JsonException)
        {
            return new List<HighScore>();
        }
    }

    public void Add(HighScore score)
    {
        List<HighScore> scores = GetBest();
        scores.Add(score);

        string? directory = Path.GetDirectoryName(filePath);
        if (!String.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(filePath, JsonSerializer.Serialize(KeepBest(scores), Options));
    }

    /// <summary>Sorts the scores (see <see cref="HighScore.CompareTo"/>) and keeps the best ones.</summary>
    private List<HighScore> KeepBest(List<HighScore> scores)
    {
        scores.Sort();
        if (scores.Count > maxEntries)
        {
            scores.RemoveRange(maxEntries, scores.Count - maxEntries);
        }

        return scores;
    }
}
