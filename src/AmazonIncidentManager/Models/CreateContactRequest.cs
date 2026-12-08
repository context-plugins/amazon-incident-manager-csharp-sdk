using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;
using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Models;

public record CreateContactRequest
{
    /// <summary>
    /// The short name to quickly identify a contact or escalation plan. The contact alias must be unique and identifiable.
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
    /// The type of contact to create. PERSONAL: A single, individual contact. ESCALATION: An escalation plan. ONCALL_SCHEDULE: An on-call schedule.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeCreateContactRequest Type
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

    /// <summary>
    /// Adds a tag to the target. You can only tag resources created in the first Region of your replication set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// A token ensuring that the operation is called only once with the specified details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdempotencyToken")]
    public string? IdempotencyToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateContactRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Alias.ValueEquals(other.Alias)
            && DisplayName.ValueEquals(other.DisplayName)
            && Type.ValueEquals(other.Type)
            && Plan.ValueEquals(other.Plan)
            && Tags.ValueEquals(other.Tags)
            && IdempotencyToken.ValueEquals(other.IdempotencyToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Alias);
        hash.AddValue(DisplayName);
        hash.AddValue(Type);
        hash.AddValue(Plan);
        hash.AddValue(Tags);
        hash.AddValue(IdempotencyToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
