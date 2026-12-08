namespace MonJeu.Core.Towers;

/// <summary>The "burn" effect of the towers file.</summary>
public class BurnAttackEffect : IAttackEffect
{
    public string Id { get { return "burn"; } }

    public ITowerAttack Decorate(ITowerAttack attack)
    {
        return new BurnAttackDecorator(attack);
    }
}
