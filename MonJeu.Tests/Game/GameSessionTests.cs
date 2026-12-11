using MonJeu.Core.Enemies;
using MonJeu.Core.Game;
using MonJeu.Core.Map;
using MonJeu.Core.Spells;
using MonJeu.Core.Towers;
using MonJeu.Core.Waves;

namespace MonJeu.Tests.Game;

public class GameSessionTests
{
    // In TestData.StraightMap, row 1 is the path and rows 0 and 2 are buildable.
    private static readonly GridPosition Buildable = new GridPosition(0, 2);
    private static readonly GridPosition PathCell = new GridPosition(1, 2);

    private static List<EnemyDefinition> Enemies(EnemyDefinition enemy)
    {
        List<EnemyDefinition> enemies = new List<EnemyDefinition>();
        enemies.Add(enemy);
        return enemies;
    }

    private static List<WaveDefinition> Waves(params WaveDefinition[] waves)
    {
        return new List<WaveDefinition>(waves);
    }

    [Fact]
    public void NewSession_WaitsForTheFirstWave()
    {
        GameSession session = TestData.Session(gold: 120, baseHealth: 15);

        Assert.Equal(GameState.WaitingForWave, session.State);
        Assert.Equal(120, session.Gold);
        Assert.Equal(15, session.BaseHealth);
        Assert.True(session.CanStartNextWave);
    }

    [Fact]
    public void BuildTower_OnABuildableTile_PaysForIt()
    {
        GameSession session = TestData.Session(gold: 100);

        Assert.Equal(BuildResult.Built, session.BuildTower("archer", Buildable));

        Assert.Equal(50, session.Gold);
        Assert.NotNull(session.GetTowerAt(Buildable));
    }

    [Fact]
    public void BuildTower_OnThePath_IsRefused()
    {
        GameSession session = TestData.Session();

        Assert.Equal(BuildResult.NotBuildable, session.BuildTower("archer", PathCell));
        Assert.Empty(session.Towers);
    }

    [Fact]
    public void BuildTower_OnAnOccupiedTile_IsRefused()
    {
        GameSession session = TestData.Session();
        session.BuildTower("archer", Buildable);

        Assert.Equal(BuildResult.Occupied, session.BuildTower("archer", Buildable));
    }

    [Fact]
    public void BuildTower_WithoutEnoughGold_IsRefused()
    {
        GameSession session = TestData.Session(gold: 30);

        Assert.Equal(BuildResult.NotEnoughGold, session.BuildTower("archer", Buildable));
        Assert.Equal(30, session.Gold);
    }

    [Fact]
    public void UpgradeTower_PaysTheNextLevel()
    {
        GameSession session = TestData.Session(gold: 100);
        session.BuildTower("archer", Buildable);
        Tower tower = session.GetTowerAt(Buildable)!;

        Assert.True(session.TryUpgradeTower(tower));

        Assert.Equal(2, tower.LevelNumber);
        Assert.Equal(10, session.Gold);
        Assert.False(session.TryUpgradeTower(tower)); // 80 gold needed
    }

    [Fact]
    public void SellTower_RemovesItAndGivesBackPartOfItsPrice()
    {
        GameSession session = TestData.Session(gold: 100);
        session.BuildTower("archer", Buildable);
        Tower tower = session.GetTowerAt(Buildable)!;

        int refund = session.SellTower(tower);

        Assert.Equal(35, refund);
        Assert.Equal(85, session.Gold);
        Assert.Null(session.GetTowerAt(Buildable));
        Assert.Equal(0, session.SellTower(tower));
    }

    [Fact]
    public void ExposedLists_AreCopies()
    {
        GameSession session = TestData.Session();
        session.BuildTower("archer", Buildable);

        session.Towers.Clear();

        Assert.Single(session.Towers);
    }

    [Fact]
    public void EnemyReachingTheBase_DamagesItAndNotifiesTheObservers()
    {
        GameSession session = TestData.Session(enemies: Enemies(TestData.Enemy(speed: 5, baseDamage: 3)), baseHealth: 10);
        RecordingObserver observer = new RecordingObserver();
        session.Subscribe(observer);

        session.StartNextWave();
        TestData.Run(session, 3);

        Assert.Single(observer.ReachedBase);
        Assert.Equal(7, session.BaseHealth);
        Assert.Empty(session.Enemies);
    }

    [Fact]
    public void KillingAnEnemy_GivesItsRewardAndPoints()
    {
        List<TowerDefinition> towers = new List<TowerDefinition>();
        towers.Add(TestData.Tower(damage: 50, range: 3, costs: [50]));
        GameSession session = TestData.Session(
            enemies: Enemies(TestData.Enemy(health: 10, speed: 0.5, reward: 7)),
            towers: towers,
            gold: 50);
        session.BuildTower("archer", Buildable);
        RecordingObserver observer = new RecordingObserver();
        session.Subscribe(observer);

        session.StartNextWave();
        TestData.Run(session, 2);

        Assert.Single(observer.Killed);
        Assert.Equal(1, session.EnemiesKilled);
        Assert.Equal(7, session.Gold);
        Assert.True(session.Score > 0);
    }

    [Fact]
    public void ClearingAWave_GivesTheBonusAndWaitsForTheNextOne()
    {
        GameSession session = TestData.Session(
            waves: Waves(TestData.Wave(bonusGold: 30), TestData.Wave()),
            enemies: Enemies(TestData.Enemy(speed: 10)),
            gold: 0);
        RecordingObserver observer = new RecordingObserver();
        session.Subscribe(observer);

        session.StartNextWave();
        TestData.Run(session, 2);

        Assert.Equal(new List<int> { 1 }, observer.WavesCleared);
        Assert.Equal(30, session.Gold);
        Assert.Equal(GameState.WaitingForWave, session.State);
        Assert.True(session.CanStartNextWave);
    }

    [Fact]
    public void ClearingTheLastWave_IsAVictory()
    {
        GameSession session = TestData.Session(enemies: Enemies(TestData.Enemy(speed: 10, baseDamage: 1)), baseHealth: 5);
        RecordingObserver observer = new RecordingObserver();
        session.Subscribe(observer);

        session.StartNextWave();
        TestData.Run(session, 2);

        Assert.Equal(GameState.Victory, session.State);
        Assert.Equal(GameState.Victory, observer.Result);
        Assert.Equal(1, session.WavesCleared);
    }

    [Fact]
    public void BaseDestroyed_IsADefeat()
    {
        GameSession session = TestData.Session(
            waves: Waves(TestData.Wave(count: 3, interval: 0.1)),
            enemies: Enemies(TestData.Enemy(speed: 10, baseDamage: 2)),
            baseHealth: 4);
        RecordingObserver observer = new RecordingObserver();
        session.Subscribe(observer);

        session.StartNextWave();
        TestData.Run(session, 3);

        Assert.Equal(GameState.Defeat, session.State);
        Assert.Equal(GameState.Defeat, observer.Result);
        Assert.Equal(0, session.BaseHealth);
    }

    [Fact]
    public void UnsubscribedObserver_IsNotNotified()
    {
        GameSession session = TestData.Session(enemies: Enemies(TestData.Enemy(speed: 10)));
        RecordingObserver observer = new RecordingObserver();
        session.Subscribe(observer);
        session.Unsubscribe(observer);

        session.StartNextWave();
        TestData.Run(session, 2);

        Assert.Null(observer.Result);
        Assert.Empty(observer.WavesCleared);
    }

    [Fact]
    public void WhenTheGameIsOver_NothingCanBeBuilt()
    {
        GameSession session = TestData.Session(enemies: Enemies(TestData.Enemy(speed: 10, baseDamage: 10)), baseHealth: 1);
        session.StartNextWave();
        TestData.Run(session, 2);

        Assert.Equal(BuildResult.GameOver, session.BuildTower("archer", Buildable));
        Assert.False(session.CanStartNextWave);
    }

    [Fact]
    public void StartNextWave_DuringAWave_Throws()
    {
        GameSession session = TestData.Session(waves: Waves(TestData.Wave(count: 5), TestData.Wave()));
        session.StartNextWave();

        Assert.False(session.CanStartNextWave);
        Assert.Throws<InvalidOperationException>(session.StartNextWave);
    }

    [Fact]
    public void TryCastSpell_UsesTheSpellOfTheSession()
    {
        List<ISpell> spells = new List<ISpell>();
        spells.Add(new FreezeSpell(0.5, 4, 35));
        GameSession session = TestData.Session(enemies: Enemies(TestData.Enemy(speed: 0.1)), spells: spells);
        session.StartNextWave();
        session.Update(0.1);

        Assert.True(session.TryCastSpell(session.Spells[0], null));
        Assert.Equal(0.5, session.Enemies[0].SpeedMultiplier, 6);
        Assert.False(session.TryCastSpell(session.Spells[0], null));
    }
}
