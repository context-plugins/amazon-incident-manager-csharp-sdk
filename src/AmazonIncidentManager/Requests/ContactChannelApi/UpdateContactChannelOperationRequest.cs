using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.ContactChannelApi;

/// <summary>
/// The inputs of the UpdateContactChannel operation.
/// </summary>
public sealed record UpdateContactChannelOperationRequest
{
    public required XAmzTargetUpdateContactChannel XAmzTarget { get; init; }
}
