using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.RotationApi;

/// <summary>
/// The inputs of the ListRotations operation.
/// </summary>
public sealed record ListRotationsOperationRequest
{
    public required XAmzTargetListRotations XAmzTarget { get; init; }
}
