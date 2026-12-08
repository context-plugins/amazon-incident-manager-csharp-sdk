using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSystemsManagerIncidentManagerPageApi>))]
public sealed class XAmzTargetAwsSystemsManagerIncidentManagerPageApi : OpenStringEnum<XAmzTargetAwsSystemsManagerIncidentManagerPageApi>
{
    private XAmzTargetAwsSystemsManagerIncidentManagerPageApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSystemsManagerIncidentManagerPageApi SsmContactsAcceptPage = new(
        "SSMContacts.AcceptPage");

    public TResult Match<TResult>(Func<TResult> onSsmContactsAcceptPage, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsAcceptPage => onSsmContactsAcceptPage(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsAcceptPage, Action<string> otherwise)
    {
        if (this == SsmContactsAcceptPage) onSsmContactsAcceptPage();
        else otherwise(Value);
    }
}
