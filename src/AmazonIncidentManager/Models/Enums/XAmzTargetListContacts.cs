using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListContacts>))]
public sealed class XAmzTargetListContacts : OpenStringEnum<XAmzTargetListContacts>
{
    private XAmzTargetListContacts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListContacts SsmContactsListContacts = new("SSMContacts.ListContacts");

    public TResult Match<TResult>(Func<TResult> onSsmContactsListContacts, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsListContacts => onSsmContactsListContacts(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsListContacts, Action<string> otherwise)
    {
        if (this == SsmContactsListContacts) onSsmContactsListContacts();
        else otherwise(Value);
    }
}
