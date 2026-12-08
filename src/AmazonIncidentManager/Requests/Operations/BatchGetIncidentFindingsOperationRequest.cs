using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetIncidentFindings operation.
/// </summary>
public sealed record BatchGetIncidentFindingsOperationRequest
{
    public BatchGetIncidentFindingsRequest? Body { get; init; }
}
