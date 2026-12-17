using MonJeu.Core.Map;

namespace MonJeu.ViewModels;

/// <summary>
/// Display data of one map tile.
/// </summary>
public class TileViewModel
{
    private readonly TileType type;
    private readonly string label;

    public TileViewModel(Tile tile)
    {
        type = tile.Type;
        if (type == TileType.Spawn)
        {
            label = "S";
        }
        else if (type == TileType.Base)
        {
            label = "B";
        }
        else
        {
            label = "";
        }
    }

    public TileType Type { get { return type; } }

    /// <summary>Short text drawn on the tile (spawn and base only).</summary>
    public string Label { get { return label; } }
}
