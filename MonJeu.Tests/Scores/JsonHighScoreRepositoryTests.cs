using MonJeu.Core.Scores;

namespace MonJeu.Tests.Scores;

public class JsonHighScoreRepositoryTests : IDisposable
{
    private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory();

    public void Dispose()
    {
        directory.Delete(true);
    }

    private string FilePath => Path.Combine(directory.FullName, "sub", "scores.json");

    private static HighScore Score(string name, int points)
    {
        return new HighScore(name, points, "Classique", 3, false, new DateTime(2026, 12, 1));
    }

    [Fact]
    public void GetBest_WithoutFile_IsEmpty()
    {
        Assert.Empty(new JsonHighScoreRepository(FilePath).GetBest());
    }

    [Fact]
    public void Add_SavesTheScoreBetweenTwoInstances()
    {
        new JsonHighScoreRepository(FilePath).Add(Score("Alice", 1200));

        HighScore score = Assert.Single(new JsonHighScoreRepository(FilePath).GetBest());
        Assert.Equal("Alice", score.PlayerName);
        Assert.Equal(1200, score.Score);
    }

    [Fact]
    public void GetBest_IsSortedAndLimited()
    {
        JsonHighScoreRepository repository = new JsonHighScoreRepository(FilePath, maxEntries: 2);

        repository.Add(Score("A", 100));
        repository.Add(Score("B", 300));
        repository.Add(Score("C", 200));

        List<HighScore> best = repository.GetBest();
        Assert.Equal(2, best.Count);
        Assert.Equal("B", best[0].PlayerName);
        Assert.Equal("C", best[1].PlayerName);
    }

    [Fact]
    public void GetBest_DamagedFile_IsEmpty()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, "not json");

        Assert.Empty(new JsonHighScoreRepository(FilePath).GetBest());
    }
}
