using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.EngagementApi;

/// <summary>
/// The inputs of the StopEngagement operation.
/// </summary>
public sealed record StopEngagementOperationRequest
{
    public required XAmzTargetStopEngagement XAmzTarget { get; init; }
}
