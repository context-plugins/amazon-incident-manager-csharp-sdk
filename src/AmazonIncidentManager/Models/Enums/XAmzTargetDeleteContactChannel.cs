using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteContactChannel>))]
public sealed class XAmzTargetDeleteContactChannel : OpenStringEnum<XAmzTargetDeleteContactChannel>
{
    private XAmzTargetDeleteContactChannel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteContactChannel SsmContactsDeleteContactChannel = new(
        "SSMContacts.DeleteContactChannel");

    public TResult Match<TResult>(Func<TResult> onSsmContactsDeleteContactChannel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsDeleteContactChannel => onSsmContactsDeleteContactChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsDeleteContactChannel, Action<string> otherwise)
    {
        if (this == SsmContactsDeleteContactChannel) onSsmContactsDeleteContactChannel();
        else otherwise(Value);
    }
}
