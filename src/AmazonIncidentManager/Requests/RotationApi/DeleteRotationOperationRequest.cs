using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.RotationApi;

/// <summary>
/// The inputs of the DeleteRotation operation.
/// </summary>
public sealed record DeleteRotationOperationRequest
{
    public required XAmzTargetDeleteRotation XAmzTarget { get; init; }
}
