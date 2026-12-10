using MonJeu.Core.Enemies;
using MonJeu.Core.Map;
using MonJeu.Core.Spells;
using MonJeu.Core.Towers;
using MonJeu.Core.Waves;

namespace MonJeu.Core.Game;

/// <summary>
/// Builder pattern: creates a <see cref="GameSession"/> step by step.
/// A session needs many pieces; some have a default value and the
/// number of spells varies. Each step returns the builder, so the
/// calls can be chained, and <see cref="Build"/> checks that nothing is missing.
/// </summary>
public class GameSessionBuilder
{
    private string levelName;
    private GameMap? map;
    private IEnemyFactory? enemyFactory;
    private ITowerFactory? towerFactory;
    private List<WaveDefinition> waves;
    private int startingGold;
    private int baseHealth;
    private List<ISpell> spells;

    public GameSessionBuilder()
    {
        levelName = "Partie";
        map = null;
        enemyFactory = null;
        towerFactory = null;
        waves = new List<WaveDefinition>();
        startingGold = 100;
        baseHealth = 20;
        spells = new List<ISpell>();
    }

    public GameSessionBuilder WithLevelName(string levelName)
    {
        this.levelName = levelName;
        return this;
    }

    public GameSessionBuilder WithMap(GameMap map)
    {
        this.map = map;
        return this;
    }

    public GameSessionBuilder WithEnemyFactory(IEnemyFactory enemyFactory)
    {
        this.enemyFactory = enemyFactory;
        return this;
    }

    public GameSessionBuilder WithTowerFactory(ITowerFactory towerFactory)
    {
        this.towerFactory = towerFactory;
        return this;
    }

    public GameSessionBuilder AddWave(WaveDefinition wave)
    {
        waves.Add(wave);
        return this;
    }

    public GameSessionBuilder AddWaves(IEnumerable<WaveDefinition> waves)
    {
        foreach (WaveDefinition wave in waves)
        {
            AddWave(wave);
        }

        return this;
    }

    public GameSessionBuilder WithStartingGold(int startingGold)
    {
        this.startingGold = startingGold;
        return this;
    }

    public GameSessionBuilder WithBaseHealth(int baseHealth)
    {
        this.baseHealth = baseHealth;
        return this;
    }

    public GameSessionBuilder AddSpell(ISpell spell)
    {
        spells.Add(spell);
        return this;
    }

    /// <exception cref="InvalidOperationException">The map, a factory or the waves are missing.</exception>
    public GameSession Build()
    {
        if (map == null)
        {
            throw new InvalidOperationException("The game needs a map.");
        }

        if (enemyFactory == null || towerFactory == null)
        {
            throw new InvalidOperationException("The game needs an enemy factory and a tower factory.");
        }

        if (waves.Count == 0)
        {
            throw new InvalidOperationException("The game needs at least one wave.");
        }

        return new GameSession(
            levelName,
            map,
            enemyFactory,
            towerFactory,
            new WaveSpawner(waves),
            startingGold,
            baseHealth,
            spells);
    }
}
