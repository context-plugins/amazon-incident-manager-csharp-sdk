using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record EventSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the incident that the event happened during.
    /// </summary>
    [JsonPropertyName("incidentRecordArn")]
    public required string IncidentRecordArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timeline event ID.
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
    /// The type of event. The timeline event must be Custom Event or Note.
    /// </summary>
    [JsonPropertyName("eventType")]
    public required string EventType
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

    public virtual bool Equals(EventSummary? other)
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
        hash.AddValue(EventReferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
