using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.ListResponsePlans;

/// <summary>
/// The inputs of the ListResponsePlansInvoke operation.
/// </summary>
public sealed record ListResponsePlansOperationRequest
{
    public ListResponsePlansRequest? Body { get; init; }
}
