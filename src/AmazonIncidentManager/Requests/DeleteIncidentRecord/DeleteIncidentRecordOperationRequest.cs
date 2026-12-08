using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.DeleteIncidentRecord;

/// <summary>
/// The inputs of the DeleteIncidentRecordInvoke operation.
/// </summary>
public sealed record DeleteIncidentRecordOperationRequest
{
    public DeleteIncidentRecordRequest? Body { get; init; }
}
