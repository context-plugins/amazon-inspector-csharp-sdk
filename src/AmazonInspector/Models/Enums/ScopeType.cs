using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The type of scope. Valid values are TENANT, which scans all resources in the Azure tenant, and SUBSCRIPTION, which scans only the resources in the specified Azure subscriptions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScopeType>))]
public sealed class ScopeType : OpenStringEnum<ScopeType>
{
    private ScopeType(string value) : base(value)
    {
    }

    public static readonly ScopeType Tenant = new("TENANT");

    public static readonly ScopeType Subscription = new("SUBSCRIPTION");

    public TResult Match<TResult>(Func<TResult> onTenant,
        Func<TResult> onSubscription,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tenant => onTenant(),
            _ when this == Subscription => onSubscription(),
            _ => otherwise(Value)
        };

    public void Match(Action onTenant, Action onSubscription, Action<string> otherwise)
    {
        if (this == Tenant) onTenant();
        else if (this == Subscription) onSubscription();
        else otherwise(Value);
    }
}
