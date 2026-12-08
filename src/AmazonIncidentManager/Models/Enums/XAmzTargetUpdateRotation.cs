using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateRotation>))]
public sealed class XAmzTargetUpdateRotation : OpenStringEnum<XAmzTargetUpdateRotation>
{
    private XAmzTargetUpdateRotation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateRotation SsmContactsUpdateRotation = new("SSMContacts.UpdateRotation");

    public TResult Match<TResult>(Func<TResult> onSsmContactsUpdateRotation, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsUpdateRotation => onSsmContactsUpdateRotation(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsUpdateRotation, Action<string> otherwise)
    {
        if (this == SsmContactsUpdateRotation) onSsmContactsUpdateRotation();
        else otherwise(Value);
    }
}
