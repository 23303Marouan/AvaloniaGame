using System.Collections.Immutable;

namespace MonJeu.Core.Waves;

/// <summary>
/// A wave of enemies, read from the level file (immutable).
/// </summary>
public class WaveDefinition
{
    private readonly ImmutableList<SpawnGroup> groups;
    private readonly double healthMultiplier;
    private readonly int bonusGold;

    /// <param name="healthMultiplier">Factor applied to the health of every enemy of the wave.</param>
    /// <param name="bonusGold">Gold given when the wave is cleared.</param>
    public WaveDefinition(IReadOnlyList<SpawnGroup> groups, double healthMultiplier = 1, int bonusGold = 0)
    {
        this.groups = groups.ToImmutableList();
        this.healthMultiplier = healthMultiplier;
        this.bonusGold = bonusGold;
    }

    public IReadOnlyList<SpawnGroup> Groups { get { return groups; } }

    public double HealthMultiplier { get { return healthMultiplier; } }

    public int BonusGold { get { return bonusGold; } }
}
