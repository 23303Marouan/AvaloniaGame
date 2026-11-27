// ViewModels/GameViewModel.cs
namespace MonJeu.ViewModels;

/// <summary>
/// Game screen. A new instance is created for each game.
/// </summary>
public sealed class GameViewModel : ViewModelBase
{
    public string Title => "Partie en cours";
}
