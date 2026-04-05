using MerchStore.Application.Interfaces;
using MerchStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MerchStore.Infrastructure.Repositories;

public sealed class UserRepository(AppDbContext ctx) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return ctx.Users.FindAsync([id], ct).AsTask();
    }

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct)
    {
        return ctx.Users.FirstOrDefaultAsync(u => u.Username == username, ct);
    }

    public Task AddAsync(User user, CancellationToken ct)
    {
        ctx.Users.Add(user);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(User user, CancellationToken ct)
    {
        ctx.Users.Update(user);
        return Task.CompletedTask;
    }
}