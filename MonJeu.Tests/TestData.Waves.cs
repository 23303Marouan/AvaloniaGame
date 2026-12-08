using MonJeu.Core.Waves;

namespace MonJeu.Tests;

/// <summary>
/// Test helpers: waves.
/// </summary>
internal static partial class TestData
{
    public static WaveDefinition Wave(string enemyId = "grunt", int count = 1, double interval = 1, int bonusGold = 0)
    {
        List<SpawnGroup> groups = new List<SpawnGroup>();
        groups.Add(new SpawnGroup(enemyId, count, interval));
        return new WaveDefinition(groups, 1, bonusGold);
    }
}
