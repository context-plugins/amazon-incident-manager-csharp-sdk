using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.ContactChannelApi;

/// <summary>
/// The inputs of the GetContactChannel operation.
/// </summary>
public sealed record GetContactChannelOperationRequest
{
    public required XAmzTargetGetContactChannel XAmzTarget { get; init; }
}
