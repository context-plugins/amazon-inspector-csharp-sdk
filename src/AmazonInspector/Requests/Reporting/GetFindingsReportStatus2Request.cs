using AmazonInspector.Models;

namespace AmazonInspector.Requests.Reporting;

/// <summary>
/// The inputs of the GetFindingsReportStatus2 operation.
/// </summary>
public sealed record GetFindingsReportStatus2Request
{
    public ReportingStatusGetRequest? Body { get; init; }
}
