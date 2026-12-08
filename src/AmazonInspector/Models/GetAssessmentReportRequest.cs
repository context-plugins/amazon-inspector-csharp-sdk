using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record GetAssessmentReportRequest
{
    /// <summary>
    /// The ARN that specifies the assessment run for which you want to generate a report.
    /// </summary>
    [JsonPropertyName("assessmentRunArn")]
    public required string AssessmentRunArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the file format (html or pdf) of the assessment report that you want to generate.
    /// </summary>
    [JsonPropertyName("reportFileFormat")]
    public required ReportFileFormat ReportFileFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the type of the assessment report that you want to generate. There are two types of assessment reports: a finding report and a full report. For more information, see Assessment Reports.
    /// </summary>
    [JsonPropertyName("reportType")]
    public required ReportType ReportType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
