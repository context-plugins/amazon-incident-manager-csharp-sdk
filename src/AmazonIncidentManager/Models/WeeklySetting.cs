using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;
using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Models;

public record WeeklySetting
{
    /// <summary>
    /// The day of the week when weekly recurring on-call shift rotations begins.
    /// </summary>
    [JsonPropertyName("DayOfWeek")]
    public required DayOfWeekEnum DayOfWeek
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("HandOffTime")]
    public required HandOffTime HandOffTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
