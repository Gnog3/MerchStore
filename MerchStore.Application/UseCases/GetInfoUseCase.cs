using MerchStore.Application.Interfaces;
using MerchStore.Domain.Entities;

namespace MerchStore.Application.UseCases;

public sealed class GetInfoUseCase(
    IBoughtMerchRepository boughtMerchRepository,
    ICoinTransferRepository coinTransferRepository,
    ICurrentUserService currentUserService,
    IUserRepository userRepository)
{
    public record SentCoins(string ToUser, int Amount);

    public record ReceivedCoins(string FromUser, int Amount);

    public record CoinHistory(List<SentCoins> Sent, List<ReceivedCoins> Received);

    public record InventoryEntry(string Type, int Quantity);

    public record Response(int Coins, List<InventoryEntry> Inventory, CoinHistory CoinHistory);

    public async Task<Response> ExecuteAsync(CancellationToken ct)
    {
        var user = await userRepository.GetByIdAsync(currentUserService.Id, ct);

        var boughtMerch = await boughtMerchRepository.GetBoughtMerchByUserIdAsync(currentUserService.Id, ct);

        var inventory = boughtMerch.Select(e => new InventoryEntry(e.Type, e.Quantity)).ToList();

        var coinTransfers = await coinTransferRepository.GetCoinTransfersByUserIdAsync(currentUserService.Id, ct);

        var sentCoins = new List<SentCoins>();
        var receivedCoins = new List<ReceivedCoins>();

        foreach (var transfer in coinTransfers)
        {
            if (transfer.FromUserId == currentUserService.Id)
            {
                var toUser = await userRepository.GetByIdAsync(transfer.ToUserId, ct);
                sentCoins.Add(new SentCoins(toUser!.Username, transfer.Amount));
            }
            else
            {
                var fromUser = await userRepository.GetByIdAsync(transfer.FromUserId, ct);
                receivedCoins.Add(new ReceivedCoins(fromUser!.Username, transfer.Amount));
            }
        }

        var coinHistory = new CoinHistory(sentCoins, receivedCoins);

        return new Response(user!.Coins, inventory, coinHistory);
    }
}