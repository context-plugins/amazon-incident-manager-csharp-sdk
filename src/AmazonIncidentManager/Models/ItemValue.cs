using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ItemValue
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the related item, if the related item is an Amazon resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The URL, if the related item is a non-Amazon Web Services resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <summary>
    /// The metric definition, if the related item is a metric in Amazon CloudWatch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricDefinition")]
    public string? MetricDefinition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pagerDutyIncidentDetail")]
    public PagerDutyIncidentDetail? PagerDutyIncidentDetail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
