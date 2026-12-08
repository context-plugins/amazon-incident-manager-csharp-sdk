using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.CreateResponsePlan;

/// <summary>
/// The inputs of the CreateResponsePlanInvoke operation.
/// </summary>
public sealed record CreateResponsePlanOperationRequest
{
    public CreateResponsePlanRequest? Body { get; init; }
}
