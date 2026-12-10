using MonJeu.Core.Common;
using MonJeu.Core.Enemies;
using MonJeu.Core.Map;
using MonJeu.Core.Spells;
using MonJeu.Core.Towers;
using MonJeu.Core.Waves;

namespace MonJeu.Core.Game;

/// <summary>
/// The model of a game in progress. The game loop calls <see cref="Update"/>
/// regularly; the interface reads the state and subscribes as an observer,
/// it never changes the state directly. Gold, score and waves are delegated
/// to small classes (single responsibility).
/// </summary>
public class GameSession
{
    private readonly string levelName;
    private readonly GameMap map;
    private readonly IEnemyFactory enemyFactory;
    private readonly ITowerFactory towerFactory;
    private readonly WaveSpawner waves;
    private readonly Wallet wallet;
    private readonly ScoreCounter score;
    private readonly int maxBaseHealth;
    private readonly List<Enemy> enemies;
    private readonly Dictionary<GridPosition, Tower> towers;
    private readonly List<Shot> shots;
    private readonly List<SpellSlot> spells;
    private readonly List<IGameObserver> observers;
    private GameState state;
    private int baseHealth;
    private int enemiesKilled;
    private int wavesCleared;

    /// <remarks>Use <see cref="GameSessionBuilder"/> to create a session step by step.</remarks>
    public GameSession(
        string levelName,
        GameMap map,
        IEnemyFactory enemyFactory,
        ITowerFactory towerFactory,
        WaveSpawner waves,
        int startingGold,
        int baseHealth,
        List<ISpell> spells)
    {
        if (baseHealth <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(baseHealth), "The base needs health points.");
        }

        this.levelName = levelName;
        this.map = map;
        this.enemyFactory = enemyFactory;
        this.towerFactory = towerFactory;
        this.waves = waves;
        this.baseHealth = baseHealth;
        maxBaseHealth = baseHealth;
        wallet = new Wallet(startingGold);
        score = new ScoreCounter();
        enemies = new List<Enemy>();
        towers = new Dictionary<GridPosition, Tower>();
        shots = new List<Shot>();
        observers = new List<IGameObserver>();
        state = GameState.WaitingForWave;
        enemiesKilled = 0;
        wavesCleared = 0;

        this.spells = new List<SpellSlot>();
        foreach (ISpell spell in spells)
        {
            this.spells.Add(new SpellSlot(spell));
        }
    }

    public string LevelName { get { return levelName; } }

    public GameMap Map { get { return map; } }

    public GameState State { get { return state; } }

    public bool IsOver { get { return state == GameState.Victory || state == GameState.Defeat; } }

    public int Gold { get { return wallet.Gold; } }

    public int BaseHealth { get { return baseHealth; } }

    public int MaxBaseHealth { get { return maxBaseHealth; } }

    public int Score { get { return score.Score; } }

    public int EnemiesKilled { get { return enemiesKilled; } }

    public int CurrentWave { get { return waves.CurrentWaveNumber; } }

    public int TotalWaves { get { return waves.TotalWaves; } }

    /// <summary>Number of waves fully cleared.</summary>
    public int WavesCleared { get { return wavesCleared; } }

    /// <summary>A copy of the enemies on the board.</summary>
    public List<Enemy> Enemies { get { return new List<Enemy>(enemies); } }

    /// <summary>A copy of the towers built.</summary>
    public List<Tower> Towers { get { return new List<Tower>(towers.Values); } }

    /// <summary>A copy of the shots to draw.</summary>
    public List<Shot> Shots { get { return new List<Shot>(shots); } }

    public List<SpellSlot> Spells { get { return new List<SpellSlot>(spells); } }

    /// <summary>The tower types that can be built.</summary>
    public IReadOnlyList<TowerDefinition> TowerTypes { get { return towerFactory.Definitions; } }

    public bool CanStartNextWave { get { return state == GameState.WaitingForWave && waves.HasNextWave; } }

    public void Subscribe(IGameObserver observer)
    {
        observers.Add(observer);
    }

    public void Unsubscribe(IGameObserver observer)
    {
        observers.Remove(observer);
    }

    /// <exception cref="InvalidOperationException">A wave is in progress or the game is over.</exception>
    public void StartNextWave()
    {
        if (!CanStartNextWave)
        {
            throw new InvalidOperationException("A new wave cannot be started now.");
        }

        waves.StartNextWave();
        state = GameState.WaveInProgress;
    }

    /// <returns>The tower built on this cell, or null.</returns>
    public Tower? GetTowerAt(GridPosition cell)
    {
        Tower? tower;
        if (towers.TryGetValue(cell, out tower))
        {
            return tower;
        }

        return null;
    }

    public BuildResult CanBuild(string towerId, GridPosition cell)
    {
        if (IsOver)
        {
            return BuildResult.GameOver;
        }

        if (!map.Contains(cell) || !map[cell].IsBuildable)
        {
            return BuildResult.NotBuildable;
        }

        if (towers.ContainsKey(cell))
        {
            return BuildResult.Occupied;
        }

        if (!wallet.CanAfford(towerFactory.GetDefinition(towerId).BuildCost))
        {
            return BuildResult.NotEnoughGold;
        }

        return BuildResult.Built;
    }

    /// <summary>Builds a tower and pays for it when it is possible.</summary>
    public BuildResult BuildTower(string towerId, GridPosition cell)
    {
        BuildResult result = CanBuild(towerId, cell);
        if (result != BuildResult.Built)
        {
            return result;
        }

        Tower tower = towerFactory.Create(towerId, cell);
        wallet.TrySpend(tower.Definition.BuildCost);
        towers[cell] = tower;
        return BuildResult.Built;
    }

    public bool CanUpgrade(Tower tower)
    {
        return !IsOver && IsOnBoard(tower) && tower.CanUpgrade && wallet.CanAfford(tower.UpgradeCost);
    }

    /// <returns>False when the tower is at its last level or there is not enough gold.</returns>
    public bool TryUpgradeTower(Tower tower)
    {
        if (!CanUpgrade(tower))
        {
            return false;
        }

        wallet.TrySpend(tower.UpgradeCost);
        tower.Upgrade();
        return true;
    }

    /// <summary>Removes the tower and gives back part of its price.</summary>
    /// <returns>The gold earned, or 0 when the tower is not on the board.</returns>
    public int SellTower(Tower tower)
    {
        if (IsOver || !IsOnBoard(tower))
        {
            return 0;
        }

        towers.Remove(tower.Cell);
        wallet.Earn(tower.SellValue);
        return tower.SellValue;
    }

    /// <param name="slot">One of <see cref="Spells"/>.</param>
    /// <param name="target">Point on the board, for the spells that need one.</param>
    /// <returns>False when the spell is reloading, has no target or the game is over.</returns>
    public bool TryCastSpell(SpellSlot slot, Vector2D? target)
    {
        if (IsOver || !spells.Contains(slot))
        {
            return false;
        }

        return slot.TryCast(new SpellContext(enemies, target));
    }

    /// <summary>Advances the game by <paramref name="deltaSeconds"/> seconds.</summary>
    public void Update(double deltaSeconds)
    {
        if (deltaSeconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(deltaSeconds), "The time cannot go back.");
        }

        if (IsOver)
        {
            return;
        }

        foreach (SpawnRequest request in waves.Update(deltaSeconds))
        {
            enemies.Add(enemyFactory.Create(request.EnemyId, request.HealthMultiplier));
        }

        foreach (Enemy enemy in enemies)
        {
            enemy.Update(deltaSeconds);
        }

        foreach (Tower tower in towers.Values)
        {
            Shot? shot = tower.Update(deltaSeconds, enemies);
            if (shot != null)
            {
                shots.Add(shot);
            }
        }

        foreach (SpellSlot slot in spells)
        {
            slot.Update(deltaSeconds);
        }

        foreach (Shot shot in shots)
        {
            shot.Update(deltaSeconds);
        }

        shots.RemoveAll(shot => shot.IsExpired);
        RemoveFinishedEnemies();
        CheckEndOfWave();
    }

    private bool IsOnBoard(Tower tower)
    {
        return GetTowerAt(tower.Cell) == tower;
    }

    private void RemoveFinishedEnemies()
    {
        foreach (Enemy enemy in Enemies)
        {
            if (!enemy.IsAlive)
            {
                enemies.Remove(enemy);
                wallet.Earn(enemy.Definition.Reward);
                score.EnemyKilled(enemy.Definition.Reward);
                enemiesKilled++;
                NotifyEnemyKilled(enemy);
            }
            else if (enemy.HasReachedBase)
            {
                enemies.Remove(enemy);
                baseHealth = Math.Max(0, baseHealth - enemy.Definition.BaseDamage);
                NotifyEnemyReachedBase(enemy);
            }
        }

        if (baseHealth == 0)
        {
            End(GameState.Defeat);
        }
    }

    private void CheckEndOfWave()
    {
        if (state != GameState.WaveInProgress || waves.IsSpawning || enemies.Count > 0)
        {
            return;
        }

        WaveDefinition? wave = waves.CurrentWave;
        wavesCleared++;
        if (wave != null)
        {
            wallet.Earn(wave.BonusGold);
        }

        score.WaveCleared(CurrentWave);
        NotifyWaveCleared(CurrentWave);

        if (waves.HasNextWave)
        {
            state = GameState.WaitingForWave;
        }
        else
        {
            score.Victory(baseHealth);
            End(GameState.Victory);
        }
    }

    private void End(GameState result)
    {
        state = result;
        NotifyGameEnded(result);
    }

    // Notifications: a copy of the list is used, so an observer can unsubscribe while it is notified.

    private void NotifyEnemyKilled(Enemy enemy)
    {
        foreach (IGameObserver observer in new List<IGameObserver>(observers))
        {
            observer.OnEnemyKilled(enemy);
        }
    }

    private void NotifyEnemyReachedBase(Enemy enemy)
    {
        foreach (IGameObserver observer in new List<IGameObserver>(observers))
        {
            observer.OnEnemyReachedBase(enemy);
        }
    }

    private void NotifyWaveCleared(int waveNumber)
    {
        foreach (IGameObserver observer in new List<IGameObserver>(observers))
        {
            observer.OnWaveCleared(waveNumber);
        }
    }

    private void NotifyGameEnded(GameState result)
    {
        foreach (IGameObserver observer in new List<IGameObserver>(observers))
        {
            observer.OnGameEnded(result);
        }
    }
}
