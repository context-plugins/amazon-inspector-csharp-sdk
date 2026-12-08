using AmazonInspector.Models;

namespace AmazonInspector.Requests.Sbomexport;

/// <summary>
/// The inputs of the CancelSbomExport operation.
/// </summary>
public sealed record CancelSbomExportRequest
{
    public SbomexportCancelRequest? Body { get; init; }
}
