using MonJeu.Core.Common;
using MonJeu.Core.Data;
using MonJeu.Core.Enemies;
using MonJeu.Core.Map;
using MonJeu.Core.Spells;
using MonJeu.Core.Towers;
using MonJeu.Core.Waves;

namespace MonJeu.Core.Game;

/// <summary>
/// Creates a <see cref="GameSession"/> for a level: loads the map,
/// checks that every enemy of the waves exists and can reach the base,
/// then assembles the session with the builder.
/// </summary>
public class GameSessionFactory : IGameSessionFactory
{
    private readonly IMapLoader mapLoader;
    private readonly string mapsDirectory;
    private readonly Catalog<EnemyDefinition> enemies;
    private readonly Catalog<IMovementStrategy> movements;
    private readonly ITowerFactory towerFactory;
    private readonly Func<List<ISpell>> createSpells;

    /// <param name="createSpells">Creates the spells of a new game (each game has its own reload times).</param>
    public GameSessionFactory(
        IMapLoader mapLoader,
        string mapsDirectory,
        Catalog<EnemyDefinition> enemies,
        Catalog<IMovementStrategy> movements,
        ITowerFactory towerFactory,
        Func<List<ISpell>> createSpells)
    {
        this.mapLoader = mapLoader;
        this.mapsDirectory = mapsDirectory;
        this.enemies = enemies;
        this.movements = movements;
        this.towerFactory = towerFactory;
        this.createSpells = createSpells;
    }

    public GameSession Create(LevelDefinition level)
    {
        GameMap map = LoadMap(level);
        EnemyFactory enemyFactory = new EnemyFactory(enemies, movements, map);
        CheckEnemies(level, enemyFactory);

        GameSessionBuilder builder = new GameSessionBuilder()
            .WithLevelName(level.Name)
            .WithMap(map)
            .WithEnemyFactory(enemyFactory)
            .WithTowerFactory(towerFactory)
            .AddWaves(level.Waves)
            .WithStartingGold(level.StartingGold)
            .WithBaseHealth(level.BaseHealth);
        foreach (ISpell spell in createSpells())
        {
            builder.AddSpell(spell);
        }

        return builder.Build();
    }

    private GameMap LoadMap(LevelDefinition level)
    {
        string path = Path.Combine(mapsDirectory, level.Map);
        try
        {
            return mapLoader.Load(path);
        }
        catch (MapFormatException exception)
        {
            throw new GameDataException(String.Format(
                "Level '{0}': cannot load the map '{1}': {2}", level.Name, level.Map, exception.Message));
        }
        catch (IOException exception)
        {
            throw new GameDataException(String.Format(
                "Level '{0}': cannot load the map '{1}': {2}", level.Name, level.Map, exception.Message));
        }
    }

    /// <summary>Creating one enemy of each type checks its type and its route.</summary>
    private static void CheckEnemies(LevelDefinition level, EnemyFactory enemyFactory)
    {
        HashSet<string> checkedIds = new HashSet<string>();
        foreach (WaveDefinition wave in level.Waves)
        {
            foreach (SpawnGroup group in wave.Groups)
            {
                if (!checkedIds.Add(group.Enemy))
                {
                    continue;
                }

                try
                {
                    enemyFactory.Create(group.Enemy, 1);
                }
                catch (InvalidOperationException exception)
                {
                    throw new GameDataException(String.Format("Level '{0}': {1}", level.Name, exception.Message));
                }
            }
        }
    }
}
