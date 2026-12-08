using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEngagements>))]
public sealed class XAmzTargetListEngagements : OpenStringEnum<XAmzTargetListEngagements>
{
    private XAmzTargetListEngagements(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEngagements SsmContactsListEngagements = new("SSMContacts.ListEngagements");

    public TResult Match<TResult>(Func<TResult> onSsmContactsListEngagements, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsListEngagements => onSsmContactsListEngagements(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsListEngagements, Action<string> otherwise)
    {
        if (this == SsmContactsListEngagements) onSsmContactsListEngagements();
        else otherwise(Value);
    }
}
