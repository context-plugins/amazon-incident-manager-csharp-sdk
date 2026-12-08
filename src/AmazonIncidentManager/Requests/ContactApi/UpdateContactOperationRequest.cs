using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.ContactApi;

/// <summary>
/// The inputs of the UpdateContact operation.
/// </summary>
public sealed record UpdateContactOperationRequest
{
    public required XAmzTargetUpdateContact XAmzTarget { get; init; }
}
