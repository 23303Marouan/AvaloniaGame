using MonJeu.Core.Data;
using MonJeu.Core.Game;

namespace MonJeu.Tests.Data;

public class DirectoryLevelCatalogTests : IDisposable
{
    private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory();

    public void Dispose()
    {
        directory.Delete(true);
    }

    private void WriteLevel(string fileName, string name)
    {
        string content = "{ \"name\": \"" + name + "\", \"map\": \"m.txt\", \"waves\": [ { \"groups\": [ { \"enemy\": \"grunt\" } ] } ] }";
        File.WriteAllText(Path.Combine(directory.FullName, fileName), content);
    }

    [Fact]
    public void GetLevels_ReadsEveryFileSortedByName()
    {
        WriteLevel("02-b.json", "Second");
        WriteLevel("01-a.json", "First");
        File.WriteAllText(Path.Combine(directory.FullName, "notes.txt"), "ignored");

        List<LevelDefinition> levels = new DirectoryLevelCatalog(directory.FullName, new JsonGameDataLoader()).GetLevels();

        Assert.Equal(2, levels.Count);
        Assert.Equal("First", levels[0].Name);
        Assert.Equal("Second", levels[1].Name);
    }

    [Fact]
    public void GetLevels_MissingFolder_Throws()
    {
        DirectoryLevelCatalog catalog = new DirectoryLevelCatalog(Path.Combine(directory.FullName, "missing"), new JsonGameDataLoader());

        Assert.Throws<GameDataException>(catalog.GetLevels);
    }
}
