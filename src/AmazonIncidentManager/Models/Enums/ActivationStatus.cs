using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

/// <summary>
/// A Boolean value describing if the contact channel has been activated or not. If the contact channel isn't activated, Incident Manager can't engage the contact through it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActivationStatus>))]
public sealed class ActivationStatus : OpenStringEnum<ActivationStatus>
{
    private ActivationStatus(string value) : base(value)
    {
    }

    public static readonly ActivationStatus Activated = new("ACTIVATED");

    public static readonly ActivationStatus NotActivated = new("NOT_ACTIVATED");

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
