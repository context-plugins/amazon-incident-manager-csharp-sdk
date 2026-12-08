using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;
using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Models;

public record GetContactChannelResult
{
    /// <summary>
    /// The ARN of the contact that the channel belongs to.
    /// </summary>
    [JsonPropertyName("ContactArn")]
    public required string ContactArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the contact channel.
    /// </summary>
    [JsonPropertyName("ContactChannelArn")]
    public required string ContactChannelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the contact channel
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of contact channel. The type is SMS, VOICE, or EMAIL.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeGetContactChannelResult Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("DeliveryAddress")]
    public required ContactChannelAddress DeliveryAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A Boolean value indicating if the contact channel has been activated or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActivationStatus")]
    public ActivationStatusGetContactChannelResult? ActivationStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
