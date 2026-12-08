using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;
using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Models;

public record Receipt
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the contact channel Incident Manager engaged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactChannelArn")]
    public string? ContactChannelArn { get; init; }

    /// <summary>
    /// The type follows the engagement cycle, SENT, DELIVERED, and READ.
    /// </summary>
    [JsonPropertyName("ReceiptType")]
    public required ReceiptType ReceiptType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information provided during the page acknowledgement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceiptInfo")]
    public string? ReceiptInfo { get; init; }

    /// <summary>
    /// The time receipt was SENT, DELIVERED, or READ.
    /// </summary>
    [JsonPropertyName("ReceiptTime")]
    public required DateTimeOffset ReceiptTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
