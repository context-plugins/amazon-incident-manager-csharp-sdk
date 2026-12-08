using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record GetIncidentRecordOutput
{
    [JsonPropertyName("incidentRecord")]
    public required IncidentRecord IncidentRecord
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
