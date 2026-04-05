using MerchStore.Application.Interfaces;
using MerchStore.Application.Services;
using MerchStore.Domain.Entities;

namespace MerchStore.Application.UseCases;

public sealed class BuyMerchUseCase(
    IBoughtMerchRepository boughtMerchRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork,
    IUserRepository userRepository,
    AvailableMerchService availableMerchService)
{
    public sealed record Request(string Item);

    public async Task ExecuteAsync(Request request, CancellationToken ct)
    {
        var price = availableMerchService.GetMerchPrice(request.Item);
        if (price is null)
        {
            throw new AppException("Merch not found");
        }

        var user = await userRepository.GetByIdAsync(currentUserService.Id, ct);
        if (user!.Coins < price)
        {
            throw new AppException("Not enough coins");
        }

        user.Coins -= price.Value;

        var boughtMerch = await boughtMerchRepository.GetBoughtMerchAsync(user.Id, request.Item, ct);
        if (boughtMerch is not null)
        {
            boughtMerch.Quantity += 1;
            await boughtMerchRepository.UpdateAsync(boughtMerch, ct);
        }
        else
        {
            boughtMerch = new BoughtMerch
            {
                Id = Guid.NewGuid(),
                UserId = currentUserService.Id,
                Type = request.Item,
                Quantity = 1
            };
            await boughtMerchRepository.AddAsync(boughtMerch, ct);
        }

        await unitOfWork.SaveChangesAsync(ct);
    }
}