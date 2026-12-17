namespace MonJeu.ViewModels;

/// <summary>
/// Sizes used to turn positions of the model (in tiles) into positions on screen (in pixels).
/// Only class members: the private constructor prevents creating instances.
/// </summary>
public class BoardLayout
{
    /// <summary>Size of a tile on screen, in pixels (the board is then scaled to the window).</summary>
    public const double TileSize = 40;

    private BoardLayout()
    {
    }
}
