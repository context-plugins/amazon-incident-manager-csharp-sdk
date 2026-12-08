using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.Tags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the response plan you're adding the tags to.
    /// </summary>
    public required string ResourceArn { get; init; }

    public TagsRequest? Body { get; init; }
}
