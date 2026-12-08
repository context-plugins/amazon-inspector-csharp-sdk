using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRulesPackages>))]
public sealed class XAmzTargetListRulesPackages : OpenStringEnum<XAmzTargetListRulesPackages>
{
    private XAmzTargetListRulesPackages(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRulesPackages InspectorServiceListRulesPackages = new(
        "InspectorService.ListRulesPackages");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceListRulesPackages, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceListRulesPackages => onInspectorServiceListRulesPackages(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceListRulesPackages, Action<string> otherwise)
    {
        if (this == InspectorServiceListRulesPackages) onInspectorServiceListRulesPackages();
        else otherwise(Value);
    }
}
