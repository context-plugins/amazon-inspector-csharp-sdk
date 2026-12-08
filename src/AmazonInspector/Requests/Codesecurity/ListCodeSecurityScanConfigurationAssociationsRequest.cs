using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the ListCodeSecurityScanConfigurationAssociations operation.
/// </summary>
public sealed record ListCodeSecurityScanConfigurationAssociationsRequest
{
    /// <summary>
    /// A token to use for paginating results that are returned in the response. Set the value of this parameter to null for the first request to a list action. For subsequent calls, use the NextToken value returned from the previous request to continue listing results after the first page.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response. If your request would return more than the maximum the response will return a nextToken value, use this value when you call the action again to get the remaining results.
    /// </summary>
    public int? MaxResults { get; init; }

    public CodesecurityScanConfigurationAssociationsListRequest? Body { get; init; }
}
