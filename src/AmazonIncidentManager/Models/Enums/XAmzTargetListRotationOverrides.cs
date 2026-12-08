using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRotationOverrides>))]
public sealed class XAmzTargetListRotationOverrides : OpenStringEnum<XAmzTargetListRotationOverrides>
{
    private XAmzTargetListRotationOverrides(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRotationOverrides SsmContactsListRotationOverrides = new(
        "SSMContacts.ListRotationOverrides");

    public TResult Match<TResult>(Func<TResult> onSsmContactsListRotationOverrides, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsListRotationOverrides => onSsmContactsListRotationOverrides(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsListRotationOverrides, Action<string> otherwise)
    {
        if (this == SsmContactsListRotationOverrides) onSsmContactsListRotationOverrides();
        else otherwise(Value);
    }
}
