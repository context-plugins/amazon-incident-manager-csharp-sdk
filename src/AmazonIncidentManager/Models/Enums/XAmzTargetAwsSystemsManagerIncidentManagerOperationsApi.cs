using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSystemsManagerIncidentManagerOperationsApi>))]
public sealed class XAmzTargetAwsSystemsManagerIncidentManagerOperationsApi : OpenStringEnum<XAmzTargetAwsSystemsManagerIncidentManagerOperationsApi>
{
    private XAmzTargetAwsSystemsManagerIncidentManagerOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSystemsManagerIncidentManagerOperationsApi SsmContactsActivateContactChannel = new(
        "SSMContacts.ActivateContactChannel");

    public TResult Match<TResult>(Func<TResult> onSsmContactsActivateContactChannel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsActivateContactChannel => onSsmContactsActivateContactChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsActivateContactChannel, Action<string> otherwise)
    {
        if (this == SsmContactsActivateContactChannel) onSsmContactsActivateContactChannel();
        else otherwise(Value);
    }
}
