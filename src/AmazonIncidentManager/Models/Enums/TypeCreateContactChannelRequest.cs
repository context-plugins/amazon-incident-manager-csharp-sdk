using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

/// <summary>
/// Incident Manager supports three types of contact channels: SMS VOICE EMAIL
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeCreateContactChannelRequest>))]
public sealed class TypeCreateContactChannelRequest : OpenStringEnum<TypeCreateContactChannelRequest>
{
    private TypeCreateContactChannelRequest(string value) : base(value)
    {
    }

    public static readonly TypeCreateContactChannelRequest Sms = new("SMS");

    public static readonly TypeCreateContactChannelRequest Voice = new("VOICE");

    public static readonly TypeCreateContactChannelRequest Email = new("EMAIL");

    public TResult Match<TResult>(Func<TResult> onSms,
        Func<TResult> onVoice,
        Func<TResult> onEmail,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sms => onSms(),
            _ when this == Voice => onVoice(),
            _ when this == Email => onEmail(),
            _ => otherwise(Value)
        };

    public void Match(Action onSms, Action onVoice, Action onEmail, Action<string> otherwise)
    {
        if (this == Sms) onSms();
        else if (this == Voice) onVoice();
        else if (this == Email) onEmail();
        else otherwise(Value);
    }
}
