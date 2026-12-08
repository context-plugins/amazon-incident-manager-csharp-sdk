using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

/// <summary>
/// The type of contact channel. The type is SMS, VOICE, or EMAIL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGetContactChannelResult>))]
public sealed class TypeGetContactChannelResult : OpenStringEnum<TypeGetContactChannelResult>
{
    private TypeGetContactChannelResult(string value) : base(value)
    {
    }

    public static readonly TypeGetContactChannelResult Sms = new("SMS");

    public static readonly TypeGetContactChannelResult Voice = new("VOICE");

    public static readonly TypeGetContactChannelResult Email = new("EMAIL");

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
