using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.RotationApi;

/// <summary>
/// The inputs of the CreateRotation operation.
/// </summary>
public sealed record CreateRotationOperationRequest
{
    public required XAmzTargetAwsSystemsManagerIncidentManagerRotationApi XAmzTarget { get; init; }
}
