namespace MonJeu.Core.Map;

/// <summary>
/// Associates the characters of a map file with tile types.
/// A custom legend can be given to the loader to read other map formats
/// without changing the loader code.
/// </summary>
public sealed class TileLegend
{
    private readonly Dictionary<char, TileType> _symbols;

    public TileLegend(IReadOnlyDictionary<char, TileType> symbols)
    {
        ArgumentNullException.ThrowIfNull(symbols);
        _symbols = new Dictionary<char, TileType>(symbols);
    }

    /// <summary>
    /// Default legend: <c>.</c> buildable, <c>#</c> path, <c>S</c> spawn,
    /// <c>B</c> base and <c>~</c> scenery.
    /// </summary>
    public static TileLegend Default { get; } = new(new Dictionary<char, TileType>
    {
        ['.'] = TileType.Buildable,
        ['#'] = TileType.Path,
        ['S'] = TileType.Spawn,
        ['B'] = TileType.Base,
        ['~'] = TileType.Empty,
    });

    public bool TryGetTileType(char symbol, out TileType type) => _symbols.TryGetValue(symbol, out type);
}
