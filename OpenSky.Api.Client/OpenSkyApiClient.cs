using System.Net.Http.Json;
using System.Text.Json;
using OpenSky.Api.Client.Dtos;

namespace OpenSky.Api.Client;

public class OpenSkyApiClient(HttpClient httpClient, string clientId, string clientSecret) : IOpenSkyApiClient
{
    private readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };
    private static readonly TimeSpan TokenRefreshBuffer = TimeSpan.FromMinutes(1);
    private readonly SemaphoreSlim _tokenLock = new(1, 1);
    private AccessTokenResponse? _cachedAccessToken;
    private bool HasValidCachedToken() => _cachedAccessToken is { } token && token.ExpiresAt > DateTimeOffset.UtcNow.Add(TokenRefreshBuffer);

    public async Task<AccessTokenResponse> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        if (HasValidCachedToken())
        {
            return _cachedAccessToken!;
        }

        await _tokenLock.WaitAsync(cancellationToken);

        try
        {
            if (HasValidCachedToken())
            {
                return _cachedAccessToken!;
            }

            ArgumentException.ThrowIfNullOrWhiteSpace(clientId);
            ArgumentException.ThrowIfNullOrWhiteSpace(clientSecret);

            using var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri("https://auth.opensky-network.org/auth/realms/opensky-network/protocol/openid-connect/token"),
                Content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    { "grant_type", "client_credentials" },
                    { "client_id", clientId },
                    { "client_secret", clientSecret }
                })
            };

            using var response = await httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var accessToken = await response.Content.ReadFromJsonAsync<AccessTokenResponse>(cancellationToken);

            if (accessToken == null)
            {
                throw new InvalidOperationException("The OpenSky token endpoint returned an empty response.");
            }

            accessToken.ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(accessToken.ExpiresIn);

            _cachedAccessToken = accessToken;

            return accessToken;
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    public async Task<List<AirportFlightDepartureResponse>> GetAirportFlightDeparturesAsync(string icao, long begin, long end, CancellationToken cancellationToken = default)
    {
        var accessToken = await GetAccessTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage
        {
            Method = HttpMethod.Get,
            RequestUri = new Uri($"https://opensky-network.org/api/flights/departure?airport={icao}&begin={begin}&end={end}"),
            Headers =
            {
                { "Authorization", $"Bearer {accessToken.AccessToken}" }
            },
        };

        using var response = await httpClient.SendAsync(request, cancellationToken);

        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        response.EnsureSuccessStatusCode();

        var responseModel = JsonSerializer.Deserialize<List<AirportFlightDepartureResponse>>(responseContent, _jsonSerializerOptions);

        if (responseModel == null)
        {
            throw new InvalidOperationException("The OpenSky API returned an empty response.");
        }

        return responseModel;
    }

    public async Task<TrackResponse> GetTrackAsync(string icao24, long time, CancellationToken cancellationToken = default)
    {
        var accessToken = await GetAccessTokenAsync(cancellationToken);

        var request = new HttpRequestMessage
        {
            Method = HttpMethod.Get,
            RequestUri = new Uri($"https://opensky-network.org/api/tracks/all?icao24={icao24}&time={time}"),
            Headers =
            {
                { "Authorization", $"Bearer {accessToken.AccessToken}" }
            },
        };

        var response = await httpClient.SendAsync(request, cancellationToken);

        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        response.EnsureSuccessStatusCode();

        var responseModel = JsonSerializer.Deserialize<TrackResponse>(responseContent, _jsonSerializerOptions);

        if (responseModel == null)
        {
            throw new InvalidOperationException("The OpenSky API returned an empty response.");
        }

        return responseModel;
    }
}
