using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record ChannelTargetInfo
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
    /// The number of minutes to wait before retrying to send engagement if the engagement initially failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetryIntervalInMinutes")]
    public int? RetryIntervalInMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
