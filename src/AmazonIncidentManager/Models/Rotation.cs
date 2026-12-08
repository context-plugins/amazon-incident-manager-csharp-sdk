using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record Rotation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the rotation.
    /// </summary>
    [JsonPropertyName("RotationArn")]
    public required string RotationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the rotation.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the contacts assigned to the rotation team.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactIds")]
    public IReadOnlyList<string>? ContactIds { get; init; }

    /// <summary>
    /// The date and time the rotation becomes active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time zone the rotation’s activity is based on, in Internet Assigned Numbers Authority (IANA) format. For example: "America/Los_Angeles", "UTC", or "Asia/Seoul".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeZoneId")]
    public string? TimeZoneId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Recurrence")]
    public RecurrenceSettings? Recurrence { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Rotation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RotationArn.ValueEquals(other.RotationArn)
            && Name.ValueEquals(other.Name)
            && ContactIds.ValueEquals(other.ContactIds)
            && StartTime.ValueEquals(other.StartTime)
            && TimeZoneId.ValueEquals(other.TimeZoneId)
            && Recurrence.ValueEquals(other.Recurrence)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RotationArn);
        hash.AddValue(Name);
        hash.AddValue(ContactIds);
        hash.AddValue(StartTime);
        hash.AddValue(TimeZoneId);
        hash.AddValue(Recurrence);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
