using AmazonInspector.Models;

namespace AmazonInspector.Requests.Reporting;

/// <summary>
/// The inputs of the CreateFindingsReport operation.
/// </summary>
public sealed record CreateFindingsReportRequest
{
    public ReportingCreateRequest? Body { get; init; }
}
