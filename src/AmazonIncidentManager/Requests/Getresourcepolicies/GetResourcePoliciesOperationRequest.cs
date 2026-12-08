using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.Getresourcepolicies;

/// <summary>
/// The inputs of the GetResourcePolicies operation.
/// </summary>
public sealed record GetResourcePoliciesOperationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the response plan with the attached resource policy.
    /// </summary>
    public required string ResourceArn { get; init; }

    public GetResourcePoliciesRequest? Body { get; init; }
}
