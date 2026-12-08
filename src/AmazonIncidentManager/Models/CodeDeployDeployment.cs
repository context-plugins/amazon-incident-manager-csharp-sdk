using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record CodeDeployDeployment
{
    /// <summary>
    /// The timestamp for when the CodeDeploy deployment began.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the CodeDeploy deployment ended. Not reported for deployments that are still in progress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public string? EndTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the CodeDeploy deployment group associated with the deployment.
    /// </summary>
    [JsonPropertyName("deploymentGroupArn")]
    public required string DeploymentGroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the CodeDeploy deployment.
    /// </summary>
    [JsonPropertyName("deploymentId")]
    public required string DeploymentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
