using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record DeleteRegionAction
{
    /// <summary>
    /// The name of the Amazon Web Services Region you're deleting from the replication set.
    /// </summary>
    [JsonPropertyName("regionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
