using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopEngagement>))]
public sealed class XAmzTargetStopEngagement : OpenStringEnum<XAmzTargetStopEngagement>
{
    private XAmzTargetStopEngagement(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopEngagement SsmContactsStopEngagement = new("SSMContacts.StopEngagement");

    public TResult Match<TResult>(Func<TResult> onSsmContactsStopEngagement, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsStopEngagement => onSsmContactsStopEngagement(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsStopEngagement, Action<string> otherwise)
    {
        if (this == SsmContactsStopEngagement) onSsmContactsStopEngagement();
        else otherwise(Value);
    }
}
