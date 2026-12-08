using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

/// <summary>
/// The type of shift rotation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeRotationShift>))]
public sealed class TypeRotationShift : OpenStringEnum<TypeRotationShift>
{
    private TypeRotationShift(string value) : base(value)
    {
    }

    public static readonly TypeRotationShift Regular = new("REGULAR");

    public static readonly TypeRotationShift Overridden = new("OVERRIDDEN");

    public TResult Match<TResult>(Func<TResult> onRegular,
        Func<TResult> onOverridden,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Regular => onRegular(),
            _ when this == Overridden => onOverridden(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegular, Action onOverridden, Action<string> otherwise)
    {
        if (this == Regular) onRegular();
        else if (this == Overridden) onOverridden();
        else otherwise(Value);
    }
}
