using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record CreateRotationRequest
{
    /// <summary>
    /// The name of the rotation.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the contacts to add to the rotation. Only the PERSONAL contact type is supported. The contact types ESCALATION and ONCALL_SCHEDULE are not supported for this operation. The order that you list the contacts in is their shift order in the rotation schedule. To change the order of the contact's shifts, use the UpdateRotation operation.
    /// </summary>
    [JsonPropertyName("ContactIds")]
    public required IReadOnlyList<string> ContactIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the rotation goes into effect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time zone to base the rotation’s activity on in Internet Assigned Numbers Authority (IANA) format. For example: "America/Los_Angeles", "UTC", or "Asia/Seoul". For more information, see the Time Zone Database on the IANA website. Designators for time zones that don’t support Daylight Savings Time rules, such as Pacific Standard Time (PST), are not supported.
    /// </summary>
    [JsonPropertyName("TimeZoneId")]
    public required string TimeZoneId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Recurrence")]
    public required RecurrenceSettings Recurrence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional metadata to assign to the rotation. Tags enable you to categorize a resource in different ways, such as by purpose, owner, or environment. For more information, see Tagging Incident Manager resources in the Incident Manager User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// A token that ensures that the operation is called only once with the specified details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdempotencyToken")]
    public string? IdempotencyToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateRotationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ContactIds.ValueEquals(other.ContactIds)
            && StartTime.ValueEquals(other.StartTime)
            && TimeZoneId.ValueEquals(other.TimeZoneId)
            && Recurrence.ValueEquals(other.Recurrence)
            && Tags.ValueEquals(other.Tags)
            && IdempotencyToken.ValueEquals(other.IdempotencyToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ContactIds);
        hash.AddValue(StartTime);
        hash.AddValue(TimeZoneId);
        hash.AddValue(Recurrence);
        hash.AddValue(Tags);
        hash.AddValue(IdempotencyToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
