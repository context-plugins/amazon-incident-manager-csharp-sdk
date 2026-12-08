namespace AmazonIncidentManager.Requests.Gettimelineevent;

/// <summary>
/// The inputs of the GetTimelineEvent operation.
/// </summary>
public sealed record GetTimelineEventRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the incident that includes the timeline event.
    /// </summary>
    public required string IncidentRecordArn { get; init; }

    /// <summary>
    /// The ID of the event. You can get an event's ID when you create it, or by using ListTimelineEvents.
    /// </summary>
    public required string EventId { get; init; }
}
