using AmazonInspector.Models;

namespace AmazonInspector.Requests.Filters;

/// <summary>
/// The inputs of the DeleteFilter operation.
/// </summary>
public sealed record DeleteFilterRequest
{
    public FiltersDeleteRequest? Body { get; init; }
}
