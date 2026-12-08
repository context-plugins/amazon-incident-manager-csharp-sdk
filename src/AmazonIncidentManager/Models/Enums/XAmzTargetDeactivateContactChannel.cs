using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeactivateContactChannel>))]
public sealed class XAmzTargetDeactivateContactChannel : OpenStringEnum<XAmzTargetDeactivateContactChannel>
{
    private XAmzTargetDeactivateContactChannel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeactivateContactChannel SsmContactsDeactivateContactChannel = new(
        "SSMContacts.DeactivateContactChannel");

    public TResult Match<TResult>(Func<TResult> onSsmContactsDeactivateContactChannel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsDeactivateContactChannel => onSsmContactsDeactivateContactChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsDeactivateContactChannel, Action<string> otherwise)
    {
        if (this == SsmContactsDeactivateContactChannel) onSsmContactsDeactivateContactChannel();
        else otherwise(Value);
    }
}
