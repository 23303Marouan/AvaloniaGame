namespace MonJeu.Core.Game;

/// <summary>Result of a tower construction request.</summary>
public enum BuildResult
{
    Built,
    NotBuildable,
    Occupied,
    NotEnoughGold,
    GameOver,
}
