using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.PageApi;

/// <summary>
/// The inputs of the DescribePage operation.
/// </summary>
public sealed record DescribePageOperationRequest
{
    public required XAmzTargetDescribePage XAmzTarget { get; init; }
}
