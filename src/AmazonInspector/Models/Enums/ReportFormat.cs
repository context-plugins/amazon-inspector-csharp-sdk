using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The format of the report. Valid values are PDF and CSV. If no value is specified, the report format defaults to PDF.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReportFormat>))]
public sealed class ReportFormat : OpenStringEnum<ReportFormat>
{
    private ReportFormat(string value) : base(value)
    {
    }

    public static readonly ReportFormat Pdf = new("PDF");

    public static readonly ReportFormat Csv = new("CSV");

    public TResult Match<TResult>(Func<TResult> onPdf, Func<TResult> onCsv, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pdf => onPdf(),
            _ when this == Csv => onCsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onPdf, Action onCsv, Action<string> otherwise)
    {
        if (this == Pdf) onPdf();
        else if (this == Csv) onCsv();
        else otherwise(Value);
    }
}
