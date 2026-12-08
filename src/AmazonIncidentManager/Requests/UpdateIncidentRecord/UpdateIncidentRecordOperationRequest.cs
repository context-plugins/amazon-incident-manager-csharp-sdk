using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.UpdateIncidentRecord;

/// <summary>
/// The inputs of the UpdateIncidentRecordInvoke operation.
/// </summary>
public sealed record UpdateIncidentRecordOperationRequest
{
    public UpdateIncidentRecordRequest? Body { get; init; }
}
