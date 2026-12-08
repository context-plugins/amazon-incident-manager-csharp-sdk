using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPageResolutions>))]
public sealed class XAmzTargetListPageResolutions : OpenStringEnum<XAmzTargetListPageResolutions>
{
    private XAmzTargetListPageResolutions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPageResolutions SsmContactsListPageResolutions = new(
        "SSMContacts.ListPageResolutions");

    public TResult Match<TResult>(Func<TResult> onSsmContactsListPageResolutions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsListPageResolutions => onSsmContactsListPageResolutions(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsListPageResolutions, Action<string> otherwise)
    {
        if (this == SsmContactsListPageResolutions) onSsmContactsListPageResolutions();
        else otherwise(Value);
    }
}
