// ViewModels/HomeViewModel.cs
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MonJeu.Messages;

namespace MonJeu.ViewModels;

/// <summary>
/// Home screen.
/// </summary>
public partial class HomeViewModel : ViewModelBase
{
    private readonly IMessenger messenger;
    private readonly SettingsViewModel settingsViewModel;

    public HomeViewModel(IMessenger messenger, SettingsViewModel settingsViewModel)
    {
        this.messenger = messenger;
        this.settingsViewModel = settingsViewModel;
    }

    public string Greeting { get { return "Bienvenue sur l'écran d'accueil !"; } }

    /// <summary>Each click starts a new game.</summary>
    [RelayCommand]
    private void StartGame()
    {
        messenger.Send(new NavigationMessage(new GameViewModel()));
    }

    [RelayCommand]
    private void NavigateToSettings()
    {
        messenger.Send(new NavigationMessage(settingsViewModel));
    }
}
