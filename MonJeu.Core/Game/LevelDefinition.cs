using System.Collections.Immutable;
using MonJeu.Core.Waves;

namespace MonJeu.Core.Game;

/// <summary>
/// A level, read from a file of the levels folder: a map, the starting
/// resources and the waves. Adding a level only means adding a file.
/// </summary>
public class LevelDefinition
{
    private readonly string name;
    private readonly string description;
    private readonly string map;
    private readonly int startingGold;
    private readonly int baseHealth;
    private readonly ImmutableList<WaveDefinition> waves;

    /// <param name="map">Name of the map file, in the maps folder (for example "classic.txt").</param>
    public LevelDefinition(
        string name,
        string map,
        IReadOnlyList<WaveDefinition> waves,
        string description = "",
        int startingGold = 100,
        int baseHealth = 20)
    {
        this.name = name;
        this.map = map;
        this.waves = waves.ToImmutableList();
        this.description = description;
        this.startingGold = startingGold;
        this.baseHealth = baseHealth;
    }

    public string Name { get { return name; } }

    public string Description { get { return description; } }

    public string Map { get { return map; } }

    public int StartingGold { get { return startingGold; } }

    public int BaseHealth { get { return baseHealth; } }

    public IReadOnlyList<WaveDefinition> Waves { get { return waves; } }

    public override string ToString()
    {
        return name;
    }
}
