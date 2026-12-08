using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.ContactApi;

/// <summary>
/// The inputs of the CreateContact operation.
/// </summary>
public sealed record CreateContactOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
