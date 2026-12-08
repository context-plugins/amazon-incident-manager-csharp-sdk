using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetContact>))]
public sealed class XAmzTargetGetContact : OpenStringEnum<XAmzTargetGetContact>
{
    private XAmzTargetGetContact(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetContact SsmContactsGetContact = new("SSMContacts.GetContact");

    public TResult Match<TResult>(Func<TResult> onSsmContactsGetContact, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsGetContact => onSsmContactsGetContact(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsGetContact, Action<string> otherwise)
    {
        if (this == SsmContactsGetContact) onSsmContactsGetContact();
        else otherwise(Value);
    }
}
