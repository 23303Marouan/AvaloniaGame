// ViewModels/MainWindowViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MonJeu.Messages;

namespace MonJeu.ViewModels;

/// <summary>
/// View model of the main window: the menu on the left and the current screen on the right.
/// It receives the navigation messages sent by the screens.
/// </summary>
public partial class MainWindowViewModel : ViewModelBase, IRecipient<NavigationMessage>
{
    private readonly IMessenger messenger;
    private readonly HomeViewModel homeViewModel;
    private readonly SettingsViewModel settingsViewModel;
    private readonly LevelsViewModel levelsViewModel;

    [ObservableProperty]
    private ViewModelBase currentViewModel;

    public MainWindowViewModel(IMessenger messenger)
    {
        this.messenger = messenger;
        messenger.Register<NavigationMessage>(this);

        settingsViewModel = new SettingsViewModel();
        homeViewModel = new HomeViewModel(messenger, settingsViewModel);
        levelsViewModel = new LevelsViewModel();
        currentViewModel = homeViewModel;
    }

    /// <summary>Called when a navigation message is received.</summary>
    public void Receive(NavigationMessage message)
    {
        CurrentViewModel = message.Value;
    }

    [RelayCommand]
    private void NavigateToHome()
    {
        messenger.Send(new NavigationMessage(homeViewModel));
    }

    [RelayCommand]
    private void NavigateToSettings()
    {
        messenger.Send(new NavigationMessage(settingsViewModel));
    }

    [RelayCommand]
    private void NavigateToLevels()
    {
        messenger.Send(new NavigationMessage(levelsViewModel));
    }
}
