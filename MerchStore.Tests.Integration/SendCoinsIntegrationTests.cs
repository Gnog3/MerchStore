using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using MerchStore.Application.UseCases;

namespace MerchStore.Tests.Integration;

public class SendCoinsIntegrationTests(IntegrationTestFixture fixture)
    : IClassFixture<IntegrationTestFixture>
{
    // Successful transfer

    [Fact]
    public async Task SendCoin_DeductsCoinFromSender()
    {
        var client = fixture.CreateClient();
        var ct = TestContext.Current.CancellationToken;

        var senderToken = await RegisterAndGetToken(client, "sender", "password", ct);
        await RegisterAndGetToken(client, "recipient", "password", ct);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", senderToken);
        await client.PostAsJsonAsync("/api/sendCoin", new SendCoinsUseCase.Request("recipient", 100), ct);

        var info = await client.GetFromJsonAsync<InfoResponse>("/api/info", ct);

        Assert.Equal(400, info!.Coins);
    }

    [Fact]
    public async Task SendCoin_AddsCoinsToRecipient()
    {
        var client = fixture.CreateClient();
        var ct = TestContext.Current.CancellationToken;

        var senderToken = await RegisterAndGetToken(client, "sender2", "password", ct);
        var recipientToken = await RegisterAndGetToken(client, "recipient2", "password", ct);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", senderToken);
        await client.PostAsJsonAsync("/api/sendCoin", new SendCoinsUseCase.Request("recipient2", 100), ct);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", recipientToken);
        var info = await client.GetFromJsonAsync<InfoResponse>("/api/info", ct);

        Assert.Equal(600, info!.Coins);
    }

    // Helpers

    private static async Task<string> RegisterAndGetToken(HttpClient client, string username, string password, CancellationToken ct)
    {
        var response = await client.PostAsJsonAsync("/api/auth", new AuthenticateUseCase.Request(username, password), ct);
        Assert.True(response.IsSuccessStatusCode, response.ReasonPhrase);
        var result = await response.Content.ReadFromJsonAsync<AuthenticateUseCase.Response>(ct);
        return result!.Token;
    }

    private sealed record InfoResponse(int Coins);
}
