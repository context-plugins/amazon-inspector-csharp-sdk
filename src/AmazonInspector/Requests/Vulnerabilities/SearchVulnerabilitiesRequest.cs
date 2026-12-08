using AmazonInspector.Models;

namespace AmazonInspector.Requests.Vulnerabilities;

/// <summary>
/// The inputs of the SearchVulnerabilities operation.
/// </summary>
public sealed record SearchVulnerabilitiesRequest
{
    public VulnerabilitiesSearchRequest? Body { get; init; }
}
