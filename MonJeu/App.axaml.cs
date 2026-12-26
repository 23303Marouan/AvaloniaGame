using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using MonJeu.Core.Common;
using MonJeu.Core.Data;
using MonJeu.Core.Enemies;
using MonJeu.Core.Game;
using MonJeu.Core.Map;
using MonJeu.Core.Scores;
using MonJeu.Core.Spells;
using MonJeu.Core.Targeting;
using MonJeu.Core.Towers;
using MonJeu.Services;
using MonJeu.ViewModels;
using MonJeu.Views;

namespace MonJeu;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime)
        {
            IClassicDesktopStyleApplicationLifetime desktop = (IClassicDesktopStyleApplicationLifetime)ApplicationLifetime;
            try
            {
                MainWindow window = new MainWindow();
                window.DataContext = CreateMainViewModel();
                desktop.MainWindow = window;
            }
            catch (GameDataException exception)
            {
                desktop.MainWindow = CreateErrorWindow(exception.Message);
            }
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>
    /// Composition root: the only place that knows the concrete classes.
    /// Every other class receives its dependencies through its constructor
    /// (dependency inversion). To add a new attack, effect, movement,
    /// targeting strategy or spell, write the class and register it here.
    /// </summary>
    private static MainWindowViewModel CreateMainViewModel()
    {
        string dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
        JsonGameDataLoader loader = new JsonGameDataLoader();

        Catalog<EnemyDefinition> enemies = new Catalog<EnemyDefinition>(
            loader.LoadEnemies(Path.Combine(dataDirectory, "enemies.json")), "enemy");
        Catalog<TowerDefinition> towers = new Catalog<TowerDefinition>(
            loader.LoadTowers(Path.Combine(dataDirectory, "towers.json")), "tower");

        List<IMovementStrategy> movementList = new List<IMovementStrategy>();
        movementList.Add(new GroundMovement(new BreadthFirstPathFinder()));
        movementList.Add(new FlyingMovement());
        Catalog<IMovementStrategy> movements = new Catalog<IMovementStrategy>(movementList, "movement");

        List<ITowerAttack> attackList = new List<ITowerAttack>();
        attackList.Add(new SingleTargetAttack());
        attackList.Add(new SplashAttack());
        Catalog<ITowerAttack> attacks = new Catalog<ITowerAttack>(attackList, "attack");

        List<IAttackEffect> effectList = new List<IAttackEffect>();
        effectList.Add(new SlowAttackEffect());
        effectList.Add(new BurnAttackEffect());
        Catalog<IAttackEffect> effects = new Catalog<IAttackEffect>(effectList, "effect");

        List<ITargetingStrategy> targetingStrategies = new List<ITargetingStrategy>();
        targetingStrategies.Add(new FirstTargeting());
        targetingStrategies.Add(new NearestTargeting());
        targetingStrategies.Add(new WeakestTargeting());
        targetingStrategies.Add(new StrongestTargeting());

        TowerFactory towerFactory = new TowerFactory(towers, attacks, effects, targetingStrategies[0]);
        GameSessionFactory sessionFactory = new GameSessionFactory(
            new TextMapLoader(),
            Path.Combine(dataDirectory, "Maps"),
            enemies,
            movements,
            towerFactory,
            CreateSpells);

        JsonHighScoreRepository highScores = new JsonHighScoreRepository(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TowerDefense",
            "highscores.json"));

        NavigationService navigation = new NavigationService();
        SettingsViewModel settingsViewModel = new SettingsViewModel(new AvaloniaThemeService());
        HighScoresViewModel highScoresViewModel = new HighScoresViewModel(highScores);
        LevelsViewModel levelsViewModel = new LevelsViewModel(
            new DirectoryLevelCatalog(Path.Combine(dataDirectory, "Levels"), loader),
            level => new GameViewModel(
                sessionFactory.Create(level),
                new DispatcherGameLoop(),
                targetingStrategies,
                highScores,
                navigation),
            navigation);
        HomeViewModel homeViewModel = new HomeViewModel(navigation, levelsViewModel, highScoresViewModel);
        navigation.SetHomePage(homeViewModel);

        return new MainWindowViewModel(navigation, levelsViewModel, highScoresViewModel, settingsViewModel);
    }

    /// <summary>Each game gets new spells, with their own reload times.</summary>
    private static List<ISpell> CreateSpells()
    {
        List<ISpell> spells = new List<ISpell>();
        spells.Add(new MeteorSpell());
        spells.Add(new FreezeSpell());
        return spells;
    }

    private static Window CreateErrorWindow(string message)
    {
        TextBlock text = new TextBlock();
        text.Text = "Impossible de lire les fichiers du jeu :\n" + message;
        text.Margin = new Thickness(20);
        text.TextWrapping = TextWrapping.Wrap;

        Window window = new Window();
        window.Title = "Tower Defense";
        window.Width = 600;
        window.Height = 200;
        window.Content = text;
        return window;
    }
}
