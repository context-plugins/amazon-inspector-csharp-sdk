using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AwsEcsMetadataDetails
{
    /// <summary>
    /// The details group information for a task in a cluster.
    /// </summary>
    [JsonPropertyName("detailsGroup")]
    public required string DetailsGroup
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The task definition ARN.
    /// </summary>
    [JsonPropertyName("taskDefinitionArn")]
    public required string TaskDefinitionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
