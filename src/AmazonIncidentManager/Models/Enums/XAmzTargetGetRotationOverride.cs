using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetRotationOverride>))]
public sealed class XAmzTargetGetRotationOverride : OpenStringEnum<XAmzTargetGetRotationOverride>
{
    private XAmzTargetGetRotationOverride(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetRotationOverride SsmContactsGetRotationOverride = new(
        "SSMContacts.GetRotationOverride");

    public TResult Match<TResult>(Func<TResult> onSsmContactsGetRotationOverride, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsGetRotationOverride => onSsmContactsGetRotationOverride(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsGetRotationOverride, Action<string> otherwise)
    {
        if (this == SsmContactsGetRotationOverride) onSsmContactsGetRotationOverride();
        else otherwise(Value);
    }
}
