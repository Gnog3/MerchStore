using MerchStore.Domain.Entities;

namespace MerchStore.Application.Interfaces;

public interface ITokenProvider
{
    public string Create(User user);
}