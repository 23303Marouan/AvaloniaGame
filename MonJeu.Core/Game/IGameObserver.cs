using MonJeu.Core.Enemies;

namespace MonJeu.Core.Game;

/// <summary>
/// Observer pattern: an object that wants to be told what happens in a
/// game subscribes to the <see cref="GameSession"/> (the observable).
/// The game never knows who listens: the interface only depends on this contract.
/// </summary>
public interface IGameObserver
{
    /// <summary>An enemy was killed (its reward is already added to the gold).</summary>
    void OnEnemyKilled(Enemy enemy);

    /// <summary>An enemy reached the base (the damage is already dealt).</summary>
    void OnEnemyReachedBase(Enemy enemy);

    /// <summary>A wave was cleared.</summary>
    void OnWaveCleared(int waveNumber);

    /// <summary>The game is over: <see cref="GameState.Victory"/> or <see cref="GameState.Defeat"/>.</summary>
    void OnGameEnded(GameState result);
}
