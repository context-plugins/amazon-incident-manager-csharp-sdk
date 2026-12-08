using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record HandOffTime
{
    /// <summary>
    /// The hour when an on-call rotation shift begins or ends.
    /// </summary>
    [JsonPropertyName("HourOfDay")]
    public required int HourOfDay { get; init; }

    /// <summary>
    /// The minute when an on-call rotation shift begins or ends.
    /// </summary>
    [JsonPropertyName("MinuteOfHour")]
    public required int MinuteOfHour { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
