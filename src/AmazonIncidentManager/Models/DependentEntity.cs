using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record DependentEntity
{
    /// <summary>
    /// The type of relationship between one resource and the other resource that it is related to or depends on.
    /// </summary>
    [JsonPropertyName("RelationType")]
    public required string RelationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the dependent resources.
    /// </summary>
    [JsonPropertyName("DependentResourceIds")]
    public required IReadOnlyList<string> DependentResourceIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DependentEntity? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RelationType.ValueEquals(other.RelationType)
            && DependentResourceIds.ValueEquals(other.DependentResourceIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RelationType);
        hash.AddValue(DependentResourceIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
