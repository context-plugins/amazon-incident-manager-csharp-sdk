using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.ContactChannelApi;

/// <summary>
/// The inputs of the DeleteContactChannel operation.
/// </summary>
public sealed record DeleteContactChannelOperationRequest
{
    public required XAmzTargetDeleteContactChannel XAmzTarget { get; init; }
}
