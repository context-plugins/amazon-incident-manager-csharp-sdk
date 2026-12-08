using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record StartEngagementResult
{
    /// <summary>
    /// The ARN of the engagement.
    /// </summary>
    [JsonPropertyName("EngagementArn")]
    public required string EngagementArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
