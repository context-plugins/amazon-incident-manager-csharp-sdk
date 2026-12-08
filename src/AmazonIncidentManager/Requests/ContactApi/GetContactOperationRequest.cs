using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.ContactApi;

/// <summary>
/// The inputs of the GetContact operation.
/// </summary>
public sealed record GetContactOperationRequest
{
    public required XAmzTargetGetContact XAmzTarget { get; init; }
}
