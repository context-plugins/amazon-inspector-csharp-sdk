using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// Specifies the type of the assessment report that you want to generate. There are two types of assessment reports: a finding report and a full report. For more information, see Assessment Reports.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReportType>))]
public sealed class ReportType : OpenStringEnum<ReportType>
{
    private ReportType(string value) : base(value)
    {
    }

    public static readonly ReportType Finding = new("FINDING");

    public static readonly ReportType Full = new("FULL");

    public TResult Match<TResult>(Func<TResult> onFinding, Func<TResult> onFull, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Finding => onFinding(),
            _ when this == Full => onFull(),
            _ => otherwise(Value)
        };

    public void Match(Action onFinding, Action onFull, Action<string> otherwise)
    {
        if (this == Finding) onFinding();
        else if (this == Full) onFull();
        else otherwise(Value);
    }
}
