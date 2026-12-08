using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRotationShifts>))]
public sealed class XAmzTargetListRotationShifts : OpenStringEnum<XAmzTargetListRotationShifts>
{
    private XAmzTargetListRotationShifts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRotationShifts SsmContactsListRotationShifts = new(
        "SSMContacts.ListRotationShifts");

    public TResult Match<TResult>(Func<TResult> onSsmContactsListRotationShifts, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsListRotationShifts => onSsmContactsListRotationShifts(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsListRotationShifts, Action<string> otherwise)
    {
        if (this == SsmContactsListRotationShifts) onSsmContactsListRotationShifts();
        else otherwise(Value);
    }
}
