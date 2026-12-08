using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.EngagementApi;

/// <summary>
/// The inputs of the StartEngagement operation.
/// </summary>
public sealed record StartEngagementOperationRequest
{
    public required XAmzTargetStartEngagement XAmzTarget { get; init; }
}
