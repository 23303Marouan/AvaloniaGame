using System;
using CommunityToolkit.Mvvm.ComponentModel;
using MonJeu.ViewModels;

namespace MonJeu.Services;

/// <summary>
/// Keeps the current screen. It is observable (INotifyPropertyChanged):
/// the main window is bound to <see cref="CurrentPage"/> and updates itself.
/// </summary>
public partial class NavigationService : ObservableObject, INavigationService
{
    private ViewModelBase? homePage;

    [ObservableProperty]
    private ViewModelBase? currentPage;

    /// <summary>The home screen is given after its creation, because it needs this service.</summary>
    public void SetHomePage(ViewModelBase page)
    {
        homePage = page;
        NavigateTo(page);
    }

    public void NavigateTo(ViewModelBase page)
    {
        CurrentPage = page;
    }

    public void GoHome()
    {
        if (homePage != null)
        {
            NavigateTo(homePage);
        }
    }

    /// <summary>Stops the game loop of a game screen that is left.</summary>
    partial void OnCurrentPageChanged(ViewModelBase? oldValue, ViewModelBase? newValue)
    {
        if (oldValue is IDisposable && oldValue != newValue)
        {
            IDisposable disposable = (IDisposable)oldValue;
            disposable.Dispose();
        }
    }
}
