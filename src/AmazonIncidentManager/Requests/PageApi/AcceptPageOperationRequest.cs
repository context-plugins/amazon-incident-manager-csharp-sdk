using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.PageApi;

/// <summary>
/// The inputs of the AcceptPage operation.
/// </summary>
public sealed record AcceptPageOperationRequest
{
    public required XAmzTargetAwsSystemsManagerIncidentManagerPageApi XAmzTarget { get; init; }
}
