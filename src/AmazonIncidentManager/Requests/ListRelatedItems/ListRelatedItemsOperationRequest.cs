using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.ListRelatedItems;

/// <summary>
/// The inputs of the ListRelatedItemsInvoke operation.
/// </summary>
public sealed record ListRelatedItemsOperationRequest
{
    public ListRelatedItemsRequest? Body { get; init; }
}
