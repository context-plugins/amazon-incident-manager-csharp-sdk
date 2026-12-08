using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPagesByContact>))]
public sealed class XAmzTargetListPagesByContact : OpenStringEnum<XAmzTargetListPagesByContact>
{
    private XAmzTargetListPagesByContact(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPagesByContact SsmContactsListPagesByContact = new(
        "SSMContacts.ListPagesByContact");

    public TResult Match<TResult>(Func<TResult> onSsmContactsListPagesByContact, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsListPagesByContact => onSsmContactsListPagesByContact(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsListPagesByContact, Action<string> otherwise)
    {
        if (this == SsmContactsListPagesByContact) onSsmContactsListPagesByContact();
        else otherwise(Value);
    }
}
