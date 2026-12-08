using System.Collections.Generic;

namespace AmazonIncidentManager.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the response plan you're removing a tag from.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The name of the tag to remove from the response plan.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
