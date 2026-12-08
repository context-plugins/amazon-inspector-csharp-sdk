using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Tags;

/// <summary>
/// The inputs of the SetTagsForResource operation.
/// </summary>
public sealed record SetTagsForResourceOperationRequest
{
    public required XAmzTargetSetTagsForResource XAmzTarget { get; init; }
}
