using MonJeu.ViewModels;

namespace MonJeu.Services;

/// <summary>
/// Changes the screen shown in the main window. The screens only know
/// this small interface, not the main window (interface segregation).
/// </summary>
public interface INavigationService
{
    void NavigateTo(ViewModelBase page);

    void GoHome();
}
