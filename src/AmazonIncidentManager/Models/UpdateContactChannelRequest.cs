using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record UpdateContactChannelRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the contact channel you want to update.
    /// </summary>
    [JsonPropertyName("ContactChannelId")]
    public required string ContactChannelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the contact channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryAddress")]
    public ContactChannelAddress? DeliveryAddress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
