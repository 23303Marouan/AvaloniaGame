namespace MonJeu.Core.Map;

/// <summary>
/// Thrown when a map file cannot be read because its content is invalid.
/// </summary>
public sealed class MapFormatException : Exception
{
    public MapFormatException(string message)
        : base(message)
    {
    }

    public MapFormatException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
