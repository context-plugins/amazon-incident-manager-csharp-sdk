using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record RotationOverride
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the override to an on-call rotation.
    /// </summary>
    [JsonPropertyName("RotationOverrideId")]
    public required string RotationOverrideId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the contacts assigned to the override of the on-call rotation.
    /// </summary>
    [JsonPropertyName("NewContactIds")]
    public required IReadOnlyList<string> NewContactIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time a rotation override begins.
    /// </summary>
    [JsonPropertyName("StartTime")]
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The time a rotation override ends.
    /// </summary>
    [JsonPropertyName("EndTime")]
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// The time a rotation override was created.
    /// </summary>
    [JsonPropertyName("CreateTime")]
    public required DateTimeOffset CreateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RotationOverride? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RotationOverrideId.ValueEquals(other.RotationOverrideId)
            && NewContactIds.ValueEquals(other.NewContactIds)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && CreateTime.ValueEquals(other.CreateTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RotationOverrideId);
        hash.AddValue(NewContactIds);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(CreateTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
