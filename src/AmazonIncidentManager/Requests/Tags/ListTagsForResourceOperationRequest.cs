namespace AmazonIncidentManager.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceOperationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the response plan or incident.
    /// </summary>
    public required string ResourceArn { get; init; }
}
