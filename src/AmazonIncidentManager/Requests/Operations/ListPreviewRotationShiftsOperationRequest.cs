using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.Operations;

/// <summary>
/// The inputs of the ListPreviewRotationShifts operation.
/// </summary>
public sealed record ListPreviewRotationShiftsOperationRequest
{
    public required XAmzTargetListPreviewRotationShifts XAmzTarget { get; init; }
}
