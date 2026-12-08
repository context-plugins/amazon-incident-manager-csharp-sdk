using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record AddRegionAction
{
    /// <summary>
    /// The Amazon Web Services Region name to add to the replication set.
    /// </summary>
    [JsonPropertyName("regionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The KMS key ID to use to encrypt your replication set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sseKmsKeyId")]
    public string? SseKmsKeyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
