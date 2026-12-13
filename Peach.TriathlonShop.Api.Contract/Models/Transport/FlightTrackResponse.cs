namespace Peach.TriathlonShop.Api.Contract.Models.Transport;

public class FlightTrackResponse
{
    public List<FlightTrackRoute> FlightRoutes { get; set; } = [];
}

public class FlightTrackRoute
{
    public long FlightRouteId { get; set; }
    public string OriginIcao { get; set; } = string.Empty;
    public string DestinationIcao { get; set; } = string.Empty;
    public DateTimeOffset? ActualDeparture { get; set; }
    public DateTimeOffset? ActualArrival { get; set; }
    public List<FlightTrackWaypoints> Waypoints { get; set; } = [];
}

public class FlightTrackWaypoints
{
    public DateTimeOffset Timestamp { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
