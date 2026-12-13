using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Peach.TriathlonShop.Database;
using Peach.TriathlonShop.FunctionApp.Business;

namespace Peach.TriathlonShop.FunctionApp.Orchestrations;

public class FlightTrackOrchestration(LogisticsHandler logisticsHandler, TriathlonShopDbContext dbContext)
{
    public const string FlightTrackOrchestrationQueueName = "flight-track-orchestration-start";

    [Function(nameof(FlightTrackOrchestration))]
    public async Task<List<string>> RunOrchestrator(
        [OrchestrationTrigger] TaskOrchestrationContext context)
    {
        ILogger logger = context.CreateReplaySafeLogger(nameof(FlightTrackOrchestration));

        long orderId = context.GetInput<long>();

        logger.LogInformation("Getting flight tracks for Order ID {orderId}.", orderId);

        DateTimeOffset estimatedDeliveryDate = await context.CallActivityAsync<DateTimeOffset>(
            nameof(GetEstimatedDeliveryDate),
            orderId);

        if (estimatedDeliveryDate.DateTime > context.CurrentUtcDateTime)
        {
            await context.CreateTimer(estimatedDeliveryDate.DateTime, CancellationToken.None);
        }

        var outputs = new List<string>
        {
            await context.CallActivityAsync<string>(nameof(GetFlightTrack), orderId)
        };

        return outputs;
    }

    [Function(nameof(GetEstimatedDeliveryDate))]
    public async Task<DateTimeOffset> GetEstimatedDeliveryDate(
        [ActivityTrigger] long orderId,
        FunctionContext executionContext)
    {
        ILogger logger = executionContext.GetLogger(nameof(GetEstimatedDeliveryDate));
        logger.LogInformation("Getting estimated delivery date for Order ID {orderId}.", orderId);

        var order = await dbContext.Orders
            .Include(o => o.TransportOrder)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null)
        {
            throw new InvalidOperationException($"Order with ID {orderId} not found.");
        }

        if (order.TransportOrder == null)
        {
            throw new InvalidOperationException($"Transport order for Order ID {orderId} not found.");
        }

        if (!order.TransportOrder.EstimatedDeliveryDate.HasValue)
        {
            throw new InvalidOperationException(
                $"Transport order for Order ID {orderId} does not have an estimated delivery date.");
        }

        /// Add 2 hours in case of delays
        return order.TransportOrder.EstimatedDeliveryDate.Value.AddHours(2);
    }

    [Function(nameof(GetFlightTrack))]
    public async Task<string> GetFlightTrack([ActivityTrigger] long orderId, FunctionContext executionContext)
    {
        ILogger logger = executionContext.GetLogger(nameof(GetFlightTrack));
        logger.LogInformation("Getting flight track for Order ID {orderId}.", orderId);

        await logisticsHandler.GetFlightRouteAsync(orderId: orderId);

        return $"Flight track for Order ID {orderId}!";
    }

    [Function(nameof(FlightTrackOrchestrationQueue))]
    public async Task FlightTrackOrchestrationQueue(
        [QueueTrigger(FlightTrackOrchestrationQueueName)] long orderId,
        [DurableClient] DurableTaskClient client,
        FunctionContext executionContext)
    {
        ILogger logger = executionContext.GetLogger(nameof(FlightTrackOrchestrationQueue));

        logger.LogInformation("Queue trigger function processed: {orderId}", orderId);

        string orchestrationInstanceId = $"ORD-{orderId}";
        var existingInstance = await client.GetInstanceAsync(orchestrationInstanceId);

        if (existingInstance?.RuntimeStatus == OrchestrationRuntimeStatus.Pending
            || existingInstance?.RuntimeStatus == OrchestrationRuntimeStatus.Running
            || existingInstance?.RuntimeStatus == OrchestrationRuntimeStatus.Suspended)
        {
            logger.LogInformation("Terminating active orchestration {instanceId}.", orchestrationInstanceId);

            await client.TerminateInstanceAsync(orchestrationInstanceId);
            await client.WaitForInstanceCompletionAsync(orchestrationInstanceId);
        }

        string instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
            nameof(FlightTrackOrchestration),
            orderId,
            new StartOrchestrationOptions
            {
                InstanceId = orchestrationInstanceId
            });

        logger.LogInformation("Started orchestration with ID = '{instanceId}'.", instanceId);
    }
}