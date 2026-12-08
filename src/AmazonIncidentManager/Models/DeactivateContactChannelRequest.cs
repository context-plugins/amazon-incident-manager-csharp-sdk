using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record DeactivateContactChannelRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the contact channel you're deactivating.
    /// </summary>
    [JsonPropertyName("ContactChannelId")]
    public required string ContactChannelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
