using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSystemsManagerIncidentManagerRotationApi>))]
public sealed class XAmzTargetAwsSystemsManagerIncidentManagerRotationApi : OpenStringEnum<XAmzTargetAwsSystemsManagerIncidentManagerRotationApi>
{
    private XAmzTargetAwsSystemsManagerIncidentManagerRotationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSystemsManagerIncidentManagerRotationApi SsmContactsCreateRotation = new(
        "SSMContacts.CreateRotation");

    public TResult Match<TResult>(Func<TResult> onSsmContactsCreateRotation, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsCreateRotation => onSsmContactsCreateRotation(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsCreateRotation, Action<string> otherwise)
    {
        if (this == SsmContactsCreateRotation) onSsmContactsCreateRotation();
        else otherwise(Value);
    }
}
