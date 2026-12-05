namespace MonJeu.Core.Map;

/// <summary>
/// Thrown when a map file cannot be read because its content is invalid.
/// </summary>
public class MapFormatException : Exception
{
    public MapFormatException(string message) :
        base(message)
    {
    }

    public MapFormatException(int lineNumber, string message) :
        base(String.Format("Line {0}: {1}", lineNumber, message))
    {
    }
}
