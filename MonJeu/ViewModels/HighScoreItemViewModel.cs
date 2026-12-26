using System;
using System.Globalization;
using MonJeu.Core.Scores;

namespace MonJeu.ViewModels;

/// <summary>A line of the high score table.</summary>
public class HighScoreItemViewModel
{
    private readonly int rank;
    private readonly HighScore score;

    public HighScoreItemViewModel(int rank, HighScore score)
    {
        this.rank = rank;
        this.score = score;
    }

    public string Rank { get { return String.Format("{0}.", rank); } }

    public string PlayerName { get { return score.PlayerName; } }

    public string Score { get { return score.Score.ToString("N0", CultureInfo.GetCultureInfo("fr-FR")); } }

    public string Level { get { return score.LevelName; } }

    public string Result
    {
        get
        {
            if (score.Victory)
            {
                return "Victoire";
            }

            return String.Format("{0} vague(s)", score.WavesCleared);
        }
    }

    public string Date { get { return score.Date.ToString("dd/MM/yyyy"); } }
}
