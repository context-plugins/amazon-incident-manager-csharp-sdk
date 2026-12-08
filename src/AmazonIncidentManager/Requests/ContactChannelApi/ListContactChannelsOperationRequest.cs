using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.ContactChannelApi;

/// <summary>
/// The inputs of the ListContactChannels operation.
/// </summary>
public sealed record ListContactChannelsOperationRequest
{
    public required XAmzTargetListContactChannels XAmzTarget { get; init; }
}
