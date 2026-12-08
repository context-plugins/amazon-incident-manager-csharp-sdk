using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.PageApi;

/// <summary>
/// The inputs of the ListPagesByEngagement operation.
/// </summary>
public sealed record ListPagesByEngagementOperationRequest
{
    public required XAmzTargetListPagesByEngagement XAmzTarget { get; init; }
}
