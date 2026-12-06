namespace MonJeu.Core.Data;

/// <summary>
/// Thrown when a configuration file (enemies, towers, levels) is missing or invalid.
/// </summary>
public class GameDataException : Exception
{
    public GameDataException(string message) :
        base(message)
    {
    }

    public GameDataException(string fileName, string message) :
        base(String.Format("{0}: {1}", fileName, message))
    {
    }
}
