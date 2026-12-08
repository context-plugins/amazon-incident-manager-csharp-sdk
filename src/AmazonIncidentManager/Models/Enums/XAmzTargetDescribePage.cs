using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePage>))]
public sealed class XAmzTargetDescribePage : OpenStringEnum<XAmzTargetDescribePage>
{
    private XAmzTargetDescribePage(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePage SsmContactsDescribePage = new("SSMContacts.DescribePage");

    public TResult Match<TResult>(Func<TResult> onSsmContactsDescribePage, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsDescribePage => onSsmContactsDescribePage(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsDescribePage, Action<string> otherwise)
    {
        if (this == SsmContactsDescribePage) onSsmContactsDescribePage();
        else otherwise(Value);
    }
}
