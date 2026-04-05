using MerchStore.Application;
using MerchStore.Domain.BusinessExceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace MerchStore.API;

public sealed class KnownExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not BusinessException &&
            exception is not AppException)
        {
            return false;
        }

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

        await httpContext.Response.WriteAsJsonAsync(new { errors = exception.Message }, cancellationToken);

        return true;
    }
}