using MerchStore.Application.Interfaces;
using MerchStore.Domain.Entities;

namespace MerchStore.Application.UseCases;

public sealed class SendCoinsUseCase(
    IUserRepository userRepository,
    ICurrentUserService currentUserService,
    ICoinTransferRepository coinTransferRepository,
    IUnitOfWork unitOfWork)
{
    public sealed record Request(string ToUser, int Amount);

    public async Task ExecuteAsync(Request request, CancellationToken ct)
    {
        var fromUserId = currentUserService.Id;
        var toUser = await userRepository.GetByUsernameAsync(request.ToUser, ct)
                     ?? throw new AppException("Recipient user not found");

        if (fromUserId == toUser.Id)
            throw new AppException("Cannot send coins to yourself");

        var fromUser = await userRepository.GetByIdAsync(fromUserId, ct);

        fromUser!.TransferTo(toUser, request.Amount);

        var coinTransfer = new CoinTransfer(Guid.NewGuid(), fromUserId, toUser.Id, request.Amount);
        await coinTransferRepository.AddAsync(coinTransfer, ct);

        await unitOfWork.SaveChangesAsync(ct);
    }
}