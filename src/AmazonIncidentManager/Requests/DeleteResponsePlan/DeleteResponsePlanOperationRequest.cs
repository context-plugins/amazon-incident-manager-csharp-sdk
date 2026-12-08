using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.DeleteResponsePlan;

/// <summary>
/// The inputs of the DeleteResponsePlanInvoke operation.
/// </summary>
public sealed record DeleteResponsePlanOperationRequest
{
    public DeleteResponsePlanRequest? Body { get; init; }
}
