using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteRotationOverride>))]
public sealed class XAmzTargetDeleteRotationOverride : OpenStringEnum<XAmzTargetDeleteRotationOverride>
{
    private XAmzTargetDeleteRotationOverride(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteRotationOverride SsmContactsDeleteRotationOverride = new(
        "SSMContacts.DeleteRotationOverride");

    public TResult Match<TResult>(Func<TResult> onSsmContactsDeleteRotationOverride, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsDeleteRotationOverride => onSsmContactsDeleteRotationOverride(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsDeleteRotationOverride, Action<string> otherwise)
    {
        if (this == SsmContactsDeleteRotationOverride) onSsmContactsDeleteRotationOverride();
        else otherwise(Value);
    }
}
