using AmazonIncidentManager.Models;

namespace AmazonIncidentManager.Requests.ListIncidentRecords;

/// <summary>
/// The inputs of the ListIncidentRecordsInvoke operation.
/// </summary>
public sealed record ListIncidentRecordsOperationRequest
{
    public ListIncidentRecordsRequest? Body { get; init; }
}
