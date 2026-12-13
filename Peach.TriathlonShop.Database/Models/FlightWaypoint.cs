namespace Peach.TriathlonShop.Database.Models;

public class FlightWaypoint : BaseEntity
{
    public const string TableName = "FlightWaypoint";

    public long FlightRouteId { get; set; }
    public FlightRoute FlightRoute { get; set; } = null!;

    public DateTimeOffset Timestamp { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int Altitude { get; set; }
    public int Heading { get; set; }
    public bool OnGround { get; set; }
}
