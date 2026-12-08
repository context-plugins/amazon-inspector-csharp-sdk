using AmazonInspector.Models;

namespace AmazonInspector.Requests.Filters;

/// <summary>
/// The inputs of the ListFilters operation.
/// </summary>
public sealed record ListFiltersRequest
{
    public FiltersListRequest? Body { get; init; }
}
