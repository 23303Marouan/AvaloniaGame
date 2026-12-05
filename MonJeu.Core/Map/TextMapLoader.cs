namespace MonJeu.Core.Map;

/// <summary>
/// Reads a map from a text file where each character is a tile
/// (see <see cref="TileLegend"/>). Blank lines and lines starting
/// with <c>//</c> are ignored. The map name is the file name.
/// </summary>
public class TextMapLoader : IMapLoader
{
    private const string CommentPrefix = "//";

    /// <summary>
    /// A line of the file that describes tiles (nested class:
    /// it is only useful inside the loader).
    /// </summary>
    private class MapRow
    {
        public readonly int LineNumber;
        public readonly string Text;

        public MapRow(int lineNumber, string text)
        {
            LineNumber = lineNumber;
            Text = text;
        }
    }

    private readonly TileLegend legend;

    public TextMapLoader(TileLegend legend)
    {
        this.legend = legend;
    }

    public TextMapLoader() : this(TileLegend.Default)
    {
    }

    public GameMap Load(string filePath)
    {
        string name = Path.GetFileNameWithoutExtension(filePath);
        return Parse(name, File.ReadAllText(filePath));
    }

    /// <summary>Builds a map from the text content of a map file.</summary>
    /// <exception cref="MapFormatException">The content is not a valid map.</exception>
    public GameMap Parse(string name, string content)
    {
        List<MapRow> rows = ReadRows(content);
        if (rows.Count == 0)
        {
            throw new MapFormatException("The map file does not contain any tile.");
        }

        int width = rows[0].Text.Length;
        TileType[,] layout = new TileType[rows.Count, width];
        for (int row = 0; row < rows.Count; row++)
        {
            MapRow mapRow = rows[row];
            if (mapRow.Text.Length != width)
            {
                throw new MapFormatException(mapRow.LineNumber, String.Format(
                    "expected {0} tiles but found {1}. All rows must have the same length.", width, mapRow.Text.Length));
            }

            for (int column = 0; column < width; column++)
            {
                TileType type;
                if (!legend.TryGetTileType(mapRow.Text[column], out type))
                {
                    throw new MapFormatException(mapRow.LineNumber, String.Format(
                        "column {0}: unknown tile symbol '{1}'.", column + 1, mapRow.Text[column]));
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
            throw new MapFormatException(exception.Message);
        }
    }

    private static List<MapRow> ReadRows(string content)
    {
        List<MapRow> rows = new List<MapRow>();
        string[] lines = content.Split('\n');
        for (int index = 0; index < lines.Length; index++)
        {
            string text = lines[index].TrimEnd('\r', ' ', '\t');
            if (text.Length == 0 || text.TrimStart().StartsWith(CommentPrefix, StringComparison.Ordinal))
            {
                continue;
            }

            rows.Add(new MapRow(index + 1, text));
        }

        return rows;
    }
}
