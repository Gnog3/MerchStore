using MerchStore.Domain.Entities;

namespace MerchStore.Application.Interfaces;

public interface IBoughtMerchRepository
{
    public Task<BoughtMerch?> GetBoughtMerchAsync(Guid userId, string merchType, CancellationToken ct);
    public Task<List<BoughtMerch>> GetBoughtMerchByUserIdAsync(Guid userId, CancellationToken ct);
    public Task AddAsync(BoughtMerch boughtMerch, CancellationToken ct);
    public Task UpdateAsync(BoughtMerch boughtMerch, CancellationToken ct);
}