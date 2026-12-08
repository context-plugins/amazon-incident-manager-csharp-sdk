using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.UpdateReplicationSet;

/// <summary>
/// The inputs of the UpdateReplicationSetInvoke operation.
/// </summary>
public sealed record UpdateReplicationSetOperationRequest
{
    public UpdateReplicationSetRequest? Body { get; init; }
}
