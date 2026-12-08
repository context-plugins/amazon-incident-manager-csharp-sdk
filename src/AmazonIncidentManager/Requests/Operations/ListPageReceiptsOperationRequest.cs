using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.Operations;

/// <summary>
/// The inputs of the ListPageReceipts operation.
/// </summary>
public sealed record ListPageReceiptsOperationRequest
{
    public required XAmzTargetListPageReceipts XAmzTarget { get; init; }
}
