using MonJeu.Core.Common;
using MonJeu.Core.Enemies;
using MonJeu.Core.Game;
using MonJeu.Core.Map;
using MonJeu.Core.Spells;
using MonJeu.Core.Towers;
using MonJeu.Core.Waves;

namespace MonJeu.Tests;

/// <summary>
/// Test helpers: game sessions, created with the builder.
/// </summary>
internal static partial class TestData
{
    public static GameSession Session(
        List<WaveDefinition>? waves = null,
        int gold = 200,
        int baseHealth = 10,
        List<EnemyDefinition>? enemies = null,
        List<TowerDefinition>? towers = null,
        List<ISpell>? spells = null)
    {
        GameMap map = StraightMap();
        if (enemies == null)
        {
            enemies = new List<EnemyDefinition>();
            enemies.Add(Enemy());
        }

        if (towers == null)
        {
            towers = new List<TowerDefinition>();
            towers.Add(Tower());
        }

        if (waves == null)
        {
            waves = new List<WaveDefinition>();
            waves.Add(Wave());
        }

        GameSessionBuilder builder = new GameSessionBuilder()
            .WithLevelName("test")
            .WithMap(map)
            .WithEnemyFactory(new EnemyFactory(new Catalog<EnemyDefinition>(enemies, "enemy"), Movements(), map))
            .WithTowerFactory(TowerFactory(towers))
            .AddWaves(waves)
            .WithStartingGold(gold)
            .WithBaseHealth(baseHealth);
        if (spells != null)
        {
            foreach (ISpell spell in spells)
            {
                builder.AddSpell(spell);
            }
        }

        return builder.Build();
    }

    /// <summary>Calls <see cref="GameSession.Update"/> with small steps.</summary>
    public static void Run(GameSession session, double seconds, double step = 0.05)
    {
        for (double elapsed = 0; elapsed < seconds && !session.IsOver; elapsed += step)
        {
            session.Update(step);
        }
    }
}
