using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetContactChannel>))]
public sealed class XAmzTargetGetContactChannel : OpenStringEnum<XAmzTargetGetContactChannel>
{
    private XAmzTargetGetContactChannel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetContactChannel SsmContactsGetContactChannel = new(
        "SSMContacts.GetContactChannel");

    public TResult Match<TResult>(Func<TResult> onSsmContactsGetContactChannel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsGetContactChannel => onSsmContactsGetContactChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsGetContactChannel, Action<string> otherwise)
    {
        if (this == SsmContactsGetContactChannel) onSsmContactsGetContactChannel();
        else otherwise(Value);
    }
}
