using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OpenSky.Api.Client;
using OpenSky.Api.Client.Dtos;
using Peach.TriathlonShop.Database;
using Peach.TriathlonShop.Database.Models;

namespace Peach.TriathlonShop.FunctionApp.Business;

public class LogisticsHandler(
    TriathlonShopDbContext context,
    IOpenSkyApiClient openSkyApiClient,
    ILogger<LogisticsHandler> logger)
{
    public async Task GetFlightRouteAsync(long orderId)
    {
        var order = await context.Orders
            .Include(o => o.TransportOrder)
                .ThenInclude(to => to != null ? to.AirportSchedule : null)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null)
        {
            throw new InvalidOperationException($"Order with ID {orderId} not found.");
        }

        string? originIcao = null;

        switch (order.DestinationLocation.Country.ContinentCode)
        {
            case Database.Models.Enums.ContinentCode.EU:
                originIcao = "ESGG"; // Gothenburg Landvetter Airport
                break;
            default:
                throw new InvalidOperationException($"Support for continents except Europe is not implemented yet. Continent: {order.DestinationLocation.Country.ContinentCode}");
        }

        if (originIcao == null)
        {
            throw new InvalidOperationException($"No ICAO code found for continent {order.DestinationLocation.Country.ContinentCode}.");
        }

        var transportOrder = order.TransportOrder;

        if (transportOrder == null)
        {
            throw new InvalidOperationException($"Transport order for Order ID {orderId} not found.");
        }

        if (!transportOrder.ShippedAt.HasValue || transportOrder.ShippedAt > DateTimeOffset.UtcNow)
        {
            throw new InvalidOperationException($"Transport order for Order ID {orderId} has not been shipped yet.");
        }

        if (transportOrder.AirportSchedule == null)
        {
            throw new InvalidOperationException($"Airport schedule for Transport Order ID {transportOrder.Id} not found.");
        }

        var destinationIcao = transportOrder.AirportSchedule.DestinationAirportIcao;

        if (string.IsNullOrEmpty(destinationIcao))
        {
            throw new InvalidOperationException($"Destination ICAO for Transport Order ID {transportOrder.Id} not found.");
        }

        if (!transportOrder.ShippedAt.HasValue || !transportOrder.EstimatedDeliveryDate.HasValue)
        {
            throw new InvalidOperationException($"Transport order for Order ID {orderId} does not have valid shipped or estimated delivery dates.");
        }

        var begin = transportOrder.ShippedAt.Value.ToUnixTimeSeconds();
        var end = transportOrder.EstimatedDeliveryDate.Value.ToUnixTimeSeconds();

        List<AirportFlightDepartureResponse> flightListResponse;

        try
        {
            flightListResponse = await openSkyApiClient.GetAirportFlightDeparturesAsync(originIcao, begin, end);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching flight departures from OpenSky API for ICAO {OriginIcao} between {Begin} and {End}.", originIcao, begin, end);
            throw new InvalidOperationException($"Error fetching flight departures from OpenSky API for ICAO {originIcao} between {begin} and {end}.", ex);
        }

        var flight = flightListResponse.FirstOrDefault(f => f.EstArrivalAirport == destinationIcao);

        if (flight == null)
        {
            throw new InvalidOperationException($"No flight found for ICAO {destinationIcao} in OpenSky response.");
        }

        TrackResponse trackResponse;

        try
        {
            trackResponse = await openSkyApiClient.GetTrackAsync(flight.Icao24, flight.FirstSeen);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching flight track from OpenSky API for ICAO {Icao24} at {FirstSeen}.", flight.Icao24, flight.FirstSeen);
            throw new InvalidOperationException($"Error fetching flight track from OpenSky API for ICAO {flight.Icao24} at {flight.FirstSeen}.", ex);
        }

        /// Remove existing flight route and waypoints for this transport order if they exist
        context.FlightWaypoints.RemoveRange(context.FlightWaypoints.Where(fw => fw.FlightRoute.TransportOrderId == transportOrder.Id));
        context.FlightRoutes.RemoveRange(context.FlightRoutes.Where(fr => fr.TransportOrderId == transportOrder.Id));

        FlightRoute flightRoute = new()
        {
            TransportOrderId = transportOrder.Id,
            Icao24 = flight.Icao24,
            Callsign = flight.Callsign ?? string.Empty,
            EstimatedArrivalAirport = flight.EstArrivalAirport,
            StartTime = DateTimeOffset.FromUnixTimeSeconds(flight.FirstSeen),
            EndTime = DateTimeOffset.FromUnixTimeSeconds(flight.LastSeen),
        };

        context.FlightRoutes.Add(flightRoute);

        List<FlightWaypoint> flightWaypoints = trackResponse.Path
            .Select(p => new FlightWaypoint
            {
                FlightRoute = flightRoute,
                Timestamp = DateTimeOffset.FromUnixTimeSeconds(p.Time),
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                Altitude = p.Altitude,
                Heading = p.Heading,
                OnGround = p.OnGround,
            })
            .ToList();

        context.FlightWaypoints.AddRange(flightWaypoints);

        await context.SaveChangesAsync();
    }
}
