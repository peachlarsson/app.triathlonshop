namespace Peach.TriathlonShop.Database.Models;

public class FlightRoute : BaseEntity
{
    public const string TableName = "FlightRoute";

    public required long TransportOrderId { get; set; }

    public required string Icao24 { get; set; }
    public required string Callsign { get; set; }
    public string? EstimatedArrivalAirport { get; set; }
    public required DateTimeOffset StartTime { get; set; }
    public required DateTimeOffset EndTime { get; set; }

    public TransportOrder TransportOrder { get; set; } = null!;
    public List<FlightWaypoint> FlightWaypoints { get; set; } = [];
}
