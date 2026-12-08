using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ClusterMetadata
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsEcsMetadataDetails")]
    public AwsEcsMetadataDetails? AwsEcsMetadataDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsEksMetadataDetails")]
    public AwsEksMetadataDetails? AwsEksMetadataDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
