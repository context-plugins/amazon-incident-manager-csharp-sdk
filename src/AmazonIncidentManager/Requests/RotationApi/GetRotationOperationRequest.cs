using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.RotationApi;

/// <summary>
/// The inputs of the GetRotation operation.
/// </summary>
public sealed record GetRotationOperationRequest
{
    public required XAmzTargetGetRotation XAmzTarget { get; init; }
}
