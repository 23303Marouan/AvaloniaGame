using MonJeu.Core.Common;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Towers;

/// <summary>
/// What happens when a tower shoots (Strategy pattern): single hit or area damage.
/// Effects (slow, burn…) are added around an attack with decorators.
/// </summary>
public interface ITowerAttack : IIdentifiable
{
    /// <param name="tower">The tower that shoots.</param>
    /// <param name="target">The enemy chosen by the targeting strategy.</param>
    /// <param name="enemies">All the enemies on the board.</param>
    void Attack(Tower tower, Enemy target, List<Enemy> enemies);
}
