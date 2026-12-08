using MonJeu.Core.Map;

namespace MonJeu.Core.Towers;

/// <summary>
/// Creates towers from their type identifier (Factory pattern).
/// </summary>
public interface ITowerFactory
{
    /// <summary>The tower types that can be built, in display order.</summary>
    IReadOnlyList<TowerDefinition> Definitions { get; }

    /// <exception cref="Data.GameDataException">The tower type is unknown.</exception>
    TowerDefinition GetDefinition(string towerId);

    Tower Create(string towerId, GridPosition cell);
}
