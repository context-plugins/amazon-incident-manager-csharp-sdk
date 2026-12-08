using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.ContactApi;

/// <summary>
/// The inputs of the DeleteContact operation.
/// </summary>
public sealed record DeleteContactOperationRequest
{
    public required XAmzTargetDeleteContact XAmzTarget { get; init; }
}
