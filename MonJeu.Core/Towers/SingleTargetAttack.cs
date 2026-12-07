using MonJeu.Core.Enemies;

namespace MonJeu.Core.Towers;

/// <summary>Damages the target only.</summary>
public class SingleTargetAttack : ITowerAttack
{
    public string Id { get { return "single"; } }

    public void Attack(Tower tower, Enemy target, List<Enemy> enemies)
    {
        target.TakeDamage(tower.Level.Damage, tower.Definition.DamageType);
    }
}
