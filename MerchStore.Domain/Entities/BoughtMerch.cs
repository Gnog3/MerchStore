namespace MerchStore.Domain.Entities;

public sealed class BoughtMerch
{
    public required Guid Id { get; init; }
    public required Guid UserId { get; init; }
    public required string Type { get; init; }
    public required int Quantity { get; set; }
}