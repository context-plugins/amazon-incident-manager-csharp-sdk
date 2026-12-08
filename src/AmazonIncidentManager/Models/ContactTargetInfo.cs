using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record ContactTargetInfo
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactId")]
    public string? ContactId { get; init; }

    /// <summary>
    /// A Boolean value determining if the contact's acknowledgement stops the progress of stages in the plan.
    /// </summary>
    [JsonPropertyName("IsEssential")]
    public required bool IsEssential { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
