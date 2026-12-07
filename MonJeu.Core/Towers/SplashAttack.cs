using MonJeu.Core.Common;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Towers;

/// <summary>
/// Damages every enemy around the target.
/// Parameter: <c>splashRadius</c> (tiles, default 1).
/// </summary>
public class SplashAttack : ITowerAttack
{
    public const string RadiusParameter = "splashRadius";

    public string Id { get { return "splash"; } }

    public void Attack(Tower tower, Enemy target, List<Enemy> enemies)
    {
        double radius = tower.Definition.GetParameter(RadiusParameter, 1);
        Vector2D impact = target.Position;
        foreach (Enemy enemy in enemies)
        {
            if (enemy.IsAlive && tower.CanHit(enemy) && enemy.Position.DistanceTo(impact) <= radius)
            {
                enemy.TakeDamage(tower.Level.Damage, tower.Definition.DamageType);
            }
        }
    }
}
