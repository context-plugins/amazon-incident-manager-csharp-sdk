using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record ListPreviewRotationShiftsRequest
{
    /// <summary>
    /// The date and time a rotation would begin. The first shift is calculated from this date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RotationStartTime")]
    public DateTimeOffset? RotationStartTime { get; init; }

    /// <summary>
    /// Used to filter the range of calculated shifts before sending the response back to the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The date and time a rotation shift would end.
    /// </summary>
    [JsonPropertyName("EndTime")]
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// The contacts that would be assigned to a rotation.
    /// </summary>
    [JsonPropertyName("Members")]
    public required IReadOnlyList<string> Members
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time zone the rotation’s activity would be based on, in Internet Assigned Numbers Authority (IANA) format. For example: "America/Los_Angeles", "UTC", or "Asia/Seoul".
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

    /// <summary>
    /// Information about changes that would be made in a rotation override.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Overrides")]
    public IReadOnlyList<PreviewOverride>? Overrides { get; init; }

    /// <summary>
    /// A token to start the list. This token is used to get the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of items to return for this call. The call also returns a token that can be specified in a subsequent call to get the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListPreviewRotationShiftsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RotationStartTime.ValueEquals(other.RotationStartTime)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && Members.ValueEquals(other.Members)
            && TimeZoneId.ValueEquals(other.TimeZoneId)
            && Recurrence.ValueEquals(other.Recurrence)
            && Overrides.ValueEquals(other.Overrides)
            && NextToken.ValueEquals(other.NextToken)
            && MaxResults.ValueEquals(other.MaxResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RotationStartTime);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(Members);
        hash.AddValue(TimeZoneId);
        hash.AddValue(Recurrence);
        hash.AddValue(Overrides);
        hash.AddValue(NextToken);
        hash.AddValue(MaxResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
