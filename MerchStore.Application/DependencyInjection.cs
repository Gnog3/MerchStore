using MerchStore.Application.Services;
using MerchStore.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace MerchStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<AvailableMerchService>();        
        
        services.AddScoped<AuthenticateUseCase>();
        services.AddScoped<BuyMerchUseCase>();
        services.AddScoped<GetInfoUseCase>();
        services.AddScoped<SendCoinsUseCase>();
        return services;
    }
}