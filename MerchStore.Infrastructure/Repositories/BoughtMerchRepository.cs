using MerchStore.Application.Interfaces;
using MerchStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MerchStore.Infrastructure.Repositories;

public class BoughtMerchRepository(AppDbContext ctx) : IBoughtMerchRepository
{
    public Task<BoughtMerch?> GetBoughtMerchAsync(Guid userId, string merchType, CancellationToken ct)
    {
        return ctx.BoughtMerch.Where(o => o.UserId == userId && o.Type == merchType).FirstOrDefaultAsync(ct);
    }

    public Task<List<BoughtMerch>> GetBoughtMerchByUserIdAsync(Guid userId, CancellationToken ct)
    {
        return ctx.BoughtMerch.Where(o => o.UserId == userId).ToListAsync(ct);
    }

    public Task AddAsync(BoughtMerch boughtMerch, CancellationToken ct)
    {
        ctx.Add(boughtMerch);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(BoughtMerch boughtMerch, CancellationToken ct)
    {
        ctx.Update(boughtMerch);
        return Task.CompletedTask;
    }
}