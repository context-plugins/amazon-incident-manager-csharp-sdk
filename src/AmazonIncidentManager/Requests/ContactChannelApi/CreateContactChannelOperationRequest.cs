using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.ContactChannelApi;

/// <summary>
/// The inputs of the CreateContactChannel operation.
/// </summary>
public sealed record CreateContactChannelOperationRequest
{
    public required XAmzTargetAwsSystemsManagerIncidentManagerContactChannelApi XAmzTarget { get; init; }
}
