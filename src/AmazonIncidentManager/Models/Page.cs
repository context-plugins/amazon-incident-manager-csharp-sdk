using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record Page
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the page to the contact channel.
    /// </summary>
    [JsonPropertyName("PageArn")]
    public required string PageArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the engagement that this page is part of.
    /// </summary>
    [JsonPropertyName("EngagementArn")]
    public required string EngagementArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the contact that Incident Manager is engaging.
    /// </summary>
    [JsonPropertyName("ContactArn")]
    public required string ContactArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user that started the engagement.
    /// </summary>
    [JsonPropertyName("Sender")]
    public required string Sender
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the incident that's engaging the contact channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncidentId")]
    public string? IncidentId { get; init; }

    /// <summary>
    /// The time that Incident Manager engaged the contact channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SentTime")]
    public DateTimeOffset? SentTime { get; init; }

    /// <summary>
    /// The time the message was delivered to the contact channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryTime")]
    public DateTimeOffset? DeliveryTime { get; init; }

    /// <summary>
    /// The time that the contact channel acknowledged engagement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadTime")]
    public DateTimeOffset? ReadTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
