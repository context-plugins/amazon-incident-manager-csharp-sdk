using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record IncidentTemplate
{
    /// <summary>
    /// The title of the incident.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The impact of the incident on your customers and applications. Supported impact codes 1 - Critical 2 - High 3 - Medium 4 - Low 5 - No Impact
    /// </summary>
    [JsonPropertyName("impact")]
    public required int Impact { get; init; }

    /// <summary>
    /// The summary of the incident. The summary is a brief synopsis of what occurred, what's currently happening, and context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }

    /// <summary>
    /// The string Incident Manager uses to prevent the same root cause from creating multiple incidents in the same account. A deduplication string is a term or phrase the system uses to check for duplicate incidents. If you specify a deduplication string, Incident Manager searches for open incidents that contain the same string in the dedupeString field when it creates the incident. If a duplicate is detected, Incident Manager deduplicates the newer incident into the existing incident. By default, Incident Manager automatically deduplicates multiple incidents created by the same Amazon CloudWatch al
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dedupeString")]
    public string? DedupeString { get; init; }

    /// <summary>
    /// The Amazon SNS targets that are notified when updates are made to an incident.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationTargets")]
    public IReadOnlyList<NotificationTargetItem>? NotificationTargets { get; init; }

    /// <summary>
    /// Tags to assign to the template. When the StartIncident API action is called, Incident Manager assigns the tags specified in the template to the incident.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incidentTags")]
    public IReadOnlyDictionary<string, string>? IncidentTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IncidentTemplate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Impact.ValueEquals(other.Impact)
            && Summary.ValueEquals(other.Summary)
            && DedupeString.ValueEquals(other.DedupeString)
            && NotificationTargets.ValueEquals(other.NotificationTargets)
            && IncidentTags.ValueEquals(other.IncidentTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Impact);
        hash.AddValue(Summary);
        hash.AddValue(DedupeString);
        hash.AddValue(NotificationTargets);
        hash.AddValue(IncidentTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
