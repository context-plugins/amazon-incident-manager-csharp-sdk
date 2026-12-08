using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.EngagementApi;

/// <summary>
/// The inputs of the ListEngagements operation.
/// </summary>
public sealed record ListEngagementsOperationRequest
{
    public required XAmzTargetListEngagements XAmzTarget { get; init; }
}
