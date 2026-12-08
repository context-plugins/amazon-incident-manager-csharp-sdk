using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record PagerDutyIncidentConfiguration
{
    /// <summary>
    /// The ID of the PagerDuty service that the response plan associates with an incident when it launches.
    /// </summary>
    [JsonPropertyName("serviceId")]
    public required string ServiceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
