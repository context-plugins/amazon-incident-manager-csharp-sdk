using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.CreateReplicationSet;

/// <summary>
/// The inputs of the CreateReplicationSetInvoke operation.
/// </summary>
public sealed record CreateReplicationSetOperationRequest
{
    public CreateReplicationSetRequest? Body { get; init; }
}
