using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartEngagement>))]
public sealed class XAmzTargetStartEngagement : OpenStringEnum<XAmzTargetStartEngagement>
{
    private XAmzTargetStartEngagement(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartEngagement SsmContactsStartEngagement = new("SSMContacts.StartEngagement");

    public TResult Match<TResult>(Func<TResult> onSsmContactsStartEngagement, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsStartEngagement => onSsmContactsStartEngagement(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsStartEngagement, Action<string> otherwise)
    {
        if (this == SsmContactsStartEngagement) onSsmContactsStartEngagement();
        else otherwise(Value);
    }
}
