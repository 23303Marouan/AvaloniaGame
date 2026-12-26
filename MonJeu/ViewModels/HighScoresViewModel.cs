using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using MonJeu.Core.Scores;

namespace MonJeu.ViewModels;

/// <summary>
/// Screen listing the best saved scores.
/// </summary>
public partial class HighScoresViewModel : ViewModelBase
{
    private readonly IHighScoreRepository repository;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEmpty))]
    private List<HighScoreItemViewModel> entries = new List<HighScoreItemViewModel>();

    public HighScoresViewModel(IHighScoreRepository repository)
    {
        this.repository = repository;
        Reload();
    }

    public bool IsEmpty { get { return Entries.Count == 0; } }

    public void Reload()
    {
        List<HighScoreItemViewModel> items = new List<HighScoreItemViewModel>();
        List<HighScore> best = repository.GetBest();
        for (int i = 0; i < best.Count; i++)
        {
            items.Add(new HighScoreItemViewModel(i + 1, best[i]));
        }

        Entries = items;
    }
}
