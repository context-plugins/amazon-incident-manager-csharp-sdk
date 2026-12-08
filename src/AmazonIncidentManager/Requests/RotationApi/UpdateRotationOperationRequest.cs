using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.RotationApi;

/// <summary>
/// The inputs of the UpdateRotation operation.
/// </summary>
public sealed record UpdateRotationOperationRequest
{
    public required XAmzTargetUpdateRotation XAmzTarget { get; init; }
}
