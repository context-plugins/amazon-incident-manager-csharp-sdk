using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record UpdateResponsePlanRequest
{
    /// <summary>
    /// A token ensuring that the operation is called only once with the specified details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the response plan.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The long format name of the response plan. The display name can't contain spaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// The short format name of the incident. The title can't contain spaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incidentTemplateTitle")]
    public string? IncidentTemplateTitle { get; init; }

    /// <summary>
    /// Defines the impact to the customers. Providing an impact overwrites the impact provided by a response plan. Supported impact codes 1 - Critical 2 - High 3 - Medium 4 - Low 5 - No Impact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incidentTemplateImpact")]
    public int? IncidentTemplateImpact { get; init; }

    /// <summary>
    /// A brief summary of the incident. This typically contains what has happened, what's currently happening, and next steps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incidentTemplateSummary")]
    public string? IncidentTemplateSummary { get; init; }

    /// <summary>
    /// The string Incident Manager uses to prevent duplicate incidents from being created by the same incident in the same account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incidentTemplateDedupeString")]
    public string? IncidentTemplateDedupeString { get; init; }

    /// <summary>
    /// The Amazon SNS targets that are notified when updates are made to an incident.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incidentTemplateNotificationTargets")]
    public IReadOnlyList<NotificationTargetItem>? IncidentTemplateNotificationTargets { get; init; }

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
    /// The actions that this response plan takes at the beginning of an incident.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    public IReadOnlyList<ActionModel>? Actions { get; init; }

    /// <summary>
    /// Tags to assign to the template. When the StartIncident API action is called, Incident Manager assigns the tags specified in the template to the incident. To call this action, you must also have permission to call the TagResource API action for the incident record resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incidentTemplateTags")]
    public IReadOnlyDictionary<string, string>? IncidentTemplateTags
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

    public virtual bool Equals(UpdateResponsePlanRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && Arn.ValueEquals(other.Arn)
            && DisplayName.ValueEquals(other.DisplayName)
            && IncidentTemplateTitle.ValueEquals(other.IncidentTemplateTitle)
            && IncidentTemplateImpact.ValueEquals(other.IncidentTemplateImpact)
            && IncidentTemplateSummary.ValueEquals(other.IncidentTemplateSummary)
            && IncidentTemplateDedupeString.ValueEquals(other.IncidentTemplateDedupeString)
            && IncidentTemplateNotificationTargets.ValueEquals(other.IncidentTemplateNotificationTargets)
            && ChatChannel.ValueEquals(other.ChatChannel)
            && Engagements.ValueEquals(other.Engagements)
            && Actions.ValueEquals(other.Actions)
            && IncidentTemplateTags.ValueEquals(other.IncidentTemplateTags)
            && Integrations.ValueEquals(other.Integrations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(Arn);
        hash.AddValue(DisplayName);
        hash.AddValue(IncidentTemplateTitle);
        hash.AddValue(IncidentTemplateImpact);
        hash.AddValue(IncidentTemplateSummary);
        hash.AddValue(IncidentTemplateDedupeString);
        hash.AddValue(IncidentTemplateNotificationTargets);
        hash.AddValue(ChatChannel);
        hash.AddValue(Engagements);
        hash.AddValue(Actions);
        hash.AddValue(IncidentTemplateTags);
        hash.AddValue(Integrations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
