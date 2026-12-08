using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.CreateTimelineEvent;

/// <summary>
/// The inputs of the CreateTimelineEventInvoke operation.
/// </summary>
public sealed record CreateTimelineEventOperationRequest
{
    public CreateTimelineEventRequest? Body { get; init; }
}
