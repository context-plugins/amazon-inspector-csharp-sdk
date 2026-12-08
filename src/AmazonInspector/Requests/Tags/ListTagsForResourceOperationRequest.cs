namespace AmazonInspector.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceOperationRequest
{
    /// <summary>
    /// The Amazon resource number (ARN) of the resource to list tags of.
    /// </summary>
    public required string ResourceArn { get; init; }
}
