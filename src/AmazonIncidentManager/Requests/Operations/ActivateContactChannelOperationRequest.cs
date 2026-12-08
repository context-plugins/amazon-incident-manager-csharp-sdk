using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.Operations;

/// <summary>
/// The inputs of the ActivateContactChannel operation.
/// </summary>
public sealed record ActivateContactChannelOperationRequest
{
    public required XAmzTargetAwsSystemsManagerIncidentManagerOperationsApi XAmzTarget { get; init; }
}
