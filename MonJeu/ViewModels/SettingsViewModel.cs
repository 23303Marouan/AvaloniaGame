using CommunityToolkit.Mvvm.ComponentModel;
using MonJeu.Services;

namespace MonJeu.ViewModels;

/// <summary>
/// Settings screen. It changes the theme through <see cref="IThemeService"/>:
/// the view model never touches Avalonia itself.
/// </summary>
public partial class SettingsViewModel : ViewModelBase
{
    private readonly IThemeService themeService;

    [ObservableProperty]
    private bool darkModeEnabled;

    public SettingsViewModel(IThemeService themeService)
    {
        this.themeService = themeService;
        darkModeEnabled = themeService.IsDarkMode;
    }

    public string InfoText { get { return "Paramètres"; } }

    partial void OnDarkModeEnabledChanged(bool value)
    {
        themeService.IsDarkMode = value;
    }
}
