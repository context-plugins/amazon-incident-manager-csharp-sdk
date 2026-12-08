namespace AmazonIncidentManager.Requests.Getincidentrecord;

/// <summary>
/// The inputs of the GetIncidentRecord operation.
/// </summary>
public sealed record GetIncidentRecordRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the incident record.
    /// </summary>
    public required string Arn { get; init; }
}
