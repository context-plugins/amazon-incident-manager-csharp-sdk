using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record GetRotationOverrideResult
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the override to an on-call rotation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RotationOverrideId")]
    public string? RotationOverrideId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the on-call rotation that was overridden.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RotationArn")]
    public string? RotationArn { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the contacts assigned to the override of the on-call rotation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewContactIds")]
    public IReadOnlyList<string>? NewContactIds { get; init; }

    /// <summary>
    /// The date and time when the override goes into effect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The date and time when the override ends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The date and time when the override was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetRotationOverrideResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RotationOverrideId.ValueEquals(other.RotationOverrideId)
            && RotationArn.ValueEquals(other.RotationArn)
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
        hash.AddValue(RotationArn);
        hash.AddValue(NewContactIds);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(CreateTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
