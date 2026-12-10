using MonJeu.Core.Enemies;
using MonJeu.Core.Game;

namespace MonJeu.Tests.Game;

/// <summary>
/// Test observer: remembers every notification received from a game session.
/// </summary>
internal class RecordingObserver : IGameObserver
{
    private readonly List<Enemy> killed;
    private readonly List<Enemy> reachedBase;
    private readonly List<int> wavesCleared;
    private GameState? result;

    public RecordingObserver()
    {
        killed = new List<Enemy>();
        reachedBase = new List<Enemy>();
        wavesCleared = new List<int>();
        result = null;
    }

    public List<Enemy> Killed { get { return killed; } }

    public List<Enemy> ReachedBase { get { return reachedBase; } }

    public List<int> WavesCleared { get { return wavesCleared; } }

    public GameState? Result { get { return result; } }

    public void OnEnemyKilled(Enemy enemy)
    {
        killed.Add(enemy);
    }

    public void OnEnemyReachedBase(Enemy enemy)
    {
        reachedBase.Add(enemy);
    }

    public void OnWaveCleared(int waveNumber)
    {
        wavesCleared.Add(waveNumber);
    }

    public void OnGameEnded(GameState result)
    {
        this.result = result;
    }
}
