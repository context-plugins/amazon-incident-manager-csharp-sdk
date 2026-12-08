using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteContact>))]
public sealed class XAmzTargetDeleteContact : OpenStringEnum<XAmzTargetDeleteContact>
{
    private XAmzTargetDeleteContact(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteContact SsmContactsDeleteContact = new("SSMContacts.DeleteContact");

    public TResult Match<TResult>(Func<TResult> onSsmContactsDeleteContact, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsDeleteContact => onSsmContactsDeleteContact(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsDeleteContact, Action<string> otherwise)
    {
        if (this == SsmContactsDeleteContact) onSsmContactsDeleteContact();
        else otherwise(Value);
    }
}
