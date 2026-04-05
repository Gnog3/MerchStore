using MerchStore.Application.Interfaces;
using MerchStore.Application.UseCases;
using MerchStore.Domain.Entities;
using Moq;

namespace MerchStore.Tests.Unit;

public class GetInfoUseCaseTests
{
    private readonly Mock<IBoughtMerchRepository> _boughtMerchRepositoryMock = new();
    private readonly Mock<ICoinTransferRepository> _coinTransferRepositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();

    private GetInfoUseCase CreateSut() => new(
        _boughtMerchRepositoryMock.Object,
        _coinTransferRepositoryMock.Object,
        _currentUserServiceMock.Object,
        _userRepositoryMock.Object);

    // Coins

    [Fact]
    public async Task ExecuteAsync_ReturnsCurrentUserCoinBalance()
    {
        var userId = Guid.NewGuid();
        var user = new User(userId, "testuser", "hash") { Coins = 350 };

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _boughtMerchRepositoryMock.Setup(r => r.GetBoughtMerchByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _coinTransferRepositoryMock.Setup(r => r.GetCoinTransfersByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var sut = CreateSut();

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Equal(350, response.Coins);
    }

    // Inventory

    [Fact]
    public async Task ExecuteAsync_WhenUserHasNoBoughtMerch_ReturnsEmptyInventory()
    {
        var userId = Guid.NewGuid();
        var user = new User(userId, "testuser", "hash");

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _boughtMerchRepositoryMock.Setup(r => r.GetBoughtMerchByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _coinTransferRepositoryMock.Setup(r => r.GetCoinTransfersByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var sut = CreateSut();

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Empty(response.Inventory);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserHasBoughtMerch_ReturnsCorrectInventoryEntries()
    {
        var userId = Guid.NewGuid();
        var user = new User(userId, "testuser", "hash");
        var boughtMerch = new List<BoughtMerch>
        {
            new() { Id = Guid.NewGuid(), UserId = userId, Type = "cup", Quantity = 2 },
            new() { Id = Guid.NewGuid(), UserId = userId, Type = "t-shirt", Quantity = 1 }
        };

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _boughtMerchRepositoryMock.Setup(r => r.GetBoughtMerchByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(boughtMerch);
        _coinTransferRepositoryMock.Setup(r => r.GetCoinTransfersByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var sut = CreateSut();

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Equal(2, response.Inventory.Count);
        Assert.Contains(response.Inventory, e => e.Type == "cup" && e.Quantity == 2);
        Assert.Contains(response.Inventory, e => e.Type == "t-shirt" && e.Quantity == 1);
    }

    // Coin history - no transfers

    [Fact]
    public async Task ExecuteAsync_WhenUserHasNoTransfers_ReturnsEmptyCoinHistory()
    {
        var userId = Guid.NewGuid();
        var user = new User(userId, "testuser", "hash");

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _boughtMerchRepositoryMock.Setup(r => r.GetBoughtMerchByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _coinTransferRepositoryMock.Setup(r => r.GetCoinTransfersByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var sut = CreateSut();

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Empty(response.CoinHistory.Sent);
        Assert.Empty(response.CoinHistory.Received);
    }

    // Coin history - sent

    [Fact]
    public async Task ExecuteAsync_WhenUserHasSentCoins_ReturnsSentEntryWithRecipientUsername()
    {
        var userId = Guid.NewGuid();
        var recipientId = Guid.NewGuid();
        var user = new User(userId, "sender", "hash");
        var recipient = new User(recipientId, "recipient", "hash");
        var transfers = new List<CoinTransfer>
        {
            new(Guid.NewGuid(), userId, recipientId, 100)
        };

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(recipientId, It.IsAny<CancellationToken>())).ReturnsAsync(recipient);
        _boughtMerchRepositoryMock.Setup(r => r.GetBoughtMerchByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _coinTransferRepositoryMock.Setup(r => r.GetCoinTransfersByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(transfers);

        var sut = CreateSut();

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Single(response.CoinHistory.Sent);
        Assert.Equal("recipient", response.CoinHistory.Sent[0].ToUser);
        Assert.Equal(100, response.CoinHistory.Sent[0].Amount);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserHasSentCoins_ReceivedListRemainsEmpty()
    {
        var userId = Guid.NewGuid();
        var recipientId = Guid.NewGuid();
        var user = new User(userId, "sender", "hash");
        var recipient = new User(recipientId, "recipient", "hash");
        var transfers = new List<CoinTransfer>
        {
            new(Guid.NewGuid(), userId, recipientId, 50)
        };

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(recipientId, It.IsAny<CancellationToken>())).ReturnsAsync(recipient);
        _boughtMerchRepositoryMock.Setup(r => r.GetBoughtMerchByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _coinTransferRepositoryMock.Setup(r => r.GetCoinTransfersByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(transfers);

        var sut = CreateSut();

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Empty(response.CoinHistory.Received);
    }

    // Coin history - received

    [Fact]
    public async Task ExecuteAsync_WhenUserHasReceivedCoins_ReturnsReceivedEntryWithSenderUsername()
    {
        var userId = Guid.NewGuid();
        var senderId = Guid.NewGuid();
        var user = new User(userId, "recipient", "hash");
        var sender = new User(senderId, "sender", "hash");
        var transfers = new List<CoinTransfer>
        {
            new(Guid.NewGuid(), senderId, userId, 75)
        };

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(senderId, It.IsAny<CancellationToken>())).ReturnsAsync(sender);
        _boughtMerchRepositoryMock.Setup(r => r.GetBoughtMerchByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _coinTransferRepositoryMock.Setup(r => r.GetCoinTransfersByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(transfers);

        var sut = CreateSut();

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Single(response.CoinHistory.Received);
        Assert.Equal("sender", response.CoinHistory.Received[0].FromUser);
        Assert.Equal(75, response.CoinHistory.Received[0].Amount);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserHasReceivedCoins_SentListRemainsEmpty()
    {
        var userId = Guid.NewGuid();
        var senderId = Guid.NewGuid();
        var user = new User(userId, "recipient", "hash");
        var sender = new User(senderId, "sender", "hash");
        var transfers = new List<CoinTransfer>
        {
            new(Guid.NewGuid(), senderId, userId, 75)
        };

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(senderId, It.IsAny<CancellationToken>())).ReturnsAsync(sender);
        _boughtMerchRepositoryMock.Setup(r => r.GetBoughtMerchByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _coinTransferRepositoryMock.Setup(r => r.GetCoinTransfersByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(transfers);

        var sut = CreateSut();

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Empty(response.CoinHistory.Sent);
    }

    // Coin history - mixed transfers

    [Fact]
    public async Task ExecuteAsync_WhenUserHasBothSentAndReceivedCoins_PopulatesBothLists()
    {
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var user = new User(userId, "me", "hash");
        var otherUser = new User(otherUserId, "other", "hash");
        var transfers = new List<CoinTransfer>
        {
            new(Guid.NewGuid(), userId, otherUserId, 200),
            new(Guid.NewGuid(), otherUserId, userId, 50)
        };

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(otherUserId, It.IsAny<CancellationToken>())).ReturnsAsync(otherUser);
        _boughtMerchRepositoryMock.Setup(r => r.GetBoughtMerchByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _coinTransferRepositoryMock.Setup(r => r.GetCoinTransfersByUserIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(transfers);

        var sut = CreateSut();

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Single(response.CoinHistory.Sent);
        Assert.Equal("other", response.CoinHistory.Sent[0].ToUser);
        Assert.Equal(200, response.CoinHistory.Sent[0].Amount);

        Assert.Single(response.CoinHistory.Received);
        Assert.Equal("other", response.CoinHistory.Received[0].FromUser);
        Assert.Equal(50, response.CoinHistory.Received[0].Amount);
    }
}
