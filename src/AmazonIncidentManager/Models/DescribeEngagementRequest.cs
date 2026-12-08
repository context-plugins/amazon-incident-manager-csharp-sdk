using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record DescribeEngagementRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the engagement you want the details of.
    /// </summary>
    [JsonPropertyName("EngagementId")]
    public required string EngagementId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
