using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record FindingDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeDeployDeployment")]
    public CodeDeployDeployment? CodeDeployDeployment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudFormationStackUpdate")]
    public CloudFormationStackUpdate? CloudFormationStackUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
