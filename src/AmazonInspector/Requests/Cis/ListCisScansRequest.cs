using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cis;

/// <summary>
/// The inputs of the ListCisScans operation.
/// </summary>
public sealed record ListCisScansRequest
{
    public CisScanListRequest? Body { get; init; }
}
