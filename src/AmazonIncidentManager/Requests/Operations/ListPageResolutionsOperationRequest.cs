using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.Operations;

/// <summary>
/// The inputs of the ListPageResolutions operation.
/// </summary>
public sealed record ListPageResolutionsOperationRequest
{
    public required XAmzTargetListPageResolutions XAmzTarget { get; init; }
}
