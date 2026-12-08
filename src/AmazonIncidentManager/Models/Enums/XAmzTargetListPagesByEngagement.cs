using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPagesByEngagement>))]
public sealed class XAmzTargetListPagesByEngagement : OpenStringEnum<XAmzTargetListPagesByEngagement>
{
    private XAmzTargetListPagesByEngagement(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPagesByEngagement SsmContactsListPagesByEngagement = new(
        "SSMContacts.ListPagesByEngagement");

    public TResult Match<TResult>(Func<TResult> onSsmContactsListPagesByEngagement, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsListPagesByEngagement => onSsmContactsListPagesByEngagement(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsListPagesByEngagement, Action<string> otherwise)
    {
        if (this == SsmContactsListPagesByEngagement) onSsmContactsListPagesByEngagement();
        else otherwise(Value);
    }
}
