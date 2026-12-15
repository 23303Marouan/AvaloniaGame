using MonJeu.Core.Common;
using MonJeu.Core.Data;
using MonJeu.Core.Enemies;
using MonJeu.Core.Game;
using MonJeu.Core.Map;
using MonJeu.Core.Spells;
using MonJeu.Core.Targeting;
using MonJeu.Core.Towers;

namespace MonJeu.Tests.Data;

/// <summary>
/// Checks the configuration files shipped with the game (MonJeu/Data):
/// every level must be playable with the shipped enemies and towers.
/// </summary>
public class ShippedDataTests
{
    private static readonly string DataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
    private static readonly JsonGameDataLoader Loader = new JsonGameDataLoader();

    public static TheoryData<string> LevelFiles()
    {
        TheoryData<string> data = new TheoryData<string>();
        foreach (string file in Directory.EnumerateFiles(Path.Combine(DataDirectory, "Levels"), "*.json"))
        {
            data.Add(Path.GetFileName(file));
        }

        return data;
    }

    private static List<ISpell> NoSpells()
    {
        return new List<ISpell>();
    }

    [Fact]
    public void ThereAreAtLeastThreeTowerTypesAndThreeEnemyTypes()
    {
        Assert.True(Loader.LoadTowers(Path.Combine(DataDirectory, "towers.json")).Count >= 3);
        Assert.True(Loader.LoadEnemies(Path.Combine(DataDirectory, "enemies.json")).Count >= 3);
    }

    [Theory]
    [MemberData(nameof(LevelFiles))]
    public void ShippedLevel_CanBeStarted(string fileName)
    {
        LevelDefinition level = Loader.LoadLevel(Path.Combine(DataDirectory, "Levels", fileName));
        GameSessionFactory factory = new GameSessionFactory(
            new TextMapLoader(),
            Path.Combine(DataDirectory, "Maps"),
            new Catalog<EnemyDefinition>(Loader.LoadEnemies(Path.Combine(DataDirectory, "enemies.json")), "enemy"),
            TestData.Movements(),
            new TowerFactory(
                new Catalog<TowerDefinition>(Loader.LoadTowers(Path.Combine(DataDirectory, "towers.json")), "tower"),
                TestData.Attacks(),
                TestData.Effects(),
                new FirstTargeting()),
            NoSpells);

        GameSession session = factory.Create(level);

        Assert.Equal(level.Waves.Count, session.TotalWaves);
        Assert.True(session.CanStartNextWave);
    }
}
