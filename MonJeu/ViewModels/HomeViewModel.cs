using CommunityToolkit.Mvvm.Input;
using MonJeu.Services;

namespace MonJeu.ViewModels;

/// <summary>
/// Home screen.
/// </summary>
public partial class HomeViewModel : ViewModelBase
{
    private readonly INavigationService navigation;
    private readonly LevelsViewModel levelsViewModel;
    private readonly HighScoresViewModel highScoresViewModel;

    public HomeViewModel(
        INavigationService navigation,
        LevelsViewModel levelsViewModel,
        HighScoresViewModel highScoresViewModel)
    {
        this.navigation = navigation;
        this.levelsViewModel = levelsViewModel;
        this.highScoresViewModel = highScoresViewModel;
    }

    public string Greeting { get { return "Tower Defense"; } }

    public string Subtitle { get { return "Empêchez les vagues d'ennemis d'atteindre votre base !"; } }

    /// <summary>The player first chooses the level.</summary>
    [RelayCommand]
    private void StartGame()
    {
        levelsViewModel.Reload();
        navigation.NavigateTo(levelsViewModel);
    }

    [RelayCommand]
    private void ShowHighScores()
    {
        highScoresViewModel.Reload();
        navigation.NavigateTo(highScoresViewModel);
    }
}
