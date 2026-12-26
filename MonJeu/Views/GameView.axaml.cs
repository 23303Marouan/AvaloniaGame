// Views/GameView.axaml.cs
using Avalonia.Controls;
using Avalonia.Input;
using MonJeu.ViewModels;

namespace MonJeu.Views;

public partial class GameView : UserControl
{
    public GameView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Turns a click on the board into a position in tiles for the view model.
    /// The view only converts the input: the decision is taken by the view model.
    /// </summary>
    private void OnBoardPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!(DataContext is GameViewModel) || !(sender is Control))
        {
            return;
        }

        GameViewModel viewModel = (GameViewModel)DataContext;
        Control board = (Control)sender;
        PointerPoint point = e.GetCurrentPoint(board);
        if (point.Properties.IsRightButtonPressed)
        {
            viewModel.CancelAction();
            return;
        }

        viewModel.OnBoardClicked(point.Position.X / BoardLayout.TileSize, point.Position.Y / BoardLayout.TileSize);
    }
}
