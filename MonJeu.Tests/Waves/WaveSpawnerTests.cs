using MonJeu.Core.Waves;

namespace MonJeu.Tests.Waves;

public class WaveSpawnerTests
{
    private static List<WaveDefinition> Waves(params WaveDefinition[] waves)
    {
        return new List<WaveDefinition>(waves);
    }

    [Fact]
    public void Constructor_WithoutWave_Throws()
    {
        Assert.Throws<ArgumentException>(() => new WaveSpawner(Waves()));
    }

    [Fact]
    public void Update_BeforeTheFirstWave_SpawnsNothing()
    {
        WaveSpawner spawner = new WaveSpawner(Waves(TestData.Wave()));

        Assert.Empty(spawner.Update(10));
        Assert.Equal(0, spawner.CurrentWaveNumber);
    }

    [Fact]
    public void Update_SpawnsTheEnemiesAtTheirInterval()
    {
        WaveSpawner spawner = new WaveSpawner(Waves(TestData.Wave("grunt", count: 3, interval: 1)));
        spawner.StartNextWave();

        Assert.Single(spawner.Update(0.1));
        Assert.Empty(spawner.Update(0.5));
        Assert.Single(spawner.Update(0.5));
        Assert.True(spawner.IsSpawning);
        Assert.Single(spawner.Update(1));
        Assert.False(spawner.IsSpawning);
    }

    [Fact]
    public void Update_RespectsTheDelayAndTheHealthMultiplier()
    {
        List<SpawnGroup> groups = new List<SpawnGroup>();
        groups.Add(new SpawnGroup("tank", 1, 1, 2));
        WaveSpawner spawner = new WaveSpawner(Waves(new WaveDefinition(groups, 1.5)));
        spawner.StartNextWave();

        Assert.Empty(spawner.Update(1));
        SpawnRequest request = Assert.Single(spawner.Update(1));
        Assert.Equal("tank", request.EnemyId);
        Assert.Equal(1.5, request.HealthMultiplier, 6);
    }

    [Fact]
    public void StartNextWave_WhileSpawning_Throws()
    {
        WaveSpawner spawner = new WaveSpawner(Waves(TestData.Wave(count: 5), TestData.Wave()));
        spawner.StartNextWave();

        Assert.Throws<InvalidOperationException>(spawner.StartNextWave);
    }

    [Fact]
    public void StartNextWave_AfterTheLastWave_Throws()
    {
        WaveSpawner spawner = new WaveSpawner(Waves(TestData.Wave()));
        spawner.StartNextWave();
        spawner.Update(1);

        Assert.False(spawner.HasNextWave);
        Assert.Throws<InvalidOperationException>(spawner.StartNextWave);
    }
}
