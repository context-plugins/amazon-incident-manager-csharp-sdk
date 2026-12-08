using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.Operations;

/// <summary>
/// The inputs of the PutContactPolicy operation.
/// </summary>
public sealed record PutContactPolicyOperationRequest
{
    public required XAmzTargetPutContactPolicy XAmzTarget { get; init; }
}
