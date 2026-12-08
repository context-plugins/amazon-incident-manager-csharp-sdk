using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record Plan
{
    /// <summary>
    /// A list of stages that the escalation plan or engagement plan uses to engage contacts and contact methods.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Stages")]
    public IReadOnlyList<Stage>? Stages { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the on-call rotations associated with the plan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RotationIds")]
    public IReadOnlyList<string>? RotationIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Plan? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Stages.ValueEquals(other.Stages)
            && RotationIds.ValueEquals(other.RotationIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Stages);
        hash.AddValue(RotationIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
