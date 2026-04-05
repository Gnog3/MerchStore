using System.Security.Claims;
using MerchStore.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace MerchStore.Infrastructure;

public class CurrentUserService : ICurrentUserService
{
    public Guid Id { get; }
    public string Username { get; }

    public CurrentUserService(IHttpContextAccessor accessor)
    {
        var idString = accessor.HttpContext!.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
        Id = Guid.Parse(idString);
        Username = accessor.HttpContext!.User.Identity!.Name!;
    }
}