using MerchStore.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MerchStore.API;

[ApiController]
[Route("[controller]")]
public sealed class ApiController : ControllerBase
{
    [HttpGet("info")]
    [Authorize]
    public Task<GetInfoUseCase.Response> Info([FromServices] GetInfoUseCase getInfoUseCase, CancellationToken ct)
    {
        return getInfoUseCase.ExecuteAsync(ct);
    }

    [HttpPost("sendCoin")]
    [Authorize]
    public Task SendCoin([FromServices] SendCoinsUseCase sendCoinUseCase, SendCoinsUseCase.Request request,
        CancellationToken ct)
    {
        return sendCoinUseCase.ExecuteAsync(request, ct);
    }

    [HttpPost("buy")]
    [Authorize]
    public Task Buy([FromServices] BuyMerchUseCase buyUseCase, BuyMerchUseCase.Request request,
        CancellationToken ct)
    {
        return buyUseCase.ExecuteAsync(request, ct);
    }

    [HttpPost("auth")]
    public Task<AuthenticateUseCase.Response> Authenticate([FromServices] AuthenticateUseCase authenticateUseCase,
        AuthenticateUseCase.Request request, CancellationToken ct)
    {
        return authenticateUseCase.ExecuteAsync(request, ct);
    }
}