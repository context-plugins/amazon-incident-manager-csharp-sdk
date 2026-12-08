using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget SsmContactsCreateContact = new("SSMContacts.CreateContact");

    public TResult Match<TResult>(Func<TResult> onSsmContactsCreateContact, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsCreateContact => onSsmContactsCreateContact(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsCreateContact, Action<string> otherwise)
    {
        if (this == SsmContactsCreateContact) onSsmContactsCreateContact();
        else otherwise(Value);
    }
}
