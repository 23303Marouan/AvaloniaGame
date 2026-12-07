using MonJeu.Core.Enemies;

namespace MonJeu.Core.Towers;

/// <summary>
/// Decorator pattern: wraps another attack to add a behavior to it,
/// like the Border widget of the course wraps its child. The wrapped
/// attack is done first, then the subclass adds its own effect.
/// Decorators can be stacked (slow + burn…) without new subclasses.
/// </summary>
public abstract class AttackDecorator : ITowerAttack
{
    private readonly ITowerAttack inner;

    public AttackDecorator(ITowerAttack inner)
    {
        this.inner = inner;
    }

    /// <summary>A decorated attack keeps the identifier of the attack it wraps.</summary>
    public string Id { get { return inner.Id; } }

    public void Attack(Tower tower, Enemy target, List<Enemy> enemies)
    {
        inner.Attack(tower, target, enemies);
        AddEffect(tower, target);
    }

    /// <summary>The behavior added by the decorator.</summary>
    public abstract void AddEffect(Tower tower, Enemy target);
}
