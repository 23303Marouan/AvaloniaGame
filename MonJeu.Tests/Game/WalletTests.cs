using MonJeu.Core.Game;

namespace MonJeu.Tests.Game;

public class WalletTests
{
    [Fact]
    public void TrySpend_WithEnoughGold_RemovesIt()
    {
        Wallet wallet = new Wallet(100);

        Assert.True(wallet.TrySpend(60));
        Assert.Equal(40, wallet.Gold);
    }

    [Fact]
    public void TrySpend_WithoutEnoughGold_ChangesNothing()
    {
        Wallet wallet = new Wallet(50);

        Assert.False(wallet.TrySpend(60));
        Assert.Equal(50, wallet.Gold);
    }

    [Fact]
    public void Earn_AddsGold()
    {
        Wallet wallet = new Wallet(0);

        wallet.Earn(25);

        Assert.Equal(25, wallet.Gold);
    }
}
