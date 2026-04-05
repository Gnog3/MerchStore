using MerchStore.Application;
using MerchStore.Application.Interfaces;
using MerchStore.Application.UseCases;
using MerchStore.Domain.BusinessExceptions;
using MerchStore.Domain.Entities;
using Moq;

namespace MerchStore.Tests.Unit;

public class SendCoinsUseCaseTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<ICoinTransferRepository> _coinTransferRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    private SendCoinsUseCase CreateSut() => new(
        _userRepositoryMock.Object,
        _currentUserServiceMock.Object,
        _coinTransferRepositoryMock.Object,
        _unitOfWorkMock.Object);

    // Recipient not found

    [Fact]
    public async Task ExecuteAsync_WhenRecipientDoesNotExist_ThrowsAppException()
    {
        var request = new SendCoinsUseCase.Request("unknown", 50);

        _currentUserServiceMock.Setup(s => s.Id).Returns(Guid.NewGuid());
        _userRepositoryMock
            .Setup(r => r.GetByUsernameAsync(request.ToUser, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var sut = CreateSut();

        await Assert.ThrowsAsync<AppException>(() =>
            sut.ExecuteAsync(request, CancellationToken.None));
    }

    // Sending to yourself

    [Fact]
    public async Task ExecuteAsync_WhenSendingToSelf_ThrowsAppException()
    {
        var userId = Guid.NewGuid();
        var user = new User(userId, "me", "hash");
        var request = new SendCoinsUseCase.Request("me", 50);

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock
            .Setup(r => r.GetByUsernameAsync(request.ToUser, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var sut = CreateSut();

        await Assert.ThrowsAsync<AppException>(() =>
            sut.ExecuteAsync(request, CancellationToken.None));
    }

    // Not enough coins

    [Fact]
    public async Task ExecuteAsync_WhenSenderDoesNotHaveEnoughCoins_ThrowsAppException()
    {
        var senderId = Guid.NewGuid();
        var sender = new User(senderId, "sender", "hash") { Coins = 10 };
        var recipient = new User(Guid.NewGuid(), "recipient", "hash");
        var request = new SendCoinsUseCase.Request("recipient", 100);

        _currentUserServiceMock.Setup(s => s.Id).Returns(senderId);
        _userRepositoryMock.Setup(r => r.GetByUsernameAsync(request.ToUser, It.IsAny<CancellationToken>())).ReturnsAsync(recipient);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(senderId, It.IsAny<CancellationToken>())).ReturnsAsync(sender);

        var sut = CreateSut();

        await Assert.ThrowsAsync<BusinessException>(() =>
            sut.ExecuteAsync(request, CancellationToken.None));
    }

    // Successful transfer

    [Fact]
    public async Task ExecuteAsync_OnSuccessfulTransfer_DeductsCoinsFromSender()
    {
        var senderId = Guid.NewGuid();
        var sender = new User(senderId, "sender", "hash") { Coins = 500 };
        var recipient = new User(Guid.NewGuid(), "recipient", "hash") { Coins = 100 };
        var request = new SendCoinsUseCase.Request("recipient", 200);

        _currentUserServiceMock.Setup(s => s.Id).Returns(senderId);
        _userRepositoryMock.Setup(r => r.GetByUsernameAsync(request.ToUser, It.IsAny<CancellationToken>())).ReturnsAsync(recipient);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(senderId, It.IsAny<CancellationToken>())).ReturnsAsync(sender);

        var sut = CreateSut();

        await sut.ExecuteAsync(request, CancellationToken.None);

        Assert.Equal(300, sender.Coins);
    }

    [Fact]
    public async Task ExecuteAsync_OnSuccessfulTransfer_AddsCoinsToRecipient()
    {
        var senderId = Guid.NewGuid();
        var sender = new User(senderId, "sender", "hash") { Coins = 500 };
        var recipient = new User(Guid.NewGuid(), "recipient", "hash") { Coins = 100 };
        var request = new SendCoinsUseCase.Request("recipient", 200);

        _currentUserServiceMock.Setup(s => s.Id).Returns(senderId);
        _userRepositoryMock.Setup(r => r.GetByUsernameAsync(request.ToUser, It.IsAny<CancellationToken>())).ReturnsAsync(recipient);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(senderId, It.IsAny<CancellationToken>())).ReturnsAsync(sender);

        var sut = CreateSut();

        await sut.ExecuteAsync(request, CancellationToken.None);

        Assert.Equal(300, recipient.Coins);
    }

    [Fact]
    public async Task ExecuteAsync_OnSuccessfulTransfer_PersistsCoinTransferRecord()
    {
        var senderId = Guid.NewGuid();
        var recipientId = Guid.NewGuid();
        var sender = new User(senderId, "sender", "hash") { Coins = 500 };
        var recipient = new User(recipientId, "recipient", "hash");
        var request = new SendCoinsUseCase.Request("recipient", 150);

        _currentUserServiceMock.Setup(s => s.Id).Returns(senderId);
        _userRepositoryMock.Setup(r => r.GetByUsernameAsync(request.ToUser, It.IsAny<CancellationToken>())).ReturnsAsync(recipient);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(senderId, It.IsAny<CancellationToken>())).ReturnsAsync(sender);

        var sut = CreateSut();

        await sut.ExecuteAsync(request, CancellationToken.None);

        _coinTransferRepositoryMock.Verify(r => r.AddAsync(
            It.Is<CoinTransfer>(t => t.FromUserId == senderId && t.ToUserId == recipientId && t.Amount == 150),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_OnSuccessfulTransfer_SavesChanges()
    {
        var senderId = Guid.NewGuid();
        var sender = new User(senderId, "sender", "hash") { Coins = 500 };
        var recipient = new User(Guid.NewGuid(), "recipient", "hash");
        var request = new SendCoinsUseCase.Request("recipient", 50);

        _currentUserServiceMock.Setup(s => s.Id).Returns(senderId);
        _userRepositoryMock.Setup(r => r.GetByUsernameAsync(request.ToUser, It.IsAny<CancellationToken>())).ReturnsAsync(recipient);
        _userRepositoryMock.Setup(r => r.GetByIdAsync(senderId, It.IsAny<CancellationToken>())).ReturnsAsync(sender);

        var sut = CreateSut();

        await sut.ExecuteAsync(request, CancellationToken.None);

        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
