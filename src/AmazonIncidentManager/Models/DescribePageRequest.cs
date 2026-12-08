using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record DescribePageRequest
{
    /// <summary>
    /// The ID of the engagement to a contact channel.
    /// </summary>
    [JsonPropertyName("PageId")]
    public required string PageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
