using OpenSky.Api.Client;
using OpenSky.Api.Client.Dtos;

namespace Peach.TriathlonShop.FunctionApp.Services;

public sealed class OpenSkyAccessTokenProvider(Func<IOpenSkyApiClient> apiClientFactory) : IOpenSkyAccessTokenProvider
{
    private readonly SemaphoreSlim refreshLock = new(1, 1);
    private volatile AccessTokenResponse? cachedToken;

    public async Task<AccessTokenResponse> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        var token = cachedToken;

        if (token is not null && IsUsable(token))
        {
            return token;
        }

        await refreshLock.WaitAsync(cancellationToken);

        try
        {
            token = cachedToken;

            if (token is not null && IsUsable(token))
            {
                return token;
            }

            token = await apiClientFactory().GetAccessTokenAsync(cancellationToken);
            
            cachedToken = token;

            return token;
        }
        finally
        {
            refreshLock.Release();
        }
    }

    private static bool IsUsable(AccessTokenResponse? token)
    {
        if (token is null || string.IsNullOrWhiteSpace(token.AccessToken))
        {
            return false;
        }

        var refreshBufferSeconds = Math.Min(60, token.ExpiresIn / 10.0);

        return token.ExpiresAt > DateTimeOffset.UtcNow.AddSeconds(refreshBufferSeconds);
    }
}
