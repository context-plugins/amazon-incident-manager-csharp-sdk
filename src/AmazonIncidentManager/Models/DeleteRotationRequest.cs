using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record DeleteRotationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the on-call rotation to delete.
    /// </summary>
    [JsonPropertyName("RotationId")]
    public required string RotationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
