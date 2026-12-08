using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record TimelineEvent
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the incident that the event occurred during.
    /// </summary>
    [JsonPropertyName("incidentRecordArn")]
    public required string IncidentRecordArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the timeline event.
    /// </summary>
    [JsonPropertyName("eventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the event occurred.
    /// </summary>
    [JsonPropertyName("eventTime")]
    public required string EventTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the timeline event was last updated.
    /// </summary>
    [JsonPropertyName("eventUpdatedTime")]
    public required string EventUpdatedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of event that occurred. Currently Incident Manager supports only the Custom Event and Note types.
    /// </summary>
    [JsonPropertyName("eventType")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A short description of the event.
    /// </summary>
    [JsonPropertyName("eventData")]
    public required string EventData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of references in a TimelineEvent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventReferences")]
    public IReadOnlyList<EventReference>? EventReferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TimelineEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IncidentRecordArn.ValueEquals(other.IncidentRecordArn)
            && EventId.ValueEquals(other.EventId)
            && EventTime.ValueEquals(other.EventTime)
            && EventUpdatedTime.ValueEquals(other.EventUpdatedTime)
            && EventType.ValueEquals(other.EventType)
            && EventData.ValueEquals(other.EventData)
            && EventReferences.ValueEquals(other.EventReferences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IncidentRecordArn);
        hash.AddValue(EventId);
        hash.AddValue(EventTime);
        hash.AddValue(EventUpdatedTime);
        hash.AddValue(EventType);
        hash.AddValue(EventData);
        hash.AddValue(EventReferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
