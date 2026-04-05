using MerchStore.Application.Interfaces;
using MerchStore.Domain.Entities;

namespace MerchStore.Application.UseCases;

public sealed class AuthenticateUseCase(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    ITokenProvider tokenProvider,
    IPasswordHasher passwordHasher)
{
    public sealed record Request(string Username, string Password);

    public sealed record Response(string Token);

    public async Task<Response> ExecuteAsync(Request request, CancellationToken ct)
    {
        var user = await userRepository.GetByUsernameAsync(request.Username, ct);
        if (user is null)
        {
            return await Register(request, ct);
        }

        return Login(request, user);
    }

    private async Task<Response> Register(Request request, CancellationToken ct)
    {
        var passwordHash = passwordHasher.Hash(request.Password);
        var user = new User(Guid.NewGuid(), request.Username, passwordHash);

        await userRepository.AddAsync(user, ct);
        await unitOfWork.SaveChangesAsync(ct);
        
        var token = tokenProvider.Create(user);
        return new Response(token);
    }

    private Response Login(Request request, User user)
    {
        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new AppException("Invalid password");
        }

        var token = tokenProvider.Create(user);
        return new Response(token);
    }
}