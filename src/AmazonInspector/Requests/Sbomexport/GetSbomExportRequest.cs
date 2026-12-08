using AmazonInspector.Models;

namespace AmazonInspector.Requests.Sbomexport;

/// <summary>
/// The inputs of the GetSbomExport operation.
/// </summary>
public sealed record GetSbomExportRequest
{
    public SbomexportGetRequest? Body { get; init; }
}
