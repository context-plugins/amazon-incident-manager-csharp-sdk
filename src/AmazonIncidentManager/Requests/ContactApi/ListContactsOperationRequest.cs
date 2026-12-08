using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.ContactApi;

/// <summary>
/// The inputs of the ListContacts operation.
/// </summary>
public sealed record ListContactsOperationRequest
{
    public required XAmzTargetListContacts XAmzTarget { get; init; }
}
