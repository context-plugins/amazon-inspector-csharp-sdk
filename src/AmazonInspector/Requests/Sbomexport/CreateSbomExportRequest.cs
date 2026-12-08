using AmazonInspector.Models;

namespace AmazonInspector.Requests.Sbomexport;

/// <summary>
/// The inputs of the CreateSbomExport operation.
/// </summary>
public sealed record CreateSbomExportRequest
{
    public SbomexportCreateRequest? Body { get; init; }
}
