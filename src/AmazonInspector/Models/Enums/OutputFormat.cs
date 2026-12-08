using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The output format for the vulnerability report.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputFormat>))]
public sealed class OutputFormat : OpenStringEnum<OutputFormat>
{
    private OutputFormat(string value) : base(value)
    {
    }

    public static readonly OutputFormat CycloneDx15 = new("CYCLONE_DX_1_5");

    public static readonly OutputFormat Inspector = new("INSPECTOR");

    public static readonly OutputFormat InspectorAlt = new("INSPECTOR_ALT");

    public TResult Match<TResult>(Func<TResult> onCycloneDx15,
        Func<TResult> onInspector,
        Func<TResult> onInspectorAlt,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CycloneDx15 => onCycloneDx15(),
            _ when this == Inspector => onInspector(),
            _ when this == InspectorAlt => onInspectorAlt(),
            _ => otherwise(Value)
        };

    public void Match(Action onCycloneDx15, Action onInspector, Action onInspectorAlt, Action<string> otherwise)
    {
        if (this == CycloneDx15) onCycloneDx15();
        else if (this == Inspector) onInspector();
        else if (this == InspectorAlt) onInspectorAlt();
        else otherwise(Value);
    }
}
