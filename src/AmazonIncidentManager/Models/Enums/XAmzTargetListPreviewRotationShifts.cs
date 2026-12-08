using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPreviewRotationShifts>))]
public sealed class XAmzTargetListPreviewRotationShifts : OpenStringEnum<XAmzTargetListPreviewRotationShifts>
{
    private XAmzTargetListPreviewRotationShifts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPreviewRotationShifts SsmContactsListPreviewRotationShifts = new(
        "SSMContacts.ListPreviewRotationShifts");

    public TResult Match<TResult>(Func<TResult> onSsmContactsListPreviewRotationShifts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsListPreviewRotationShifts => onSsmContactsListPreviewRotationShifts(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsListPreviewRotationShifts, Action<string> otherwise)
    {
        if (this == SsmContactsListPreviewRotationShifts) onSsmContactsListPreviewRotationShifts();
        else otherwise(Value);
    }
}
