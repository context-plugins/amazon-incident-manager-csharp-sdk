using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

/// <summary>
/// The type of contact for a resolution step.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsSystemsManagerIncidentManagerOperationsApi>))]
public sealed class TypeAwsSystemsManagerIncidentManagerOperationsApi : OpenStringEnum<TypeAwsSystemsManagerIncidentManagerOperationsApi>
{
    private TypeAwsSystemsManagerIncidentManagerOperationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsSystemsManagerIncidentManagerOperationsApi Personal = new("PERSONAL");

    public static readonly TypeAwsSystemsManagerIncidentManagerOperationsApi Escalation = new("ESCALATION");

    public static readonly TypeAwsSystemsManagerIncidentManagerOperationsApi OncallSchedule = new("ONCALL_SCHEDULE");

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
