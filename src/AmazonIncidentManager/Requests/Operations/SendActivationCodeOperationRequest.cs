using AmazonIncidentManager.Models.Enums;

namespace AmazonIncidentManager.Requests.Operations;

/// <summary>
/// The inputs of the SendActivationCode operation.
/// </summary>
public sealed record SendActivationCodeOperationRequest
{
    public required XAmzTargetSendActivationCode XAmzTarget { get; init; }
}
