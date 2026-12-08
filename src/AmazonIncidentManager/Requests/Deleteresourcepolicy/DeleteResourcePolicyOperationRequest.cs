using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.Deleteresourcepolicy;

/// <summary>
/// The inputs of the DeleteResourcePolicy operation.
/// </summary>
public sealed record DeleteResourcePolicyOperationRequest
{
    public DeleteResourcePolicyRequest? Body { get; init; }
}
