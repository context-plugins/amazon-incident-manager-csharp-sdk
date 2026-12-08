using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record ReplicationSet
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replication set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The map between each Amazon Web Services Region in your replication set and the KMS key that's used to encrypt the data in that Region.
    /// </summary>
    [JsonPropertyName("regionMap")]
    public required IReadOnlyDictionary<string, RegionInfo> RegionMap
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The status of the replication set. If the replication set is still pending, you can't use Incident Manager functionality.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Determines if the replication set deletion protection is enabled or not. If deletion protection is enabled, you can't delete the last Amazon Web Services Region in the replication set.
    /// </summary>
    [JsonPropertyName("deletionProtected")]
    public required bool DeletionProtected { get; init; }

    /// <summary>
    /// When the replication set was created.
    /// </summary>
    [JsonPropertyName("createdTime")]
    public required string CreatedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Details about who created the replication set.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the replication set was last updated.
    /// </summary>
    [JsonPropertyName("lastModifiedTime")]
    public required string LastModifiedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Who last modified the replication set.
    /// </summary>
    [JsonPropertyName("lastModifiedBy")]
    public required string LastModifiedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicationSet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && RegionMap.ValueEquals(other.RegionMap)
            && Status.ValueEquals(other.Status)
            && DeletionProtected.ValueEquals(other.DeletionProtected)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(RegionMap);
        hash.AddValue(Status);
        hash.AddValue(DeletionProtected);
        hash.AddValue(CreatedTime);
        hash.AddValue(CreatedBy);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
