using MerchStore.Domain.Entities;

namespace MerchStore.Application.Interfaces;

public interface ICoinTransferRepository
{
    Task AddAsync(CoinTransfer transfer, CancellationToken ct);
    Task<List<CoinTransfer>> GetCoinTransfersByUserIdAsync(Guid userId, CancellationToken ct);
}