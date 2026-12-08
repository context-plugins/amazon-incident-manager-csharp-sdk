using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

/// <summary>
/// A Boolean value indicating if the contact channel has been activated or not.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActivationStatusGetContactChannelResult>))]
public sealed class ActivationStatusGetContactChannelResult : OpenStringEnum<ActivationStatusGetContactChannelResult>
{
    private ActivationStatusGetContactChannelResult(string value) : base(value)
    {
    }

    public static readonly ActivationStatusGetContactChannelResult Activated = new("ACTIVATED");

    public static readonly ActivationStatusGetContactChannelResult NotActivated = new("NOT_ACTIVATED");

    public TResult Match<TResult>(Func<TResult> onActivated,
        Func<TResult> onNotActivated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Activated => onActivated(),
            _ when this == NotActivated => onNotActivated(),
            _ => otherwise(Value)
        };

    public void Match(Action onActivated, Action onNotActivated, Action<string> otherwise)
    {
        if (this == Activated) onActivated();
        else if (this == NotActivated) onNotActivated();
        else otherwise(Value);
    }
}
