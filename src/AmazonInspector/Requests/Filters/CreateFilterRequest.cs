using AmazonInspector.Models;

namespace AmazonInspector.Requests.Filters;

/// <summary>
/// The inputs of the CreateFilter operation.
/// </summary>
public sealed record CreateFilterRequest
{
    public FiltersCreateRequest? Body { get; init; }
}
