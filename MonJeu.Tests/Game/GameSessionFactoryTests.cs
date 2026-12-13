using MonJeu.Core.Common;
using MonJeu.Core.Data;
using MonJeu.Core.Enemies;
using MonJeu.Core.Game;
using MonJeu.Core.Map;
using MonJeu.Core.Spells;
using MonJeu.Core.Towers;
using MonJeu.Core.Waves;

namespace MonJeu.Tests.Game;

public class GameSessionFactoryTests : IDisposable
{
    private readonly DirectoryInfo maps;

    public GameSessionFactoryTests()
    {
        maps = Directory.CreateTempSubdirectory();
        File.WriteAllText(Path.Combine(maps.FullName, "ok.txt"), "S##B\n....\n");
        File.WriteAllText(Path.Combine(maps.FullName, "blocked.txt"), "S#.B\n....\n");
    }

    public void Dispose()
    {
        maps.Delete(true);
    }

    private static List<ISpell> CreateSpells()
    {
        List<ISpell> spells = new List<ISpell>();
        spells.Add(new FreezeSpell());
        return spells;
    }

    private GameSessionFactory CreateFactory()
    {
        List<EnemyDefinition> enemies = new List<EnemyDefinition>();
        enemies.Add(TestData.Enemy("grunt"));
        enemies.Add(TestData.Enemy("bird", movement: "flying"));
        List<TowerDefinition> towers = new List<TowerDefinition>();
        towers.Add(TestData.Tower());

        return new GameSessionFactory(
            new TextMapLoader(),
            maps.FullName,
            new Catalog<EnemyDefinition>(enemies, "enemy"),
            TestData.Movements(),
            TestData.TowerFactory(towers),
            CreateSpells);
    }

    private static LevelDefinition Level(string map, string enemy = "grunt")
    {
        List<WaveDefinition> waves = new List<WaveDefinition>();
        waves.Add(TestData.Wave(enemy));
        return new LevelDefinition("Test", map, waves, startingGold: 75, baseHealth: 8);
    }

    [Fact]
    public void Create_UsesTheValuesOfTheLevel()
    {
        GameSession session = CreateFactory().Create(Level("ok.txt"));

        Assert.Equal("Test", session.LevelName);
        Assert.Equal(75, session.Gold);
        Assert.Equal(8, session.BaseHealth);
        Assert.Single(session.Spells);
    }

    [Fact]
    public void Create_UnknownEnemyInTheWaves_Throws()
    {
        Assert.Throws<GameDataException>(() => CreateFactory().Create(Level("ok.txt", enemy: "dragon")));
    }

    [Fact]
    public void Create_MissingMap_Throws()
    {
        Assert.Throws<GameDataException>(() => CreateFactory().Create(Level("missing.txt")));
    }

    [Fact]
    public void Create_GroundEnemyWithoutPath_Throws()
    {
        Assert.Throws<GameDataException>(() => CreateFactory().Create(Level("blocked.txt")));
    }

    [Fact]
    public void Create_FlyingEnemyWithoutPath_IsAccepted()
    {
        GameSession session = CreateFactory().Create(Level("blocked.txt", enemy: "bird"));

        Assert.Equal(1, session.TotalWaves);
    }
}
