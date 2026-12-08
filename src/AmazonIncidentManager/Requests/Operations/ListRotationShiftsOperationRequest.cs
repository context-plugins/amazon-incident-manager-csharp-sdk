using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.Operations;

/// <summary>
/// The inputs of the ListRotationShifts operation.
/// </summary>
public sealed record ListRotationShiftsOperationRequest
{
    public required XAmzTargetListRotationShifts XAmzTarget { get; init; }
}
