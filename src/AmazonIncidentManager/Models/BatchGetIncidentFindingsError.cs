using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record BatchGetIncidentFindingsError
{
    /// <summary>
    /// The ID of a specified finding for which an error was returned for a BatchGetIncidentFindings operation.
    /// </summary>
    [JsonPropertyName("findingId")]
    public required string FindingId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The code associated with an error that was returned for a BatchGetIncidentFindings operation.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description for an error that was returned for a BatchGetIncidentFindings operation.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
