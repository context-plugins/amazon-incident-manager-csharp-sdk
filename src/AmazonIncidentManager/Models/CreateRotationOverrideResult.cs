using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record CreateRotationOverrideResult
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the created rotation override.
    /// </summary>
    [JsonPropertyName("RotationOverrideId")]
    public required string RotationOverrideId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
