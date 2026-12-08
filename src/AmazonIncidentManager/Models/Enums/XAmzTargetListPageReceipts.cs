using System;
using System.Text.Json.Serialization;
using AmazonIncidentManager.Core.Enum;

namespace AmazonIncidentManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPageReceipts>))]
public sealed class XAmzTargetListPageReceipts : OpenStringEnum<XAmzTargetListPageReceipts>
{
    private XAmzTargetListPageReceipts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPageReceipts SsmContactsListPageReceipts = new("SSMContacts.ListPageReceipts");

    public TResult Match<TResult>(Func<TResult> onSsmContactsListPageReceipts, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SsmContactsListPageReceipts => onSsmContactsListPageReceipts(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsmContactsListPageReceipts, Action<string> otherwise)
    {
        if (this == SsmContactsListPageReceipts) onSsmContactsListPageReceipts();
        else otherwise(Value);
    }
}
