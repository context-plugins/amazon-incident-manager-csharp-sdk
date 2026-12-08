using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record UpdateDeletionProtectionRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replication set to update.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies if deletion protection is turned on or off in your account.
    /// </summary>
    [JsonPropertyName("deletionProtected")]
    public required bool DeletionProtected { get; init; }

    /// <summary>
    /// A token that ensures that the operation is called only once with the specified details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
