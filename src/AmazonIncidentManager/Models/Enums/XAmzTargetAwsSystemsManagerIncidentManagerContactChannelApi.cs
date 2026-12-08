using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSystemsManagerIncidentManagerContactChannelApi>))]
public sealed class XAmzTargetAwsSystemsManagerIncidentManagerContactChannelApi : OpenStringEnum<XAmzTargetAwsSystemsManagerIncidentManagerContactChannelApi>
{
    private XAmzTargetAwsSystemsManagerIncidentManagerContactChannelApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSystemsManagerIncidentManagerContactChannelApi SsmContactsCreateContactChannel = new(
        "SSMContacts.CreateContactChannel");

    public TResult Match<TResult>(Func<TResult> onSsmContactsCreateContactChannel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsCreateContactChannel => onSsmContactsCreateContactChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsCreateContactChannel, Action<string> otherwise)
    {
        if (this == SsmContactsCreateContactChannel) onSsmContactsCreateContactChannel();
        else otherwise(Value);
    }
}
