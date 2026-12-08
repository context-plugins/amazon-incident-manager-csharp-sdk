using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record MonthlySetting
{
    /// <summary>
    /// The day of the month when monthly recurring on-call rotations begin.
    /// </summary>
    [JsonPropertyName("DayOfMonth")]
    public required int DayOfMonth { get; init; }

    [JsonPropertyName("HandOffTime")]
    public required HandOffTime HandOffTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
