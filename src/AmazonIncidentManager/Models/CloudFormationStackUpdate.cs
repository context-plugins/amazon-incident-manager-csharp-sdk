using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record CloudFormationStackUpdate
{
    /// <summary>
    /// The timestamp for when the CloudFormation stack creation or update began.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the CloudFormation stack creation or update ended. Not reported for deployments that are still in progress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public string? EndTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the CloudFormation stack involved in the update.
    /// </summary>
    [JsonPropertyName("stackArn")]
    public required string StackArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
