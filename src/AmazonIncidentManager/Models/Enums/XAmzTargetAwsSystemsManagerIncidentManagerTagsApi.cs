using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSystemsManagerIncidentManagerTagsApi>))]
public sealed class XAmzTargetAwsSystemsManagerIncidentManagerTagsApi : OpenStringEnum<XAmzTargetAwsSystemsManagerIncidentManagerTagsApi>
{
    private XAmzTargetAwsSystemsManagerIncidentManagerTagsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSystemsManagerIncidentManagerTagsApi SsmContactsListTagsForResource = new(
        "SSMContacts.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onSsmContactsListTagsForResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsListTagsForResource => onSsmContactsListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsListTagsForResource, Action<string> otherwise)
    {
        if (this == SsmContactsListTagsForResource) onSsmContactsListTagsForResource();
        else otherwise(Value);
    }
}
