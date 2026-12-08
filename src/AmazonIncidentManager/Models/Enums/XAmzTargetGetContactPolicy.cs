using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetContactPolicy>))]
public sealed class XAmzTargetGetContactPolicy : OpenStringEnum<XAmzTargetGetContactPolicy>
{
    private XAmzTargetGetContactPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetContactPolicy SsmContactsGetContactPolicy = new("SSMContacts.GetContactPolicy");

    public TResult Match<TResult>(Func<TResult> onSsmContactsGetContactPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsGetContactPolicy => onSsmContactsGetContactPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsGetContactPolicy, Action<string> otherwise)
    {
        if (this == SsmContactsGetContactPolicy) onSsmContactsGetContactPolicy();
        else otherwise(Value);
    }
}
