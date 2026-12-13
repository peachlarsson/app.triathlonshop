namespace OpenSky.Api.Client.Dtos;

public class AirportFlightDepartureResponse
{
    public required string Icao24 { get; set; }
    public required long FirstSeen { get; set; }
    public required string? EstDepartureAirport { get; set; }
    public required long LastSeen { get; set; }
    public required string? EstArrivalAirport { get; set; }
    public required string? Callsign { get; set; }
    public required int? EstDepartureAirportHorizDistance { get; set; }
    public required int? EstDepartureAirportVertDistance { get; set; }
    public required int? EstArrivalAirportHorizDistance { get; set; }
    public required int? EstArrivalAirportVertDistance { get; set; }
    public required int? DepartureAirportCandidatesCount { get; set; }
    public required int? ArrivalAirportCandidatesCount { get; set; }
}
