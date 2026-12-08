using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.UpdateRelatedItems;

/// <summary>
/// The inputs of the UpdateRelatedItemsInvoke operation.
/// </summary>
public sealed record UpdateRelatedItemsOperationRequest
{
    public UpdateRelatedItemsRequest? Body { get; init; }
}
