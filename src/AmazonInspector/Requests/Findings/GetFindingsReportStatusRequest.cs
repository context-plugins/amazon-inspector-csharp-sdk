using AmazonInspector.Models;

namespace AmazonInspector.Requests.Findings;

/// <summary>
/// The inputs of the GetFindingsReportStatus operation.
/// </summary>
public sealed record GetFindingsReportStatusRequest
{
    public ReportingStatusGetRequest? Body { get; init; }
}
