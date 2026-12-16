using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record OndemandScansRequest
{
    /// <summary>
    /// The ID of the resource whose on-demand scans are being listed.
    /// </summary>
    [JsonPropertyName("resourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the resource whose on-demand scans are being listed.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("resourceType")]
    public string ResourceType { get; private init; } = "AMI";

    /// <summary>
    /// The maximum number of results to return in a single page of the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// A pagination token from a previous response used to retrieve the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
