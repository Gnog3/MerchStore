using MerchStore.Domain.BusinessExceptions;
using MerchStore.Domain.Entities;

namespace MerchStore.Tests.Unit;

public class UserTransferToTests
{
    private static User CreateUser(int coins = 500)
    {
        var user = new User(Guid.NewGuid(), "testuser", "hashedpassword")
        {
            Coins = coins
        };
        return user;
    }

    [Fact]
    public void TransferTo_SufficientCoins_TransfersSuccessfully()
    {
        var sender = CreateUser(coins: 500);
        var receiver = CreateUser(coins: 100);

        sender.TransferTo(receiver, 200);

        Assert.Equal(300, receiver.Coins);
        Assert.Equal(300, receiver.Coins);
    }

    [Fact]
    public void TransferTo_ExactBalance_TransfersSuccessfully()
    {
        var sender = CreateUser(coins: 300);
        var receiver = CreateUser(coins: 0);

        sender.TransferTo(receiver, 300);

        Assert.Equal(0, sender.Coins);
        Assert.Equal(300, receiver.Coins);
    }

    [Fact]
    public void TransferTo_InsufficientCoins_ThrowsBusinessException()
    {
        var sender = CreateUser(coins: 100);
        var receiver = CreateUser(coins: 50);

        Assert.Throws<BusinessException>(() => sender.TransferTo(receiver, 200));

        Assert.Equal(100, sender.Coins);
        Assert.Equal(50, receiver.Coins);
    }

    [Fact]
    public void TransferTo_ZeroAmount_ThrowsBusinessException()
    {
        var sender = CreateUser(coins: 500);
        var receiver = CreateUser(coins: 100);

        Assert.Throws<BusinessException>(() => { sender.TransferTo(receiver, 0); });

        Assert.Equal(500, sender.Coins);
        Assert.Equal(100, receiver.Coins);
    }

    [Fact]
    public void TransferTo_NegativeAmount_ThrowsBusinessException()
    {
        var sender = CreateUser(coins: 500);
        var receiver = CreateUser(coins: 100);
        
        Assert.Throws<BusinessException>(() => { sender.TransferTo(receiver, -50); });
        
        Assert.Equal(500, sender.Coins);
        Assert.Equal(100, receiver.Coins);
    }
}