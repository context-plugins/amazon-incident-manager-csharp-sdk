using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

/// <summary>
/// The type of contact.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeVariantOwbjtg>))]
public sealed class TypeVariantOwbjtg : OpenStringEnum<TypeVariantOwbjtg>
{
    private TypeVariantOwbjtg(string value) : base(value)
    {
    }

    public static readonly TypeVariantOwbjtg Personal = new("PERSONAL");

    public static readonly TypeVariantOwbjtg Escalation = new("ESCALATION");

    public static readonly TypeVariantOwbjtg OncallSchedule = new("ONCALL_SCHEDULE");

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
