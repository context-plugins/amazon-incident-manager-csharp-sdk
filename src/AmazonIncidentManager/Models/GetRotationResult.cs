using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record GetRotationResult
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the on-call rotation.
    /// </summary>
    [JsonPropertyName("RotationArn")]
    public required string RotationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the on-call rotation.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the contacts assigned to the on-call rotation team.
    /// </summary>
    [JsonPropertyName("ContactIds")]
    public required IReadOnlyList<string> ContactIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The specified start time for the on-call rotation.
    /// </summary>
    [JsonPropertyName("StartTime")]
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The time zone that the rotation’s activity is based on, in Internet Assigned Numbers Authority (IANA) format.
    /// </summary>
    [JsonPropertyName("TimeZoneId")]
    public required string TimeZoneId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Recurrence")]
    public required RecurrenceSettings Recurrence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetRotationResult? other)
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
