using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record DeleteRotationOverrideRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the rotation that was overridden.
    /// </summary>
    [JsonPropertyName("RotationId")]
    public required string RotationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the on-call rotation override to delete.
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
