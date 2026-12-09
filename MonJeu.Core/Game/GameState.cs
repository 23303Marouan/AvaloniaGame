namespace MonJeu.Core.Game;

public enum GameState
{
    /// <summary>Between two waves: the player prepares the defense.</summary>
    WaitingForWave,

    WaveInProgress,

    /// <summary>Every wave was cleared.</summary>
    Victory,

    /// <summary>The base was destroyed.</summary>
    Defeat,
}
