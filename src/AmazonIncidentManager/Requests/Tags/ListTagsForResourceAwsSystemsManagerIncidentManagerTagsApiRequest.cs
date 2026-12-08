using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResourceAwsSystemsManagerIncidentManagerTagsApi operation.
/// </summary>
public sealed record ListTagsForResourceAwsSystemsManagerIncidentManagerTagsApiRequest
{
    public required XAmzTargetAwsSystemsManagerIncidentManagerTagsApi XAmzTarget { get; init; }
}
