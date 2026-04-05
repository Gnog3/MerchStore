using MerchStore.Application.Interfaces;
using MerchStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MerchStore.Infrastructure.Repositories;

public sealed class CoinTransferRepository(AppDbContext ctx) : ICoinTransferRepository
{
    public Task AddAsync(CoinTransfer transfer, CancellationToken ct)
    {
        ctx.CoinTransfers.Add(transfer);
        return Task.CompletedTask;
    }

    public Task<List<CoinTransfer>> GetCoinTransfersByUserIdAsync(Guid userId, CancellationToken ct)
    {
        return ctx.CoinTransfers.Where(o => o.FromUserId == userId || o.ToUserId == userId).ToListAsync(ct);
    }
}