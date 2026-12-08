using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateContact>))]
public sealed class XAmzTargetUpdateContact : OpenStringEnum<XAmzTargetUpdateContact>
{
    private XAmzTargetUpdateContact(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateContact SsmContactsUpdateContact = new("SSMContacts.UpdateContact");

    public TResult Match<TResult>(Func<TResult> onSsmContactsUpdateContact, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsUpdateContact => onSsmContactsUpdateContact(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsUpdateContact, Action<string> otherwise)
    {
        if (this == SsmContactsUpdateContact) onSsmContactsUpdateContact();
        else otherwise(Value);
    }
}
