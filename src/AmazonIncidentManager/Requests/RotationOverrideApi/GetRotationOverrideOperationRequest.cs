using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.RotationOverrideApi;

/// <summary>
/// The inputs of the GetRotationOverride operation.
/// </summary>
public sealed record GetRotationOverrideOperationRequest
{
    public required XAmzTargetGetRotationOverride XAmzTarget { get; init; }
}
