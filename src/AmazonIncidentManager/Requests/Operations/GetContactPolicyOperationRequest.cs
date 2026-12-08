using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.Operations;

/// <summary>
/// The inputs of the GetContactPolicy operation.
/// </summary>
public sealed record GetContactPolicyOperationRequest
{
    public required XAmzTargetGetContactPolicy XAmzTarget { get; init; }
}
