using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record GetContactChannelRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the contact channel you want information about.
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
