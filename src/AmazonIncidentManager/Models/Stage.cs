using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record Stage
{
    /// <summary>
    /// The time to wait until beginning the next stage. The duration can only be set to 0 if a target is specified.
    /// </summary>
    [JsonPropertyName("DurationInMinutes")]
    public required int DurationInMinutes { get; init; }

    /// <summary>
    /// The contacts or contact methods that the escalation plan or engagement plan is engaging.
    /// </summary>
    [JsonPropertyName("Targets")]
    public required IReadOnlyList<Target> Targets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Stage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DurationInMinutes.ValueEquals(other.DurationInMinutes)
            && Targets.ValueEquals(other.Targets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DurationInMinutes);
        hash.AddValue(Targets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
