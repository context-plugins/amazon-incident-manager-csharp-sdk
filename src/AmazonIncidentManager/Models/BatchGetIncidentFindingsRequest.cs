using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record BatchGetIncidentFindingsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the incident for which you want to view finding details.
    /// </summary>
    [JsonPropertyName("incidentRecordArn")]
    public required string IncidentRecordArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of IDs of findings for which you want to view details.
    /// </summary>
    [JsonPropertyName("findingIds")]
    public required IReadOnlyList<string> FindingIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetIncidentFindingsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IncidentRecordArn.ValueEquals(other.IncidentRecordArn)
            && FindingIds.ValueEquals(other.FindingIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IncidentRecordArn);
        hash.AddValue(FindingIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
