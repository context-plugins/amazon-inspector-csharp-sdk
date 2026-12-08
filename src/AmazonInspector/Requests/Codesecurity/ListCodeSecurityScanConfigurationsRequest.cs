namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the ListCodeSecurityScanConfigurations operation.
/// </summary>
public sealed record ListCodeSecurityScanConfigurationsRequest
{
    /// <summary>
    /// A token to use for paginating results that are returned in the response. Set the value of this parameter to null for the first request. For subsequent calls, use the NextToken value returned from the previous request to continue listing results after the first page.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in a single call.
    /// </summary>
    public int? MaxResults { get; init; }
}
