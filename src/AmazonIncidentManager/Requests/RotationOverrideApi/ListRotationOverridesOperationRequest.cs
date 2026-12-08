using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.RotationOverrideApi;

/// <summary>
/// The inputs of the ListRotationOverrides operation.
/// </summary>
public sealed record ListRotationOverridesOperationRequest
{
    public required XAmzTargetListRotationOverrides XAmzTarget { get; init; }
}
