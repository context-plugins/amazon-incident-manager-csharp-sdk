using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.ListReplicationSets;

/// <summary>
/// The inputs of the ListReplicationSetsInvoke operation.
/// </summary>
public sealed record ListReplicationSetsOperationRequest
{
    public ListReplicationSetsRequest? Body { get; init; }
}
