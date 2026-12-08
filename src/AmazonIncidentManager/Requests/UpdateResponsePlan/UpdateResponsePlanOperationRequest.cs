using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.UpdateResponsePlan;

/// <summary>
/// The inputs of the UpdateResponsePlanInvoke operation.
/// </summary>
public sealed record UpdateResponsePlanOperationRequest
{
    public UpdateResponsePlanRequest? Body { get; init; }
}
