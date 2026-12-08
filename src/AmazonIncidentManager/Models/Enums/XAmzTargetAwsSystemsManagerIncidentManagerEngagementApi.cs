using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSystemsManagerIncidentManagerEngagementApi>))]
public sealed class XAmzTargetAwsSystemsManagerIncidentManagerEngagementApi : OpenStringEnum<XAmzTargetAwsSystemsManagerIncidentManagerEngagementApi>
{
    private XAmzTargetAwsSystemsManagerIncidentManagerEngagementApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSystemsManagerIncidentManagerEngagementApi SsmContactsDescribeEngagement = new(
        "SSMContacts.DescribeEngagement");

    public TResult Match<TResult>(Func<TResult> onSsmContactsDescribeEngagement, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsDescribeEngagement => onSsmContactsDescribeEngagement(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsDescribeEngagement, Action<string> otherwise)
    {
        if (this == SsmContactsDescribeEngagement) onSsmContactsDescribeEngagement();
        else otherwise(Value);
    }
}
