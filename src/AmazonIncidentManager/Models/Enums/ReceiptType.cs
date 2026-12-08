using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

/// <summary>
/// The type follows the engagement cycle, SENT, DELIVERED, and READ.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReceiptType>))]
public sealed class ReceiptType : OpenStringEnum<ReceiptType>
{
    private ReceiptType(string value) : base(value)
    {
    }

    public static readonly ReceiptType Delivered = new("DELIVERED");

    public static readonly ReceiptType Error = new("ERROR");

    public static readonly ReceiptType Read = new("READ");

    public static readonly ReceiptType Sent = new("SENT");

    public static readonly ReceiptType Stop = new("STOP");

    public TResult Match<TResult>(Func<TResult> onDelivered,
        Func<TResult> onError,
        Func<TResult> onRead,
        Func<TResult> onSent,
        Func<TResult> onStop,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Delivered => onDelivered(),
            _ when this == Error => onError(),
            _ when this == Read => onRead(),
            _ when this == Sent => onSent(),
            _ when this == Stop => onStop(),
            _ => otherwise(Value)
        };

    public void Match(Action onDelivered,
        Action onError,
        Action onRead,
        Action onSent,
        Action onStop,
        Action<string> otherwise)
    {
        if (this == Delivered) onDelivered();
        else if (this == Error) onError();
        else if (this == Read) onRead();
        else if (this == Sent) onSent();
        else if (this == Stop) onStop();
        else otherwise(Value);
    }
}
