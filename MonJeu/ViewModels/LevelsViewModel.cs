using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonJeu.Core.Data;
using MonJeu.Core.Game;
using MonJeu.Services;

namespace MonJeu.ViewModels;

/// <summary>
/// Level selection screen. The levels come from the level files,
/// so a new level appears here without any code change.
/// </summary>
public partial class LevelsViewModel : ViewModelBase
{
    private readonly ILevelCatalog catalog;
    private readonly Func<LevelDefinition, GameViewModel> createGame;
    private readonly INavigationService navigation;

    [ObservableProperty]
    private List<LevelItemViewModel> levels = new List<LevelItemViewModel>();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PlayCommand))]
    private LevelItemViewModel? selectedLevel;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string errorMessage = "";

    /// <param name="createGame">Creates the game screen for a level.</param>
    public LevelsViewModel(ILevelCatalog catalog, Func<LevelDefinition, GameViewModel> createGame, INavigationService navigation)
    {
        this.catalog = catalog;
        this.createGame = createGame;
        this.navigation = navigation;
        Reload();
    }

    public bool HasError { get { return ErrorMessage.Length > 0; } }

    /// <summary>Reads the level files again.</summary>
    public void Reload()
    {
        try
        {
            List<LevelItemViewModel> items = new List<LevelItemViewModel>();
            foreach (LevelDefinition level in catalog.GetLevels())
            {
                items.Add(new LevelItemViewModel(level));
            }

            Levels = items;
            if (items.Count > 0)
            {
                SelectedLevel = items[0];
            }

            ErrorMessage = "";
        }
        catch (GameDataException exception)
        {
            Levels = new List<LevelItemViewModel>();
            ErrorMessage = "Impossible de lire les niveaux : " + exception.Message;
        }
    }

    private bool CanPlay()
    {
        return SelectedLevel != null;
    }

    [RelayCommand(CanExecute = nameof(CanPlay))]
    private void Play()
    {
        if (SelectedLevel == null)
        {
            return;
        }

        try
        {
            navigation.NavigateTo(createGame(SelectedLevel.Definition));
        }
        catch (GameDataException exception)
        {
            ErrorMessage = "Impossible de lancer ce niveau : " + exception.Message;
        }
    }
}
