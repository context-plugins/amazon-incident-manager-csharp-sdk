using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record IncidentRecord
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the incident record.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The summary of the incident. The summary is a brief synopsis of what occurred, what's currently happening, and context of the incident.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }

    /// <summary>
    /// The current status of the incident.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The impact of the incident on customers and applications. Supported impact codes 1 - Critical 2 - High 3 - Medium 4 - Low 5 - No Impact
    /// </summary>
    [JsonPropertyName("impact")]
    public required int Impact { get; init; }

    /// <summary>
    /// The timestamp for when Incident Manager created the incident record.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required string CreationTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the incident was resolved. This appears as a timeline event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolvedTime")]
    public string? ResolvedTime { get; init; }

    /// <summary>
    /// The timestamp for when the incident was most recently modified.
    /// </summary>
    [JsonPropertyName("lastModifiedTime")]
    public required string LastModifiedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Who modified the incident most recently.
    /// </summary>
    [JsonPropertyName("lastModifiedBy")]
    public required string LastModifiedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The runbook, or automation document, that's run at the beginning of the incident.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("automationExecutions")]
    public IReadOnlyList<AutomationExecution>? AutomationExecutions { get; init; }

    [JsonPropertyName("incidentRecordSource")]
    public required IncidentRecordSource IncidentRecordSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The string Incident Manager uses to prevent duplicate incidents from being created by the same incident in the same account.
    /// </summary>
    [JsonPropertyName("dedupeString")]
    public required string DedupeString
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
    /// The Amazon SNS targets that are notified when updates are made to an incident.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationTargets")]
    public IReadOnlyList<NotificationTargetItem>? NotificationTargets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IncidentRecord? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Title.ValueEquals(other.Title)
            && Summary.ValueEquals(other.Summary)
            && Status.ValueEquals(other.Status)
            && Impact.ValueEquals(other.Impact)
            && CreationTime.ValueEquals(other.CreationTime)
            && ResolvedTime.ValueEquals(other.ResolvedTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && AutomationExecutions.ValueEquals(other.AutomationExecutions)
            && IncidentRecordSource.ValueEquals(other.IncidentRecordSource)
            && DedupeString.ValueEquals(other.DedupeString)
            && ChatChannel.ValueEquals(other.ChatChannel)
            && NotificationTargets.ValueEquals(other.NotificationTargets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Title);
        hash.AddValue(Summary);
        hash.AddValue(Status);
        hash.AddValue(Impact);
        hash.AddValue(CreationTime);
        hash.AddValue(ResolvedTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(AutomationExecutions);
        hash.AddValue(IncidentRecordSource);
        hash.AddValue(DedupeString);
        hash.AddValue(ChatChannel);
        hash.AddValue(NotificationTargets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
