using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record DeleteTimelineEventRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the incident that includes the timeline event.
    /// </summary>
    [JsonPropertyName("incidentRecordArn")]
    public required string IncidentRecordArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the event to update. You can use ListTimelineEvents to find an event's ID.
    /// </summary>
    [JsonPropertyName("eventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
