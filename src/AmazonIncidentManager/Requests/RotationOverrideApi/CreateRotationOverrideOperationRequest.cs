using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.RotationOverrideApi;

/// <summary>
/// The inputs of the CreateRotationOverride operation.
/// </summary>
public sealed record CreateRotationOverrideOperationRequest
{
    public required XAmzTargetAwsSystemsManagerIncidentManagerRotationOverrideApi XAmzTarget { get; init; }
}
