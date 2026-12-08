namespace AmazonIncidentManager.Requests.Getreplicationset;

/// <summary>
/// The inputs of the GetReplicationSet operation.
/// </summary>
public sealed record GetReplicationSetRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replication set you want to retrieve.
    /// </summary>
    public required string Arn { get; init; }
}
