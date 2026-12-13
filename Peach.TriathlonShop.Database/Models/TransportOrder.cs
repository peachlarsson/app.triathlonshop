using Peach.TriathlonShop.Database.Models.Enums;

namespace Peach.TriathlonShop.Database.Models;

public class TransportOrder : BaseEntity
{
    public required long OrderId { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.Column("TransportStatus")]
    public required TransportStatus Status { get; set; }
    public required string ConsignmentNumber { get; set; }
    public string? TrackingUrl { get; set; }
    public string? Carrier { get; set; }
    public long? AirportScheduleId { get; set; }
    public string? Destination { get; set; }
    public string? DestinationAirportIcaoCode { get; set; }
    public DateTimeOffset? PickUpDateTime { get; set; }
    public DateTimeOffset? ShippedAt { get; set; }
    public DateTimeOffset? EstimatedDeliveryDate { get; set; }

    public Order? Order { get; set; } = null!;
    public AirportScheduleEntity? AirportSchedule { get; set; }
    public FlightRoute? FlightRoute { get; set; }
}
