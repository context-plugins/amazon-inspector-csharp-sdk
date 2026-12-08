using AmazonInspector.Models;

namespace AmazonInspector.Requests.Reporting;

/// <summary>
/// The inputs of the CancelFindingsReport operation.
/// </summary>
public sealed record CancelFindingsReportRequest
{
    public ReportingCancelRequest? Body { get; init; }
}
