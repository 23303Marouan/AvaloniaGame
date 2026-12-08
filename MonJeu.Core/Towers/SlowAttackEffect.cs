namespace MonJeu.Core.Towers;

/// <summary>The "slow" effect of the towers file.</summary>
public class SlowAttackEffect : IAttackEffect
{
    public string Id { get { return "slow"; } }

    public ITowerAttack Decorate(ITowerAttack attack)
    {
        return new SlowAttackDecorator(attack);
    }
}
