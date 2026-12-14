using MonJeu.Core.Common;
using MonJeu.Core.Data;
using MonJeu.Core.Enemies;
using MonJeu.Core.Game;
using MonJeu.Core.Towers;
using MonJeu.Core.Waves;

namespace MonJeu.Tests.Data;

public class JsonGameDataLoaderTests : IDisposable
{
    private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory();
    private readonly JsonGameDataLoader loader = new JsonGameDataLoader();

    public void Dispose()
    {
        directory.Delete(true);
    }

    private string Write(string content)
    {
        string path = Path.Combine(directory.FullName, Guid.NewGuid() + ".json");
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public void LoadEnemies_ReadsEveryField()
    {
        string path = Write("""
            // comments are allowed
            [ { "id": "tank", "name": "Blindé", "maxHealth": 200, "speed": 0.5, "reward": 12,
                "baseDamage": 3, "movement": "ground", "resistances": { "Physical": 0.5 }, } ]
            """);

        EnemyDefinition enemy = Assert.Single(loader.LoadEnemies(path));

        Assert.Equal("tank", enemy.Id);
        Assert.Equal(200, enemy.MaxHealth);
        Assert.Equal(3, enemy.BaseDamage);
        Assert.Equal(0.5, enemy.GetResistance(DamageType.Physical));
        Assert.Equal(0, enemy.GetResistance(DamageType.Magic));
    }

    [Fact]
    public void LoadEnemies_NegativeSpeed_Throws()
    {
        string path = Write("""[ { "id": "x", "name": "x", "maxHealth": 10, "speed": -1 } ]""");

        GameDataException exception = Assert.Throws<GameDataException>(() => loader.LoadEnemies(path));
        Assert.Contains("speed", exception.Message);
    }

    [Fact]
    public void LoadTowers_ReadsTheLevelsAndParameters()
    {
        string path = Write("""
            [ { "id": "cannon", "name": "Canon", "attack": "splash", "damageType": "Explosive",
                "canTargetFlying": false, "parameters": { "splashRadius": 1.2 },
                "levels": [ { "cost": 80, "damage": 20, "range": 2, "fireRate": 0.5 },
                            { "cost": 60, "damage": 35, "range": 2.5, "fireRate": 0.6 } ] } ]
            """);

        TowerDefinition tower = Assert.Single(loader.LoadTowers(path));

        Assert.Equal(DamageType.Explosive, tower.DamageType);
        Assert.False(tower.CanTargetFlying);
        Assert.Equal(80, tower.BuildCost);
        Assert.Equal(2, tower.Levels.Count);
        Assert.Equal(1.2, tower.GetParameter("splashRadius", 0));
    }

    [Fact]
    public void LoadTowers_WithoutLevel_Throws()
    {
        string path = Write("""[ { "id": "x", "name": "x", "attack": "single", "levels": [] } ]""");

        Assert.Throws<GameDataException>(() => loader.LoadTowers(path));
    }

    [Fact]
    public void LoadLevel_ReadsTheWaves()
    {
        string path = Write("""
            { "name": "Test", "map": "test.txt", "startingGold": 90, "baseHealth": 12,
              "waves": [ { "bonusGold": 10, "healthMultiplier": 1.2,
                           "groups": [ { "enemy": "grunt", "count": 5, "interval": 0.5, "delay": 1 } ] } ] }
            """);

        LevelDefinition level = loader.LoadLevel(path);

        Assert.Equal("Test", level.Name);
        Assert.Equal(90, level.StartingGold);
        WaveDefinition wave = Assert.Single(level.Waves);
        Assert.Equal(1.2, wave.HealthMultiplier);
        Assert.Equal(5, Assert.Single(wave.Groups).Count);
    }

    [Fact]
    public void LoadLevel_WithoutWave_Throws()
    {
        string path = Write("""{ "name": "Test", "map": "test.txt", "waves": [] }""");

        Assert.Throws<GameDataException>(() => loader.LoadLevel(path));
    }

    [Fact]
    public void Load_InvalidJson_ThrowsGameDataException()
    {
        string path = Write("{ not json");

        Assert.Throws<GameDataException>(() => loader.LoadLevel(path));
    }

    [Fact]
    public void Load_MissingFile_ThrowsGameDataException()
    {
        Assert.Throws<GameDataException>(() => loader.LoadEnemies(Path.Combine(directory.FullName, "missing.json")));
    }
}
