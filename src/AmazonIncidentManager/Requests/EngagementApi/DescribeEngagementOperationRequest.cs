using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.EngagementApi;

/// <summary>
/// The inputs of the DescribeEngagement operation.
/// </summary>
public sealed record DescribeEngagementOperationRequest
{
    public required XAmzTargetAwsSystemsManagerIncidentManagerEngagementApi XAmzTarget { get; init; }
}
