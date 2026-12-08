using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;
using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Models;

public record Contact
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the contact or escalation plan.
    /// </summary>
    [JsonPropertyName("ContactArn")]
    public required string ContactArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique and identifiable alias of the contact or escalation plan.
    /// </summary>
    [JsonPropertyName("Alias")]
    public required string Alias
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The full name of the contact or escalation plan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// The type of contact. PERSONAL: A single, individual contact. ESCALATION: An escalation plan. ONCALL_SCHEDULE: An on-call schedule.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeEnum Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
