using OpenSky.Api.Client.Dtos;

namespace Peach.TriathlonShop.FunctionApp.Services;

public interface IOpenSkyAccessTokenProvider
{
    Task<AccessTokenResponse> GetAccessTokenAsync(CancellationToken cancellationToken = default);
}
