using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.UpdateDeletionProtection;

/// <summary>
/// The inputs of the UpdateDeletionProtectionInvoke operation.
/// </summary>
public sealed record UpdateDeletionProtectionOperationRequest
{
    public UpdateDeletionProtectionRequest? Body { get; init; }
}
