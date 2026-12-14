using MonJeu.Core.Game;

namespace MonJeu.Core.Data;

/// <summary>
/// Reads every level file (*.json) of a folder, sorted by file name.
/// A new level is added by dropping a file in the folder: no code change.
/// </summary>
public class DirectoryLevelCatalog : ILevelCatalog
{
    private readonly string directory;
    private readonly IGameDataLoader loader;

    public DirectoryLevelCatalog(string directory, IGameDataLoader loader)
    {
        this.directory = directory;
        this.loader = loader;
    }

    public List<LevelDefinition> GetLevels()
    {
        if (!Directory.Exists(directory))
        {
            throw new GameDataException(String.Format("The levels folder '{0}' does not exist.", directory));
        }

        string[] files = Directory.GetFiles(directory, "*.json");
        Array.Sort(files, StringComparer.Ordinal);

        List<LevelDefinition> levels = new List<LevelDefinition>();
        foreach (string file in files)
        {
            levels.Add(loader.LoadLevel(file));
        }

        return levels;
    }
}
