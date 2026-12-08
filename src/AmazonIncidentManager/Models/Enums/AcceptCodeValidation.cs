using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

/// <summary>
/// An optional field that Incident Manager uses to ENFORCE AcceptCode validation when acknowledging an page. Acknowledgement can occur by replying to a page, or when entering the AcceptCode in the console. Enforcing AcceptCode validation causes Incident Manager to verify that the code entered by the user matches the code sent by Incident Manager with the page. Incident Manager can also IGNORE AcceptCode validation. Ignoring AcceptCode validation causes Incident Manager to accept any value entered for the AcceptCode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AcceptCodeValidation>))]
public sealed class AcceptCodeValidation : OpenStringEnum<AcceptCodeValidation>
{
    private AcceptCodeValidation(string value) : base(value)
    {
    }

    public static readonly AcceptCodeValidation Ignore = new("IGNORE");

    public static readonly AcceptCodeValidation Enforce = new("ENFORCE");

    public TResult Match<TResult>(Func<TResult> onIgnore, Func<TResult> onEnforce, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ignore => onIgnore(),
            _ when this == Enforce => onEnforce(),
            _ => otherwise(Value)
        };

    public void Match(Action onIgnore, Action onEnforce, Action<string> otherwise)
    {
        if (this == Ignore) onIgnore();
        else if (this == Enforce) onEnforce();
        else otherwise(Value);
    }
}
