using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteRotation>))]
public sealed class XAmzTargetDeleteRotation : OpenStringEnum<XAmzTargetDeleteRotation>
{
    private XAmzTargetDeleteRotation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteRotation SsmContactsDeleteRotation = new("SSMContacts.DeleteRotation");

    public TResult Match<TResult>(Func<TResult> onSsmContactsDeleteRotation, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsDeleteRotation => onSsmContactsDeleteRotation(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsDeleteRotation, Action<string> otherwise)
    {
        if (this == SsmContactsDeleteRotation) onSsmContactsDeleteRotation();
        else otherwise(Value);
    }
}
