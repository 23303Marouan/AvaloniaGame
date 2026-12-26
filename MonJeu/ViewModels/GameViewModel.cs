using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonJeu.Core.Common;
using MonJeu.Core.Enemies;
using MonJeu.Core.Game;
using MonJeu.Core.Map;
using MonJeu.Core.Scores;
using MonJeu.Core.Spells;
using MonJeu.Core.Targeting;
using MonJeu.Core.Towers;
using MonJeu.Services;

namespace MonJeu.ViewModels;

/// <summary>
/// Game screen. On every tick of the game loop it updates the model
/// (<see cref="GameSession"/>), then copies its state into display objects.
/// It observes the session (Observer pattern) to show the messages.
/// It never contains game rules: they all live in MonJeu.Core.
/// </summary>
public partial class GameViewModel : ViewModelBase, IGameObserver, IDisposable
{
    private readonly GameSession session;
    private readonly IGameLoop loop;
    private readonly IHighScoreRepository highScores;
    private readonly INavigationService navigation;
    private readonly List<TileViewModel> tiles;
    private readonly List<ShopItemViewModel> shop;
    private readonly List<SpellViewModel> spells;
    private readonly IReadOnlyList<ITargetingStrategy> targetingOptions;
    private readonly Dictionary<Enemy, EnemyViewModel> enemyViews;
    private readonly Dictionary<Tower, TowerViewModel> towerViews;
    private readonly Dictionary<Shot, ShotViewModel> shotViews;
    private bool disposed;

    [ObservableProperty]
    private int gold;

    [ObservableProperty]
    private int baseHealth;

    [ObservableProperty]
    private int score;

    [ObservableProperty]
    private string waveText = "";

    [ObservableProperty]
    private string statusMessage = "Choisissez une tour dans la boutique, placez-la sur une case verte, puis lancez la vague.";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PauseText))]
    private bool isPaused;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SpeedText))]
    private double speed = 1;

    [ObservableProperty]
    private ShopItemViewModel? selectedShopItem;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedTower))]
    [NotifyCanExecuteChangedFor(nameof(UpgradeTowerCommand), nameof(SellTowerCommand))]
    private TowerViewModel? selectedTower;

    [ObservableProperty]
    private ITargetingStrategy? selectedTargeting;

    [ObservableProperty]
    private SpellViewModel? pendingSpell;

    [ObservableProperty]
    private bool isGameOver;

    [ObservableProperty]
    private string resultTitle = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveScoreCommand))]
    private string playerName = "Joueur";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveScoreCommand))]
    private bool isScoreSaved;

    public GameViewModel(
        GameSession session,
        IGameLoop loop,
        IReadOnlyList<ITargetingStrategy> targetingOptions,
        IHighScoreRepository highScores,
        INavigationService navigation)
    {
        this.session = session;
        this.loop = loop;
        this.targetingOptions = targetingOptions;
        this.highScores = highScores;
        this.navigation = navigation;
        enemyViews = new Dictionary<Enemy, EnemyViewModel>();
        towerViews = new Dictionary<Tower, TowerViewModel>();
        shotViews = new Dictionary<Shot, ShotViewModel>();
        Towers = new ObservableCollection<TowerViewModel>();
        Enemies = new ObservableCollection<EnemyViewModel>();
        Shots = new ObservableCollection<ShotViewModel>();
        Impacts = new ObservableCollection<ImpactViewModel>();

        tiles = new List<TileViewModel>();
        foreach (Tile tile in session.Map.Tiles)
        {
            tiles.Add(new TileViewModel(tile));
        }

        shop = new List<ShopItemViewModel>();
        foreach (TowerDefinition definition in session.TowerTypes)
        {
            shop.Add(new ShopItemViewModel(definition));
        }

        spells = new List<SpellViewModel>();
        foreach (SpellSlot slot in session.Spells)
        {
            spells.Add(new SpellViewModel(slot, OnSpellClicked));
        }

        session.Subscribe(this);
        Refresh();
        loop.Tick += OnTick;
        loop.Start();
    }

    public string LevelName { get { return session.LevelName; } }

    public int MaxBaseHealth { get { return session.MaxBaseHealth; } }

    public int Columns { get { return session.Map.Width; } }

    public int Rows { get { return session.Map.Height; } }

    public double BoardWidth { get { return Columns * BoardLayout.TileSize; } }

    public double BoardHeight { get { return Rows * BoardLayout.TileSize; } }

    public List<TileViewModel> Tiles { get { return tiles; } }

    public ObservableCollection<TowerViewModel> Towers { get; }

    public ObservableCollection<EnemyViewModel> Enemies { get; }

    public ObservableCollection<ShotViewModel> Shots { get; }

    public ObservableCollection<ImpactViewModel> Impacts { get; }

    public List<ShopItemViewModel> Shop { get { return shop; } }

    public List<SpellViewModel> Spells { get { return spells; } }

    public IReadOnlyList<ITargetingStrategy> TargetingOptions { get { return targetingOptions; } }

    public bool HasSelectedTower { get { return SelectedTower != null; } }

    public string PauseText { get { return IsPaused ? "Reprendre" : "Pause"; } }

    public string SpeedText { get { return String.Format("Vitesse x{0:0}", Speed); } }

    /// <summary>Called by the view when the player clicks on the board.</summary>
    /// <param name="x">Horizontal position in tiles.</param>
    /// <param name="y">Vertical position in tiles.</param>
    public void OnBoardClicked(double x, double y)
    {
        if (IsGameOver)
        {
            return;
        }

        if (PendingSpell != null)
        {
            CastSpell(PendingSpell, new Vector2D(x, y));
            return;
        }

        GridPosition cell = new GridPosition((int)Math.Floor(y), (int)Math.Floor(x));
        if (!session.Map.Contains(cell))
        {
            return;
        }

        Tower? tower = session.GetTowerAt(cell);
        if (tower != null)
        {
            SelectedShopItem = null;
            SelectedTower = towerViews[tower];
            return;
        }

        if (SelectedShopItem == null)
        {
            SelectedTower = null;
            return;
        }

        BuildResult result = session.BuildTower(SelectedShopItem.Id, cell);
        StatusMessage = DescribeBuildResult(result, SelectedShopItem);
        Refresh();
    }

    /// <summary>Cancels the current action (selected tower, shop item or spell).</summary>
    [RelayCommand]
    public void CancelAction()
    {
        SelectedShopItem = null;
        SelectedTower = null;
        PendingSpell = null;
    }

    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;
        loop.Stop();
        loop.Tick -= OnTick;
        session.Unsubscribe(this);
    }

    // ----- Observer: messages sent by the game session -----

    public void OnEnemyKilled(Enemy enemy)
    {
        // The gold and the score are refreshed on every frame: nothing more to show.
    }

    public void OnEnemyReachedBase(Enemy enemy)
    {
        StatusMessage = String.Format(
            "{0} a atteint la base (-{1} PV) !", enemy.Definition.Name, enemy.Definition.BaseDamage);
    }

    public void OnWaveCleared(int waveNumber)
    {
        if (session.CurrentWave < session.TotalWaves)
        {
            StatusMessage = String.Format("Vague {0} repoussée ! Préparez la suivante.", waveNumber);
        }
        else
        {
            StatusMessage = String.Format("Vague {0} repoussée !", waveNumber);
        }
    }

    public void OnGameEnded(GameState result)
    {
        IsGameOver = true;
        if (result == GameState.Victory)
        {
            ResultTitle = "Victoire !";
            StatusMessage = "Toutes les vagues ont été repoussées.";
        }
        else
        {
            ResultTitle = "Défaite...";
            StatusMessage = "La base a été détruite.";
        }

        SelectedShopItem = null;
        SelectedTower = null;
        PendingSpell = null;
        SaveScoreCommand.NotifyCanExecuteChanged();
    }

    // ----- Reactions to the changes of the observable properties -----

    partial void OnSelectedShopItemChanged(ShopItemViewModel? value)
    {
        if (value != null)
        {
            SelectedTower = null;
            PendingSpell = null;
            StatusMessage = String.Format("{0} : {1} Cliquez sur une case verte.", value.Name, value.Description);
        }
    }

    partial void OnSelectedTowerChanged(TowerViewModel? oldValue, TowerViewModel? newValue)
    {
        if (oldValue != null)
        {
            oldValue.IsSelected = false;
        }

        if (newValue != null)
        {
            newValue.IsSelected = true;
            PendingSpell = null;
            SelectedTargeting = newValue.Model.Targeting;
        }
        else
        {
            SelectedTargeting = null;
        }
    }

    /// <summary>The targeting strategy of the selected tower is changed during the game.</summary>
    partial void OnSelectedTargetingChanged(ITargetingStrategy? value)
    {
        if (value != null && SelectedTower != null)
        {
            SelectedTower.Model.Targeting = value;
        }
    }

    // ----- Commands -----

    private bool CanStartWave()
    {
        return session.CanStartNextWave;
    }

    [RelayCommand(CanExecute = nameof(CanStartWave))]
    private void StartWave()
    {
        session.StartNextWave();
        StatusMessage = String.Format("Vague {0} en approche !", session.CurrentWave);
        Refresh();
    }

    private bool CanUpgradeTower()
    {
        return SelectedTower != null && session.CanUpgrade(SelectedTower.Model);
    }

    [RelayCommand(CanExecute = nameof(CanUpgradeTower))]
    private void UpgradeTower()
    {
        if (SelectedTower != null && session.TryUpgradeTower(SelectedTower.Model))
        {
            SelectedTower.Refresh();
            StatusMessage = String.Format("{0} amélioré au niveau {1}.", SelectedTower.Name, SelectedTower.Model.LevelNumber);
            Refresh();
        }
    }

    private bool CanSellTower()
    {
        return SelectedTower != null && !session.IsOver;
    }

    [RelayCommand(CanExecute = nameof(CanSellTower))]
    private void SellTower()
    {
        if (SelectedTower == null)
        {
            return;
        }

        string name = SelectedTower.Name;
        int refund = session.SellTower(SelectedTower.Model);
        SelectedTower = null;
        StatusMessage = String.Format("{0} vendu pour {1} or.", name, refund);
        Refresh();
    }

    [RelayCommand]
    private void TogglePause()
    {
        IsPaused = !IsPaused;
    }

    [RelayCommand]
    private void ToggleSpeed()
    {
        Speed = Speed >= 3 ? 1 : Speed + 1;
    }

    private bool CanSaveScore()
    {
        return IsGameOver && !IsScoreSaved && !String.IsNullOrWhiteSpace(PlayerName);
    }

    [RelayCommand(CanExecute = nameof(CanSaveScore))]
    private void SaveScore()
    {
        highScores.Add(new HighScore(
            PlayerName.Trim(),
            session.Score,
            session.LevelName,
            session.WavesCleared,
            session.State == GameState.Victory,
            DateTime.Now));
        IsScoreSaved = true;
        StatusMessage = "Score enregistré dans les meilleurs scores.";
    }

    [RelayCommand]
    private void BackToMenu()
    {
        navigation.GoHome();
    }

    // ----- Private methods -----

    private static string DescribeBuildResult(BuildResult result, ShopItemViewModel item)
    {
        if (result == BuildResult.Built)
        {
            return String.Format("{0} construit.", item.Name);
        }

        if (result == BuildResult.NotBuildable)
        {
            return "On ne peut construire que sur les cases vertes.";
        }

        if (result == BuildResult.Occupied)
        {
            return "Il y a déjà une tour ici.";
        }

        if (result == BuildResult.NotEnoughGold)
        {
            return String.Format("Pas assez d'or : il faut {0} or.", item.Cost);
        }

        return "La partie est terminée.";
    }

    private void OnSpellClicked(SpellViewModel spell)
    {
        if (spell.Slot.Spell.NeedsTarget)
        {
            SelectedShopItem = null;
            SelectedTower = null;
            PendingSpell = spell;
            StatusMessage = String.Format(
                "{0} : cliquez sur la carte pour choisir la cible (clic droit pour annuler).", spell.Slot.Spell.Name);
        }
        else
        {
            CastSpell(spell, null);
        }
    }

    private void CastSpell(SpellViewModel spell, Vector2D? target)
    {
        PendingSpell = null;
        if (session.TryCastSpell(spell.Slot, target))
        {
            StatusMessage = String.Format("{0} lancé !", spell.Slot.Spell.Name);
            if (target != null && spell.Slot.Spell.Radius > 0)
            {
                Impacts.Add(new ImpactViewModel(target, spell.Slot.Spell.Radius));
            }
        }
        else
        {
            StatusMessage = String.Format("{0} n'est pas encore prêt.", spell.Slot.Spell.Name);
        }

        Refresh();
    }

    private void OnTick(double deltaSeconds)
    {
        if (IsPaused || session.IsOver)
        {
            return;
        }

        session.Update(deltaSeconds * Speed);
        foreach (ImpactViewModel impact in new List<ImpactViewModel>(Impacts))
        {
            impact.Update(deltaSeconds);
            if (impact.IsFinished)
            {
                Impacts.Remove(impact);
            }
        }

        Refresh();
    }

    /// <summary>Copies the state of the model into the display objects.</summary>
    private void Refresh()
    {
        Gold = session.Gold;
        BaseHealth = session.BaseHealth;
        Score = session.Score;
        WaveText = String.Format("Vague {0} / {1}", session.CurrentWave, session.TotalWaves);

        Synchronize(session.Enemies, enemyViews, Enemies, CreateEnemyView);
        Synchronize(session.Towers, towerViews, Towers, CreateTowerView);
        Synchronize(session.Shots, shotViews, Shots, CreateShotView);

        foreach (EnemyViewModel enemy in Enemies)
        {
            enemy.Refresh();
        }

        foreach (ShotViewModel shot in Shots)
        {
            shot.Refresh();
        }

        foreach (ShopItemViewModel item in shop)
        {
            item.IsAffordable = Gold >= item.Cost;
        }

        foreach (SpellViewModel spell in spells)
        {
            spell.Refresh();
        }

        if (SelectedTower != null)
        {
            SelectedTower.Refresh();
        }

        StartWaveCommand.NotifyCanExecuteChanged();
        UpgradeTowerCommand.NotifyCanExecuteChanged();
        SellTowerCommand.NotifyCanExecuteChanged();
    }

    private static EnemyViewModel CreateEnemyView(Enemy enemy)
    {
        return new EnemyViewModel(enemy);
    }

    private static TowerViewModel CreateTowerView(Tower tower)
    {
        return new TowerViewModel(tower);
    }

    private static ShotViewModel CreateShotView(Shot shot)
    {
        return new ShotViewModel(shot);
    }

    /// <summary>
    /// Generic method: adds a display object for each new model object
    /// and removes the display objects whose model is gone.
    /// </summary>
    private static void Synchronize<TModel, TView>(
        List<TModel> models,
        Dictionary<TModel, TView> views,
        ObservableCollection<TView> collection,
        Func<TModel, TView> createView)
        where TModel : notnull
    {
        HashSet<TModel> current = new HashSet<TModel>(models);
        foreach (TModel model in new List<TModel>(views.Keys))
        {
            if (!current.Contains(model))
            {
                collection.Remove(views[model]);
                views.Remove(model);
            }
        }

        foreach (TModel model in models)
        {
            if (!views.ContainsKey(model))
            {
                TView view = createView(model);
                views[model] = view;
                collection.Add(view);
            }
        }
    }
}
