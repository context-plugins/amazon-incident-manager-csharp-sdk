using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record CreateResponsePlanRequest
{
    /// <summary>
    /// A token ensuring that the operation is called only once with the specified details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The short format name of the response plan. Can't include spaces.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The long format of the response plan name. This field can contain spaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    [JsonPropertyName("incidentTemplate")]
    public required IncidentTemplate IncidentTemplate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("chatChannel")]
    public ChatChannel? ChatChannel { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the contacts and escalation plans that the response plan engages during an incident.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engagements")]
    public IReadOnlyList<string>? Engagements { get; init; }

    /// <summary>
    /// The actions that the response plan starts at the beginning of an incident.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    public IReadOnlyList<ActionModel>? Actions { get; init; }

    /// <summary>
    /// A list of tags that you are adding to the response plan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Information about third-party services integrated into the response plan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integrations")]
    public IReadOnlyList<Integration>? Integrations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateResponsePlanRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && Name.ValueEquals(other.Name)
            && DisplayName.ValueEquals(other.DisplayName)
            && IncidentTemplate.ValueEquals(other.IncidentTemplate)
            && ChatChannel.ValueEquals(other.ChatChannel)
            && Engagements.ValueEquals(other.Engagements)
            && Actions.ValueEquals(other.Actions)
            && Tags.ValueEquals(other.Tags)
            && Integrations.ValueEquals(other.Integrations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(Name);
        hash.AddValue(DisplayName);
        hash.AddValue(IncidentTemplate);
        hash.AddValue(ChatChannel);
        hash.AddValue(Engagements);
        hash.AddValue(Actions);
        hash.AddValue(Tags);
        hash.AddValue(Integrations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
