using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Findings;

/// <summary>
/// The inputs of the ListFindingsInspector2FindingsApi operation.
/// </summary>
public sealed record ListFindingsInspector2FindingsApiRequest
{
    public required XAmzTargetListFindings XAmzTarget { get; init; }
}
