using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.Operations;

/// <summary>
/// The inputs of the DeactivateContactChannel operation.
/// </summary>
public sealed record DeactivateContactChannelOperationRequest
{
    public required XAmzTargetDeactivateContactChannel XAmzTarget { get; init; }
}
