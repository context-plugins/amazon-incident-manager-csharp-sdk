using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record GetRotationOverrideRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the overridden rotation to retrieve information about.
    /// </summary>
    [JsonPropertyName("RotationId")]
    public required string RotationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the on-call rotation override to retrieve information about.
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
