using MerchStore.Application.Interfaces;

namespace MerchStore.Infrastructure;

public sealed class UnitOfWork(AppDbContext ctx) : IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken ct)
    {
        return ctx.SaveChangesAsync(ct);
    }
}