using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record CreateRotationOverrideRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the rotation to create an override for.
    /// </summary>
    [JsonPropertyName("RotationId")]
    public required string RotationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the contacts to replace those in the current on-call rotation with. If you want to include any current team members in the override shift, you must include their ARNs in the new contact ID list.
    /// </summary>
    [JsonPropertyName("NewContactIds")]
    public required IReadOnlyList<string> NewContactIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time when the override goes into effect.
    /// </summary>
    [JsonPropertyName("StartTime")]
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The date and time when the override ends.
    /// </summary>
    [JsonPropertyName("EndTime")]
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// A token that ensures that the operation is called only once with the specified details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdempotencyToken")]
    public string? IdempotencyToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateRotationOverrideRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RotationId.ValueEquals(other.RotationId)
            && NewContactIds.ValueEquals(other.NewContactIds)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && IdempotencyToken.ValueEquals(other.IdempotencyToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RotationId);
        hash.AddValue(NewContactIds);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(IdempotencyToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
