using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterCrossAccountAccessRole>))]
public sealed class XAmzTargetRegisterCrossAccountAccessRole : OpenStringEnum<XAmzTargetRegisterCrossAccountAccessRole>
{
    private XAmzTargetRegisterCrossAccountAccessRole(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterCrossAccountAccessRole InspectorServiceRegisterCrossAccountAccessRole = new(
        "InspectorService.RegisterCrossAccountAccessRole");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceRegisterCrossAccountAccessRole,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                InspectorServiceRegisterCrossAccountAccessRole => onInspectorServiceRegisterCrossAccountAccessRole(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceRegisterCrossAccountAccessRole, Action<string> otherwise)
    {
        if (this == InspectorServiceRegisterCrossAccountAccessRole) onInspectorServiceRegisterCrossAccountAccessRole();
        else otherwise(Value);
    }
}
