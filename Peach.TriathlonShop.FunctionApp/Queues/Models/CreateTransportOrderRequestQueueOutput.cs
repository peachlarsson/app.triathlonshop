using Microsoft.Azure.Functions.Worker;
using Peach.TriathlonShop.FunctionApp.Orchestrations;

namespace Peach.TriathlonShop.FunctionApp.Queues.Models;

public class CreateTransportOrderRequestQueueOutput
{
    [QueueOutput(FlightTrackOrchestration.FlightTrackOrchestrationQueueName)]
    public string? FlightTrackOrchestrationQueueMessage { get; set; }
}
