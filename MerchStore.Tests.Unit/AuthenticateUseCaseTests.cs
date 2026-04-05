using MerchStore.Application;
using MerchStore.Application.Interfaces;
using MerchStore.Application.UseCases;
using MerchStore.Domain.Entities;
using Moq;

namespace MerchStore.Tests.Unit;

public class AuthenticateUseCaseTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<ITokenProvider> _tokenProviderMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();

    private AuthenticateUseCase CreateSut() => new(
        _userRepositoryMock.Object,
        _unitOfWorkMock.Object,
        _tokenProviderMock.Object,
        _passwordHasherMock.Object);

    // Registration

    [Fact]
    public async Task ExecuteAsync_WhenUserDoesNotExist_RegistersNewUser()
    {
        var request = new AuthenticateUseCase.Request("newuser", "password123");

        _userRepositoryMock
            .Setup(r => r.GetByUsernameAsync(request.Username, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _passwordHasherMock
            .Setup(h => h.Hash(request.Password))
            .Returns("hashed_password");

        _tokenProviderMock
            .Setup(t => t.Create(It.IsAny<User>()))
            .Returns("jwt_token");

        var sut = CreateSut();

        var response = await sut.ExecuteAsync(request, CancellationToken.None);

        Assert.Equal("jwt_token", response.Token);

        _userRepositoryMock.Verify(r => r.AddAsync(
            It.Is<User>(u => u.Username == request.Username && u.PasswordHash == "hashed_password"),
            It.IsAny<CancellationToken>()), Times.Once);

        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserDoesNotExist_HashesPasswordBeforeStoring()
    {
        var request = new AuthenticateUseCase.Request("newuser", "plaintext");

        _userRepositoryMock
            .Setup(r => r.GetByUsernameAsync(request.Username, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _passwordHasherMock
            .Setup(h => h.Hash(request.Password))
            .Returns("hashed_value");

        _tokenProviderMock
            .Setup(t => t.Create(It.IsAny<User>()))
            .Returns("token");

        var sut = CreateSut();
        
        await sut.ExecuteAsync(request, CancellationToken.None);
        
        _passwordHasherMock.Verify(h => h.Hash("plaintext"), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserDoesNotExist_ReturnsTokenForNewUser()
    {
        var request = new AuthenticateUseCase.Request("brand_new", "pass");
        const string expectedToken = "new_user_token";

        _userRepositoryMock
            .Setup(r => r.GetByUsernameAsync(request.Username, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _passwordHasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hash");

        _tokenProviderMock
            .Setup(t => t.Create(It.IsAny<User>()))
            .Returns(expectedToken);

        var sut = CreateSut();
        
        var response = await sut.ExecuteAsync(request, CancellationToken.None);

        Assert.Equal(expectedToken, response.Token);
    }

    // Login

    [Fact]
    public async Task ExecuteAsync_WhenUserExistsAndPasswordIsCorrect_ReturnsToken()
    {
        var existingUser = new User(Guid.NewGuid(), "existinguser", "stored_hash");
        var request = new AuthenticateUseCase.Request(existingUser.Username, "correct_password");
        const string expectedToken = "valid_token";

        _userRepositoryMock
            .Setup(r => r.GetByUsernameAsync(request.Username, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);

        _passwordHasherMock
            .Setup(h => h.Verify(request.Password, existingUser.PasswordHash))
            .Returns(true);

        _tokenProviderMock
            .Setup(t => t.Create(existingUser))
            .Returns(expectedToken);

        var sut = CreateSut();

        var response = await sut.ExecuteAsync(request, CancellationToken.None);

        Assert.Equal(expectedToken, response.Token);
    }

    // Invalid password

    [Fact]
    public async Task ExecuteAsync_WhenUserExistsAndPasswordIsWrong_ThrowsAppException()
    {
        var existingUser = new User(Guid.NewGuid(), "existinguser", "stored_hash");
        var request = new AuthenticateUseCase.Request(existingUser.Username, "wrong_password");

        _userRepositoryMock
            .Setup(r => r.GetByUsernameAsync(request.Username, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);

        _passwordHasherMock
            .Setup(h => h.Verify(request.Password, existingUser.PasswordHash))
            .Returns(false);

        var sut = CreateSut();

        await Assert.ThrowsAsync<AppException>(() =>
            sut.ExecuteAsync(request, CancellationToken.None));
    }
}