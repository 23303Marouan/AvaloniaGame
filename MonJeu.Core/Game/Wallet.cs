namespace MonJeu.Core.Game;

/// <summary>
/// Gold of the player. Only this class can change the amount (encapsulation):
/// it can never become negative.
/// </summary>
public class Wallet
{
    private int gold;

    public Wallet(int startingGold)
    {
        if (startingGold < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(startingGold), "The gold cannot be negative.");
        }

        gold = startingGold;
    }

    public int Gold { get { return gold; } }

    public bool CanAfford(int amount)
    {
        return amount <= gold;
    }

    /// <returns>False (and nothing is spent) when there is not enough gold.</returns>
    public bool TrySpend(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "The amount cannot be negative.");
        }

        if (!CanAfford(amount))
        {
            return false;
        }

        gold -= amount;
        return true;
    }

    public void Earn(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "The amount cannot be negative.");
        }

        gold += amount;
    }
}
