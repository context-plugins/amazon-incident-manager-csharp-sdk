using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record RegionInfo
{
    /// <summary>
    /// The ID of the KMS key used to encrypt the data in this Amazon Web Services Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sseKmsKeyId")]
    public string? SseKmsKeyId { get; init; }

    /// <summary>
    /// The status of the Amazon Web Services Region in the replication set.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information displayed about the status of the Amazon Web Services Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The timestamp for when Incident Manager updated the status of the Amazon Web Services Region.
    /// </summary>
    [JsonPropertyName("statusUpdateDateTime")]
    public required string StatusUpdateDateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
