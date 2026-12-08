using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.Putresourcepolicy;

/// <summary>
/// The inputs of the PutResourcePolicy operation.
/// </summary>
public sealed record PutResourcePolicyOperationRequest
{
    public PutResourcePolicyRequest? Body { get; init; }
}
