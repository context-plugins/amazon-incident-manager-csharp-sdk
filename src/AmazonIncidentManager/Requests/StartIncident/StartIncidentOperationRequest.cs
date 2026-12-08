using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.StartIncident;

/// <summary>
/// The inputs of the StartIncidentInvoke operation.
/// </summary>
public sealed record StartIncidentOperationRequest
{
    public StartIncidentRequest? Body { get; init; }
}
