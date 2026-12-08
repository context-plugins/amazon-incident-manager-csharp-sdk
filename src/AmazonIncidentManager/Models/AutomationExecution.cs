using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AutomationExecution
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the automation process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ssmExecutionArn")]
    public string? SsmExecutionArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
