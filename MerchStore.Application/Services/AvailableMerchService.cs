namespace MerchStore.Application.Services;

public sealed class AvailableMerchService
{
    private static readonly Dictionary<string, int> MerchPrices = new()
    {
        {"t-shirt", 80},
        {"cup", 20},
        {"book", 50},
        {"pen", 10},
        {"powerbank", 200},
        {"hoody", 300},
        {"umbrella", 200},
        {"socks", 10},
        {"wallet", 50},
        {"pink-hoody", 500}
    };
    
    public int? GetMerchPrice(string type)
    {
        if (MerchPrices.TryGetValue(type, out var price))
        {
            return price;
        }

        return null;
    }
}