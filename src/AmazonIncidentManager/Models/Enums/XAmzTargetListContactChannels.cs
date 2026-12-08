using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListContactChannels>))]
public sealed class XAmzTargetListContactChannels : OpenStringEnum<XAmzTargetListContactChannels>
{
    private XAmzTargetListContactChannels(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListContactChannels SsmContactsListContactChannels = new(
        "SSMContacts.ListContactChannels");

    public TResult Match<TResult>(Func<TResult> onSsmContactsListContactChannels, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsListContactChannels => onSsmContactsListContactChannels(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsListContactChannels, Action<string> otherwise)
    {
        if (this == SsmContactsListContactChannels) onSsmContactsListContactChannels();
        else otherwise(Value);
    }
}
