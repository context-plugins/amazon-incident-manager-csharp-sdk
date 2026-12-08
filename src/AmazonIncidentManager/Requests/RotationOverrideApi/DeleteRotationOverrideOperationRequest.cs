using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.RotationOverrideApi;

/// <summary>
/// The inputs of the DeleteRotationOverride operation.
/// </summary>
public sealed record DeleteRotationOverrideOperationRequest
{
    public required XAmzTargetDeleteRotationOverride XAmzTarget { get; init; }
}
