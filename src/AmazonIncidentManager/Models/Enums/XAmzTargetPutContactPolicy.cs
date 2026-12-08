using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutContactPolicy>))]
public sealed class XAmzTargetPutContactPolicy : OpenStringEnum<XAmzTargetPutContactPolicy>
{
    private XAmzTargetPutContactPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutContactPolicy SsmContactsPutContactPolicy = new("SSMContacts.PutContactPolicy");

    public TResult Match<TResult>(Func<TResult> onSsmContactsPutContactPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsPutContactPolicy => onSsmContactsPutContactPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsPutContactPolicy, Action<string> otherwise)
    {
        if (this == SsmContactsPutContactPolicy) onSsmContactsPutContactPolicy();
        else otherwise(Value);
    }
}
