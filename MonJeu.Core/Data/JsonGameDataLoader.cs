using System.Text.Json;
using System.Text.Json.Serialization;
using MonJeu.Core.Enemies;
using MonJeu.Core.Game;
using MonJeu.Core.Towers;
using MonJeu.Core.Waves;

namespace MonJeu.Core.Data;

/// <summary>
/// Reads the configuration from JSON files and checks the values.
/// The JSON reader creates the objects through their constructor,
/// so the definitions stay immutable.
/// </summary>
public class JsonGameDataLoader : IGameDataLoader
{
    private static readonly JsonSerializerOptions Options = CreateOptions();

    public List<EnemyDefinition> LoadEnemies(string filePath)
    {
        List<EnemyDefinition> enemies = Read<List<EnemyDefinition>>(filePath);
        foreach (EnemyDefinition enemy in enemies)
        {
            string prefix = String.Format("enemy '{0}': ", enemy.Id);
            Check(enemy.MaxHealth > 0, filePath, prefix + "maxHealth must be positive.");
            Check(enemy.Speed > 0, filePath, prefix + "speed must be positive.");
            Check(enemy.Reward >= 0, filePath, prefix + "reward cannot be negative.");
            Check(enemy.BaseDamage >= 0, filePath, prefix + "baseDamage cannot be negative.");
            foreach (double resistance in enemy.Resistances.Values)
            {
                Check(resistance >= 0 && resistance <= 1, filePath, prefix + "resistances must be between 0 and 1.");
            }
        }

        return enemies;
    }

    public List<TowerDefinition> LoadTowers(string filePath)
    {
        List<TowerDefinition> towers = Read<List<TowerDefinition>>(filePath);
        foreach (TowerDefinition tower in towers)
        {
            string prefix = String.Format("tower '{0}': ", tower.Id);
            foreach (TowerLevel level in tower.Levels)
            {
                Check(level.Cost >= 0, filePath, prefix + "cost cannot be negative.");
                Check(level.Range > 0, filePath, prefix + "range must be positive.");
                Check(level.FireRate > 0, filePath, prefix + "fireRate must be positive.");
                Check(level.Damage >= 0, filePath, prefix + "damage cannot be negative.");
            }
        }

        return towers;
    }

    public LevelDefinition LoadLevel(string filePath)
    {
        LevelDefinition level = Read<LevelDefinition>(filePath);
        Check(level.StartingGold >= 0, filePath, "startingGold cannot be negative.");
        Check(level.BaseHealth > 0, filePath, "baseHealth must be positive.");
        Check(level.Waves.Count > 0, filePath, "at least one wave is needed.");
        for (int i = 0; i < level.Waves.Count; i++)
        {
            WaveDefinition wave = level.Waves[i];
            string prefix = String.Format("wave {0}: ", i + 1);
            Check(wave.Groups.Count > 0, filePath, prefix + "there is no group of enemies.");
            Check(wave.HealthMultiplier > 0, filePath, prefix + "healthMultiplier must be positive.");
            Check(wave.BonusGold >= 0, filePath, prefix + "bonusGold cannot be negative.");
            foreach (SpawnGroup group in wave.Groups)
            {
                Check(group.Count > 0 && group.Interval >= 0 && group.Delay >= 0, filePath,
                    prefix + "count must be positive, interval and delay cannot be negative.");
            }
        }

        return level;
    }

    /// <summary>Generic method: reads any type from a JSON file.</summary>
    private static T Read<T>(string filePath)
    {
        string fileName = Path.GetFileName(filePath);
        T? result;
        try
        {
            using (FileStream stream = File.OpenRead(filePath))
            {
                result = JsonSerializer.Deserialize<T>(stream, Options);
            }
        }
        catch (JsonException exception)
        {
            throw new GameDataException(fileName, "invalid content (" + exception.Message + ")");
        }
        catch (ArgumentException exception)
        {
            // Thrown by a constructor, for example a tower without level.
            throw new GameDataException(fileName, exception.Message);
        }
        catch (IOException exception)
        {
            throw new GameDataException(fileName, "cannot read the file (" + exception.Message + ")");
        }

        if (result == null)
        {
            throw new GameDataException(fileName, "the file is empty.");
        }

        return result;
    }

    private static void Check(bool condition, string filePath, string message)
    {
        if (!condition)
        {
            throw new GameDataException(Path.GetFileName(filePath), message);
        }
    }

    private static JsonSerializerOptions CreateOptions()
    {
        JsonSerializerOptions options = new JsonSerializerOptions();
        options.PropertyNameCaseInsensitive = true;
        options.ReadCommentHandling = JsonCommentHandling.Skip;
        options.AllowTrailingCommas = true;
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
