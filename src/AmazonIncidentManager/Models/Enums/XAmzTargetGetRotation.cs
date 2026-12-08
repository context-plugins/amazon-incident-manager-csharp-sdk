using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetRotation>))]
public sealed class XAmzTargetGetRotation : OpenStringEnum<XAmzTargetGetRotation>
{
    private XAmzTargetGetRotation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetRotation SsmContactsGetRotation = new("SSMContacts.GetRotation");

    public TResult Match<TResult>(Func<TResult> onSsmContactsGetRotation, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsGetRotation => onSsmContactsGetRotation(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsGetRotation, Action<string> otherwise)
    {
        if (this == SsmContactsGetRotation) onSsmContactsGetRotation();
        else otherwise(Value);
    }
}
