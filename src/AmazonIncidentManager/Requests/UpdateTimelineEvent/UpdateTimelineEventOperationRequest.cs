using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.UpdateTimelineEvent;

/// <summary>
/// The inputs of the UpdateTimelineEventInvoke operation.
/// </summary>
public sealed record UpdateTimelineEventOperationRequest
{
    public UpdateTimelineEventRequest? Body { get; init; }
}
