using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record StartIncidentRequest
{
    /// <summary>
    /// A token ensuring that the operation is called only once with the specified details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the response plan that pre-defines summary, chat channels, Amazon SNS topics, runbooks, title, and impact of the incident.
    /// </summary>
    [JsonPropertyName("responsePlanArn")]
    public required string ResponsePlanArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provide a title for the incident. Providing a title overwrites the title provided by the response plan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Defines the impact to the customers. Providing an impact overwrites the impact provided by a response plan. Supported impact codes 1 - Critical 2 - High 3 - Medium 4 - Low 5 - No Impact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("impact")]
    public int? Impact { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerDetails")]
    public TriggerDetails? TriggerDetails { get; init; }

    /// <summary>
    /// Add related items to the incident for other responders to use. Related items are Amazon Web Services resources, external links, or files uploaded to an Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relatedItems")]
    public IReadOnlyList<RelatedItem>? RelatedItems { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartIncidentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && ResponsePlanArn.ValueEquals(other.ResponsePlanArn)
            && Title.ValueEquals(other.Title)
            && Impact.ValueEquals(other.Impact)
            && TriggerDetails.ValueEquals(other.TriggerDetails)
            && RelatedItems.ValueEquals(other.RelatedItems)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(ResponsePlanArn);
        hash.AddValue(Title);
        hash.AddValue(Impact);
        hash.AddValue(TriggerDetails);
        hash.AddValue(RelatedItems);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
