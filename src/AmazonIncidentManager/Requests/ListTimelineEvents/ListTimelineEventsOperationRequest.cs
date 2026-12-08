using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.ListTimelineEvents;

/// <summary>
/// The inputs of the ListTimelineEventsInvoke operation.
/// </summary>
public sealed record ListTimelineEventsOperationRequest
{
    public ListTimelineEventsRequest? Body { get; init; }
}
