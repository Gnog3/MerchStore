using MerchStore.Domain.BusinessExceptions;

namespace MerchStore.Domain.Entities;

public sealed class User(Guid id, string username, string passwordHash)
{
    public Guid Id { get; init; } = id;
    public string Username { get; init; } = username;
    public string PasswordHash { get; init; } = passwordHash;
    public int Coins { get; set; } = 500;

    public void TransferTo(User to, int amount)
    {
        switch (amount)
        {
            case 0:
                throw new BusinessException("Can't transfer zero coins");
            case < 0:
                throw new BusinessException("Can't transfer negative coins");
        }

        if (Coins < amount)
        {
            throw new BusinessException("Not enough coins");
        }

        Coins -= amount;
        to.Coins += amount;
    }
}