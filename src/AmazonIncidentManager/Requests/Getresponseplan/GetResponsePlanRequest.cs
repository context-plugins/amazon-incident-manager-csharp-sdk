namespace AmazonIncidentManager.Requests.Getresponseplan;

/// <summary>
/// The inputs of the GetResponsePlan operation.
/// </summary>
public sealed record GetResponsePlanRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the response plan.
    /// </summary>
    public required string Arn { get; init; }
}
