using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateContactChannel>))]
public sealed class XAmzTargetUpdateContactChannel : OpenStringEnum<XAmzTargetUpdateContactChannel>
{
    private XAmzTargetUpdateContactChannel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateContactChannel SsmContactsUpdateContactChannel = new(
        "SSMContacts.UpdateContactChannel");

    public TResult Match<TResult>(Func<TResult> onSsmContactsUpdateContactChannel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsUpdateContactChannel => onSsmContactsUpdateContactChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsUpdateContactChannel, Action<string> otherwise)
    {
        if (this == SsmContactsUpdateContactChannel) onSsmContactsUpdateContactChannel();
        else otherwise(Value);
    }
}
