using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSystemsManagerIncidentManagerRotationOverrideApi>))]
public sealed class XAmzTargetAwsSystemsManagerIncidentManagerRotationOverrideApi : OpenStringEnum<XAmzTargetAwsSystemsManagerIncidentManagerRotationOverrideApi>
{
    private XAmzTargetAwsSystemsManagerIncidentManagerRotationOverrideApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSystemsManagerIncidentManagerRotationOverrideApi SsmContactsCreateRotationOverride = new(
        "SSMContacts.CreateRotationOverride");

    public TResult Match<TResult>(Func<TResult> onSsmContactsCreateRotationOverride, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsCreateRotationOverride => onSsmContactsCreateRotationOverride(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsCreateRotationOverride, Action<string> otherwise)
    {
        if (this == SsmContactsCreateRotationOverride) onSsmContactsCreateRotationOverride();
        else otherwise(Value);
    }
}
