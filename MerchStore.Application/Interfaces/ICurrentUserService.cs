namespace MerchStore.Application.Interfaces;

public interface ICurrentUserService
{
    Guid Id { get; }
    string Username { get; }
}