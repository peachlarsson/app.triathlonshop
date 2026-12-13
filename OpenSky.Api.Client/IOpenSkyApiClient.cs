using OpenSky.Api.Client.Dtos;

namespace OpenSky.Api.Client;

public interface IOpenSkyApiClient
{
    Task<AccessTokenResponse> GetAccessTokenAsync(CancellationToken cancellationToken = default);
    Task<List<AirportFlightDepartureResponse>> GetAirportFlightDeparturesAsync(string icao, long begin, long end, CancellationToken cancellationToken = default);
    Task<TrackResponse> GetTrackAsync(string icao24, long time, CancellationToken cancellationToken = default);
}
