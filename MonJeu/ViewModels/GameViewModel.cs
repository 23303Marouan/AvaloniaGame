// ViewModels/GameViewModel.cs
namespace MonJeu.ViewModels;

/// <summary>
/// Game screen. A new instance is created for each game.
/// </summary>
public class GameViewModel : ViewModelBase
{
    public string Title { get { return "Partie en cours"; } }
}
