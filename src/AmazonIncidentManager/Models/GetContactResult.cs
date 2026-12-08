using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;
using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Models;

public record GetContactResult
{
    /// <summary>
    /// The ARN of the contact or escalation plan.
    /// </summary>
    [JsonPropertyName("ContactArn")]
    public required string ContactArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The alias of the contact or escalation plan. The alias is unique and identifiable.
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
    /// The type of contact.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeVariantOwbjtg Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Plan")]
    public required Plan Plan
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
