using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ChatChannel
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("empty")]
    public IReadOnlyDictionary<string, JsonElement>? Empty
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Amazon SNS targets that Chatbot uses to notify the chat channel of updates to an incident. You can also make updates to the incident through the chat channel by using the Amazon SNS topics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("chatbotSns")]
    public IReadOnlyList<string>? ChatbotSns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ChatChannel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Empty.ValueEquals(other.Empty)
            && ChatbotSns.ValueEquals(other.ChatbotSns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Empty);
        hash.AddValue(ChatbotSns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
