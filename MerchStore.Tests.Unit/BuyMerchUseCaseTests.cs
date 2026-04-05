using MerchStore.Application;
using MerchStore.Application.Interfaces;
using MerchStore.Application.Services;
using MerchStore.Application.UseCases;
using MerchStore.Domain.Entities;
using Moq;

namespace MerchStore.Tests.Unit;

public class BuyMerchUseCaseTests
{
    private readonly Mock<IBoughtMerchRepository> _boughtMerchRepositoryMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly AvailableMerchService _availableMerchService = new();

    private BuyMerchUseCase CreateSut() => new(
        _boughtMerchRepositoryMock.Object,
        _currentUserServiceMock.Object,
        _unitOfWorkMock.Object,
        _userRepositoryMock.Object,
        _availableMerchService);
    
    [Fact]
    public async Task ExecuteAsync_WhenItemDoesNotExist_ThrowsAppException()
    {
        var request = new BuyMerchUseCase.Request("non-existent-item");
        var sut = CreateSut();

        await Assert.ThrowsAsync<AppException>(() =>
            sut.ExecuteAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserDoesNotHaveEnoughCoins_ThrowsAppException()
    {
        var userId = Guid.NewGuid();
        var user = new User(userId, "testuser", "hash") { Coins = 5 };
        var request = new BuyMerchUseCase.Request("cup"); // costs 20

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock
            .Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var sut = CreateSut();

        await Assert.ThrowsAsync<AppException>(() =>
            sut.ExecuteAsync(request, CancellationToken.None));
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserHasNotBoughtItemBefore_AddsNewBoughtMerch()
    {
        var userId = Guid.NewGuid();
        var user = new User(userId, "testuser", "hash") { Coins = 500 };
        var request = new BuyMerchUseCase.Request("cup"); // costs 20

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock
            .Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _boughtMerchRepositoryMock
            .Setup(r => r.GetBoughtMerchAsync(userId, request.Item, It.IsAny<CancellationToken>()))
            .ReturnsAsync((BoughtMerch?)null);

        var sut = CreateSut();

        await sut.ExecuteAsync(request, CancellationToken.None);

        _boughtMerchRepositoryMock.Verify(r => r.AddAsync(
            It.Is<BoughtMerch>(b => b.UserId == userId && b.Type == request.Item && b.Quantity == 1),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserHasNotBoughtItemBefore_DeductsCorrectCoinAmount()
    {
        var userId = Guid.NewGuid();
        var user = new User(userId, "testuser", "hash") { Coins = 500 };
        var request = new BuyMerchUseCase.Request("cup"); // costs 20

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock
            .Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _boughtMerchRepositoryMock
            .Setup(r => r.GetBoughtMerchAsync(userId, request.Item, It.IsAny<CancellationToken>()))
            .ReturnsAsync((BoughtMerch?)null);

        var sut = CreateSut();

        await sut.ExecuteAsync(request, CancellationToken.None);

        Assert.Equal(480, user.Coins);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserHasNotBoughtItemBefore_SavesChanges()
    {
        var userId = Guid.NewGuid();
        var user = new User(userId, "testuser", "hash") { Coins = 500 };
        var request = new BuyMerchUseCase.Request("cup");

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock
            .Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _boughtMerchRepositoryMock
            .Setup(r => r.GetBoughtMerchAsync(userId, request.Item, It.IsAny<CancellationToken>()))
            .ReturnsAsync((BoughtMerch?)null);

        var sut = CreateSut();

        await sut.ExecuteAsync(request, CancellationToken.None);

        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserHasAlreadyBoughtItem_IncrementsQuantity()
    {
        var userId = Guid.NewGuid();
        var user = new User(userId, "testuser", "hash") { Coins = 500 };
        var request = new BuyMerchUseCase.Request("cup");
        var existingBoughtMerch = new BoughtMerch { Id = Guid.NewGuid(), UserId = userId, Type = "cup", Quantity = 2 };

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock
            .Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _boughtMerchRepositoryMock
            .Setup(r => r.GetBoughtMerchAsync(userId, request.Item, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingBoughtMerch);

        var sut = CreateSut();

        await sut.ExecuteAsync(request, CancellationToken.None);

        Assert.Equal(3, existingBoughtMerch.Quantity);
        _boughtMerchRepositoryMock.Verify(r => r.UpdateAsync(existingBoughtMerch, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserHasAlreadyBoughtItem_DoesNotAddNewRecord()
    {
        var userId = Guid.NewGuid();
        var user = new User(userId, "testuser", "hash") { Coins = 500 };
        var request = new BuyMerchUseCase.Request("cup");
        var existingBoughtMerch = new BoughtMerch { Id = Guid.NewGuid(), UserId = userId, Type = "cup", Quantity = 1 };

        _currentUserServiceMock.Setup(s => s.Id).Returns(userId);
        _userRepositoryMock
            .Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _boughtMerchRepositoryMock
            .Setup(r => r.GetBoughtMerchAsync(userId, request.Item, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingBoughtMerch);

        var sut = CreateSut();

        await sut.ExecuteAsync(request, CancellationToken.None);

        _boughtMerchRepositoryMock.Verify(r => r.AddAsync(It.IsAny<BoughtMerch>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}