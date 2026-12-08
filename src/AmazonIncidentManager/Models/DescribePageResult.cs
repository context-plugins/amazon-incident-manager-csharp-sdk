using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record DescribePageResult
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the engagement to a contact channel.
    /// </summary>
    [JsonPropertyName("PageArn")]
    public required string PageArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the engagement that engaged the contact channel.
    /// </summary>
    [JsonPropertyName("EngagementArn")]
    public required string EngagementArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the contact that was engaged.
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
    /// The secure subject of the message that was sent to the contact. Use this field for engagements to VOICE and EMAIL.
    /// </summary>
    [JsonPropertyName("Subject")]
    public required string Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The secure content of the message that was sent to the contact. Use this field for engagements to VOICE and EMAIL.
    /// </summary>
    [JsonPropertyName("Content")]
    public required string Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The insecure subject of the message that was sent to the contact. Use this field for engagements to SMS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicSubject")]
    public string? PublicSubject { get; init; }

    /// <summary>
    /// The insecure content of the message that was sent to the contact. Use this field for engagements to SMS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicContent")]
    public string? PublicContent { get; init; }

    /// <summary>
    /// The ARN of the incident that engaged the contact channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncidentId")]
    public string? IncidentId { get; init; }

    /// <summary>
    /// The time the engagement was sent to the contact channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SentTime")]
    public DateTimeOffset? SentTime { get; init; }

    /// <summary>
    /// The time that the contact channel acknowledged the engagement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadTime")]
    public DateTimeOffset? ReadTime { get; init; }

    /// <summary>
    /// The time that the contact channel received the engagement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryTime")]
    public DateTimeOffset? DeliveryTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
