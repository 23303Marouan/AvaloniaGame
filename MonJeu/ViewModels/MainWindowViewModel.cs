using CommunityToolkit.Mvvm.Input;
using MonJeu.Services;

namespace MonJeu.ViewModels;

/// <summary>
/// View model of the main window: the menu on the left and the current
/// screen on the right (given by the navigation service).
/// </summary>
public partial class MainWindowViewModel : ViewModelBase
{
    private readonly NavigationService navigation;
    private readonly LevelsViewModel levelsViewModel;
    private readonly HighScoresViewModel highScoresViewModel;
    private readonly SettingsViewModel settingsViewModel;

    /// <remarks>The screens are created by the composition root (App) and given here.</remarks>
    public MainWindowViewModel(
        NavigationService navigation,
        LevelsViewModel levelsViewModel,
        HighScoresViewModel highScoresViewModel,
        SettingsViewModel settingsViewModel)
    {
        this.navigation = navigation;
        this.levelsViewModel = levelsViewModel;
        this.highScoresViewModel = highScoresViewModel;
        this.settingsViewModel = settingsViewModel;
    }

    /// <summary>The window is bound to Navigation.CurrentPage.</summary>
    public NavigationService Navigation { get { return navigation; } }

    [RelayCommand]
    private void NavigateToHome()
    {
        navigation.GoHome();
    }

    [RelayCommand]
    private void NavigateToSettings()
    {
        navigation.NavigateTo(settingsViewModel);
    }

    [RelayCommand]
    private void NavigateToLevels()
    {
        levelsViewModel.Reload();
        navigation.NavigateTo(levelsViewModel);
    }

    [RelayCommand]
    private void NavigateToHighScores()
    {
        highScoresViewModel.Reload();
        navigation.NavigateTo(highScoresViewModel);
    }
}
