using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

/// <summary>
/// The type of contact to create. PERSONAL: A single, individual contact. ESCALATION: An escalation plan. ONCALL_SCHEDULE: An on-call schedule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeCreateContactRequest>))]
public sealed class TypeCreateContactRequest : OpenStringEnum<TypeCreateContactRequest>
{
    private TypeCreateContactRequest(string value) : base(value)
    {
    }

    public static readonly TypeCreateContactRequest Personal = new("PERSONAL");

    public static readonly TypeCreateContactRequest Escalation = new("ESCALATION");

    public static readonly TypeCreateContactRequest OncallSchedule = new("ONCALL_SCHEDULE");

    public TResult Match<TResult>(Func<TResult> onPersonal,
        Func<TResult> onEscalation,
        Func<TResult> onOncallSchedule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Personal => onPersonal(),
            _ when this == Escalation => onEscalation(),
            _ when this == OncallSchedule => onOncallSchedule(),
            _ => otherwise(Value)
        };

    public void Match(Action onPersonal, Action onEscalation, Action onOncallSchedule, Action<string> otherwise)
    {
        if (this == Personal) onPersonal();
        else if (this == Escalation) onEscalation();
        else if (this == OncallSchedule) onOncallSchedule();
        else otherwise(Value);
    }
}
