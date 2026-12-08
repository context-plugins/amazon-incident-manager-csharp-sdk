using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record ActivateContactChannelRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the contact channel.
    /// </summary>
    [JsonPropertyName("ContactChannelId")]
    public required string ContactChannelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The code sent to the contact channel when it was created in the contact.
    /// </summary>
    [JsonPropertyName("ActivationCode")]
    public required string ActivationCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
