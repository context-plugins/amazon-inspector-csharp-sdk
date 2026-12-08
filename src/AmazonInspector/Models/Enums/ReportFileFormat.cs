using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// Specifies the file format (html or pdf) of the assessment report that you want to generate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReportFileFormat>))]
public sealed class ReportFileFormat : OpenStringEnum<ReportFileFormat>
{
    private ReportFileFormat(string value) : base(value)
    {
    }

    public static readonly ReportFileFormat Html = new("HTML");

    public static readonly ReportFileFormat Pdf = new("PDF");

    public TResult Match<TResult>(Func<TResult> onHtml, Func<TResult> onPdf, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Html => onHtml(),
            _ when this == Pdf => onPdf(),
            _ => otherwise(Value)
        };

    public void Match(Action onHtml, Action onPdf, Action<string> otherwise)
    {
        if (this == Html) onHtml();
        else if (this == Pdf) onPdf();
        else otherwise(Value);
    }
}
