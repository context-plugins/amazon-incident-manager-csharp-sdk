using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record UpdateIncidentRecordRequest
{
    /// <summary>
    /// A token that ensures that a client calls the operation only once with the specified details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the incident record you are updating.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A brief description of the incident.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// A longer description of what occurred during the incident.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }

    /// <summary>
    /// Defines the impact of the incident to customers and applications. If you provide an impact for an incident, it overwrites the impact provided by the response plan. Supported impact codes 1 - Critical 2 - High 3 - Medium 4 - Low 5 - No Impact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("impact")]
    public int? Impact { get; init; }

    /// <summary>
    /// The status of the incident. Possible statuses are Open or Resolved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("chatChannel")]
    public ChatChannel? ChatChannel { get; init; }

    /// <summary>
    /// The Amazon SNS targets that Incident Manager notifies when a client updates an incident. Using multiple SNS topics creates redundancy in the event that a Region is down during the incident.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationTargets")]
    public IReadOnlyList<NotificationTargetItem>? NotificationTargets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateIncidentRecordRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && Arn.ValueEquals(other.Arn)
            && Title.ValueEquals(other.Title)
            && Summary.ValueEquals(other.Summary)
            && Impact.ValueEquals(other.Impact)
            && Status.ValueEquals(other.Status)
            && ChatChannel.ValueEquals(other.ChatChannel)
            && NotificationTargets.ValueEquals(other.NotificationTargets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(Arn);
        hash.AddValue(Title);
        hash.AddValue(Summary);
        hash.AddValue(Impact);
        hash.AddValue(Status);
        hash.AddValue(ChatChannel);
        hash.AddValue(NotificationTargets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
