using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRotations>))]
public sealed class XAmzTargetListRotations : OpenStringEnum<XAmzTargetListRotations>
{
    private XAmzTargetListRotations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRotations SsmContactsListRotations = new("SSMContacts.ListRotations");

    public TResult Match<TResult>(Func<TResult> onSsmContactsListRotations, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsListRotations => onSsmContactsListRotations(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsListRotations, Action<string> otherwise)
    {
        if (this == SsmContactsListRotations) onSsmContactsListRotations();
        else otherwise(Value);
    }
}
