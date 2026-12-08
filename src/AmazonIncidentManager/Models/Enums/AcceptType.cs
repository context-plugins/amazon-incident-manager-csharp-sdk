using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

/// <summary>
/// The type indicates if the page was DELIVERED or READ.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AcceptType>))]
public sealed class AcceptType : OpenStringEnum<AcceptType>
{
    private AcceptType(string value) : base(value)
    {
    }

    public static readonly AcceptType Delivered = new("DELIVERED");

    public static readonly AcceptType Read = new("READ");

    public TResult Match<TResult>(Func<TResult> onDelivered, Func<TResult> onRead, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Delivered => onDelivered(),
            _ when this == Read => onRead(),
            _ => otherwise(Value)
        };

    public void Match(Action onDelivered, Action onRead, Action<string> otherwise)
    {
        if (this == Delivered) onDelivered();
        else if (this == Read) onRead();
        else otherwise(Value);
    }
}
