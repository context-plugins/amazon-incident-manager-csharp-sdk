namespace AmazonIncidentManager.Requests.Deletereplicationset;

/// <summary>
/// The inputs of the DeleteReplicationSet operation.
/// </summary>
public sealed record DeleteReplicationSetRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replication set you're deleting.
    /// </summary>
    public required string Arn { get; init; }
}
