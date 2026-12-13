using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Peach.TriathlonShop.Database;

namespace Peach.TriathlonShop.FunctionApp.Http.Transport;

public class FlightTrackHttpGet(TriathlonShopDbContext context)
{
    [Function(nameof(FlightTrackHttpGet))]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get", Route = "transportorders/flighttrack")] HttpRequest req)
    {
        var transportOrders = await context.TransportOrders
            .Include(to => to.AirportSchedule)
                .Include(to => to.AirportSchedule == null ? null : to.AirportSchedule.OriginAirport)
            .Include(to => to.FlightRoute)
                .ThenInclude(fr => fr == null ? null : fr.FlightWaypoints)
            .Where(to => to.FlightRoute != null)
            .ToListAsync();

        if (transportOrders.Any(to => to.AirportSchedule == null || to.AirportSchedule.OriginAirport == null || to.AirportSchedule.DestinationAirportIcao == null || to.AirportSchedule.OriginAirport.IcaoCode == null))
        {
            return new BadRequestObjectResult("Some transport orders are missing airport schedule or origin/destination airport information.");
        }

        return new OkObjectResult(new FlightTrackResponse
        {
            FlightRoutes = transportOrders
                .Select(to => new FlightTrackRoute
                {
                    FlightRouteId = to.FlightRoute!.Id,
                    OriginIcao = to.AirportSchedule.OriginAirport.IcaoCode,
                    DestinationIcao = to.AirportSchedule.DestinationAirportIcao,
                    ActualDeparture = to.FlightRoute.StartTime,
                    ActualArrival = to.FlightRoute.EndTime,
                    Waypoints = to.FlightRoute.FlightWaypoints
                        .Select(fw => new FlightTrackWaypoints
                        {
                            Timestamp = fw.Timestamp,
                            Latitude = fw.Latitude,
                            Longitude = fw.Longitude,
                        })
                        .ToList(),
                })
                .ToList()
        });
    }
}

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