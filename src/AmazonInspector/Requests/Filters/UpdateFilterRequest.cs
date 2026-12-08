using AmazonInspector.Models;

namespace AmazonInspector.Requests.Filters;

/// <summary>
/// The inputs of the UpdateFilter operation.
/// </summary>
public sealed record UpdateFilterRequest
{
    public FiltersUpdateRequest? Body { get; init; }
}
