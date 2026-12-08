using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.DeleteTimelineEvent;

/// <summary>
/// The inputs of the DeleteTimelineEventInvoke operation.
/// </summary>
public sealed record DeleteTimelineEventOperationRequest
{
    public DeleteTimelineEventRequest? Body { get; init; }
}
