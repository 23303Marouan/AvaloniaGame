namespace MonJeu.Core.Map;

/// <summary>
/// Reads a map from a text file where each character is a tile
/// (see <see cref="TileLegend"/>). Blank lines and lines starting
/// with <c>//</c> are ignored. The map name is the file name.
/// </summary>
public sealed class TextMapLoader : IMapLoader
{
    private const string CommentPrefix = "//";

    private readonly TileLegend _legend;

    public TextMapLoader()
        : this(TileLegend.Default)
    {
    }

    public TextMapLoader(TileLegend legend)
    {
        ArgumentNullException.ThrowIfNull(legend);
        _legend = legend;
    }

    public GameMap Load(string filePath)
    {
        ArgumentNullException.ThrowIfNull(filePath);
        var name = Path.GetFileNameWithoutExtension(filePath);
        return Parse(name, File.ReadAllText(filePath));
    }

    /// <summary>Builds a map from the text content of a map file.</summary>
    /// <exception cref="MapFormatException">The content is not a valid map.</exception>
    public GameMap Parse(string name, string content)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(content);

        var rows = ReadRows(content);
        if (rows.Count == 0)
        {
            throw new MapFormatException("The map file does not contain any tile.");
        }

        var width = rows[0].Text.Length;
        var layout = new TileType[rows.Count, width];
        for (var row = 0; row < rows.Count; row++)
        {
            var (lineNumber, text) = rows[row];
            if (text.Length != width)
            {
                throw new MapFormatException(
                    $"Line {lineNumber}: expected {width} tiles but found {text.Length}. All rows must have the same length.");
            }

            for (var column = 0; column < width; column++)
            {
                if (!_legend.TryGetTileType(text[column], out var type))
                {
                    throw new MapFormatException(
                        $"Line {lineNumber}, column {column + 1}: unknown tile symbol '{text[column]}'.");
                }

                layout[row, column] = type;
            }
        }

        try
        {
            return new GameMap(name, layout);
        }
        catch (ArgumentException exception)
        {
            throw new MapFormatException(exception.Message, exception);
        }
    }

    private static List<(int LineNumber, string Text)> ReadRows(string content)
    {
        var rows = new List<(int, string)>();
        var lines = content.Split('\n');
        for (var index = 0; index < lines.Length; index++)
        {
            var text = lines[index].TrimEnd('\r', ' ', '\t');
            if (text.Length == 0 || text.TrimStart().StartsWith(CommentPrefix, StringComparison.Ordinal))
            {
                continue;
            }

            rows.Add((index + 1, text));
        }

        return rows;
    }
}
