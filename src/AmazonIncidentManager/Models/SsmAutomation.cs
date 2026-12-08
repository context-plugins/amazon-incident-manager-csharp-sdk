using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Extensions;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager.Models;

public record SsmAutomation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the role that the automation document will assume when running commands.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The automation document's name.
    /// </summary>
    [JsonPropertyName("documentName")]
    public required string DocumentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The automation document's version to use when running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentVersion")]
    public string? DocumentVersion { get; init; }

    /// <summary>
    /// The account that the automation document will be run in. This can be in either the management account or an application account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetAccount")]
    public string? TargetAccount { get; init; }

    /// <summary>
    /// The key-value pair parameters to use when running the automation document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, JsonElement>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The key-value pair to resolve dynamic parameter values when processing a Systems Manager Automation runbook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamicParameters")]
    public IReadOnlyDictionary<string, DynamicSsmParameterValue>? DynamicParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SsmAutomation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RoleArn.ValueEquals(other.RoleArn)
            && DocumentName.ValueEquals(other.DocumentName)
            && DocumentVersion.ValueEquals(other.DocumentVersion)
            && TargetAccount.ValueEquals(other.TargetAccount)
            && Parameters.ValueEquals(other.Parameters)
            && DynamicParameters.ValueEquals(other.DynamicParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RoleArn);
        hash.AddValue(DocumentName);
        hash.AddValue(DocumentVersion);
        hash.AddValue(TargetAccount);
        hash.AddValue(Parameters);
        hash.AddValue(DynamicParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
