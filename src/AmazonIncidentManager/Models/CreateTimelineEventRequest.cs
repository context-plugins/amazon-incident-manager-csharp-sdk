using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record CreateTimelineEventRequest
{
    /// <summary>
    /// A token that ensures that a client calls the action only once with the specified details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the incident record that the action adds the incident to.
    /// </summary>
    [JsonPropertyName("incidentRecordArn")]
    public required string IncidentRecordArn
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
    /// The type of event. You can create timeline events of type Custom Event and Note. To make a Note-type event appear on the Incident notes panel in the console, specify eventType as Noteand enter the Amazon Resource Name (ARN) of the incident as the value for eventReference.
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
    /// Adds one or more references to the TimelineEvent. A reference is an Amazon Web Services resource involved or associated with the incident. To specify a reference, enter its Amazon Resource Name (ARN). You can also specify a related item associated with a resource. For example, to specify an Amazon DynamoDB (DynamoDB) table as a resource, use the table's ARN. You can also specify an Amazon CloudWatch metric associated with the DynamoDB table as a related item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventReferences")]
    public IReadOnlyList<EventReference>? EventReferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateTimelineEventRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && IncidentRecordArn.ValueEquals(other.IncidentRecordArn)
            && EventTime.ValueEquals(other.EventTime)
            && EventType.ValueEquals(other.EventType)
            && EventData.ValueEquals(other.EventData)
            && EventReferences.ValueEquals(other.EventReferences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(IncidentRecordArn);
        hash.AddValue(EventTime);
        hash.AddValue(EventType);
        hash.AddValue(EventData);
        hash.AddValue(EventReferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
