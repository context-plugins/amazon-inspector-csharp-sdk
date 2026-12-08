using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesnippet;

/// <summary>
/// The inputs of the BatchGetCodeSnippet operation.
/// </summary>
public sealed record BatchGetCodeSnippetRequest
{
    public CodesnippetBatchgetRequest? Body { get; init; }
}
