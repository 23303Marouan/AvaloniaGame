namespace MonJeu.Core.Map;

/// <summary>
/// Associates the characters of a map file with tile types.
/// A custom legend can be given to the loader to read other map formats
/// without changing the loader code.
/// </summary>
public class TileLegend
{
    /// <summary>
    /// Default legend (class member shared by every loader): <c>.</c> buildable,
    /// <c>#</c> path, <c>S</c> spawn, <c>B</c> base and <c>~</c> scenery.
    /// </summary>
    public static readonly TileLegend Default = CreateDefault();

    private readonly Dictionary<char, TileType> symbols;

    public TileLegend(Dictionary<char, TileType> symbols)
    {
        // Copy: changing the dictionary given later does not change the legend.
        this.symbols = new Dictionary<char, TileType>(symbols);
    }

    public bool TryGetTileType(char symbol, out TileType type)
    {
        return symbols.TryGetValue(symbol, out type);
    }

    private static TileLegend CreateDefault()
    {
        Dictionary<char, TileType> symbols = new Dictionary<char, TileType>();
        symbols.Add('.', TileType.Buildable);
        symbols.Add('#', TileType.Path);
        symbols.Add('S', TileType.Spawn);
        symbols.Add('B', TileType.Base);
        symbols.Add('~', TileType.Empty);
        return new TileLegend(symbols);
    }
}
