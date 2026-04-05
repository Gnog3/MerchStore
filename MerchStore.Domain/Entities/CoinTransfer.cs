namespace MerchStore.Domain.Entities;

public sealed record CoinTransfer(
    Guid Id,
    Guid FromUserId,
    Guid ToUserId,
    int Amount
);