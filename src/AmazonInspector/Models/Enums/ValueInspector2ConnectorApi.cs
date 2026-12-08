using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The connector type value to filter by.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueInspector2ConnectorApi>))]
public sealed class ValueInspector2ConnectorApi : OpenStringEnum<ValueInspector2ConnectorApi>
{
    private ValueInspector2ConnectorApi(string value) : base(value)
    {
    }

    public static readonly ValueInspector2ConnectorApi CustomerManaged = new("CUSTOMER_MANAGED");

    public static readonly ValueInspector2ConnectorApi ServiceLinked = new("SERVICE_LINKED");

    public TResult Match<TResult>(Func<TResult> onCustomerManaged,
        Func<TResult> onServiceLinked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomerManaged => onCustomerManaged(),
            _ when this == ServiceLinked => onServiceLinked(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomerManaged, Action onServiceLinked, Action<string> otherwise)
    {
        if (this == CustomerManaged) onCustomerManaged();
        else if (this == ServiceLinked) onServiceLinked();
        else otherwise(Value);
    }
}
