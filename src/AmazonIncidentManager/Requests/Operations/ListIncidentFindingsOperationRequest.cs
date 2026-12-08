using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.Operations;

/// <summary>
/// The inputs of the ListIncidentFindings operation.
/// </summary>
public sealed record ListIncidentFindingsOperationRequest
{
    public ListIncidentFindingsRequest? Body { get; init; }
}
