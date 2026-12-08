using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResourceInspector2TagsApi operation.
/// </summary>
public sealed record ListTagsForResourceInspector2TagsApiRequest
{
    public required XAmzTargetInspector2TagsApi XAmzTarget { get; init; }
}
