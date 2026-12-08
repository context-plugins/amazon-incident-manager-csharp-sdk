using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.PageApi;

/// <summary>
/// The inputs of the ListPagesByContact operation.
/// </summary>
public sealed record ListPagesByContactOperationRequest
{
    public required XAmzTargetListPagesByContact XAmzTarget { get; init; }
}
