using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record CreateContactChannelResult
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the contact channel.
    /// </summary>
    [JsonPropertyName("ContactChannelArn")]
    public required string ContactChannelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
