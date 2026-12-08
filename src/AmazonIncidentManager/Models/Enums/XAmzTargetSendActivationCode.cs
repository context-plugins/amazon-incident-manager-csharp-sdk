using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSendActivationCode>))]
public sealed class XAmzTargetSendActivationCode : OpenStringEnum<XAmzTargetSendActivationCode>
{
    private XAmzTargetSendActivationCode(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSendActivationCode SsmContactsSendActivationCode = new(
        "SSMContacts.SendActivationCode");

    public TResult Match<TResult>(Func<TResult> onSsmContactsSendActivationCode, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsSendActivationCode => onSsmContactsSendActivationCode(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsSendActivationCode, Action<string> otherwise)
    {
        if (this == SsmContactsSendActivationCode) onSsmContactsSendActivationCode();
        else otherwise(Value);
    }
}
