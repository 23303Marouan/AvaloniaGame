namespace MonJeu.Core.Map;

/// <summary>
/// Creates a <see cref="GameMap"/> from a file.
/// </summary>
public interface IMapLoader
{
    /// <exception cref="MapFormatException">The file content is not a valid map.</exception>
    GameMap Load(string filePath);
}
