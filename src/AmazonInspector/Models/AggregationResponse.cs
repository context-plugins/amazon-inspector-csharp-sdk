using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AggregationResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountAggregation")]
    public AccountAggregationResponse? AccountAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amiAggregation")]
    public AmiAggregationResponse? AmiAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsEcrContainerAggregation")]
    public AwsEcrContainerAggregationResponse? AwsEcrContainerAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2InstanceAggregation")]
    public Ec2InstanceAggregationResponse? Ec2InstanceAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingTypeAggregation")]
    public FindingTypeAggregationResponse? FindingTypeAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageLayerAggregation")]
    public ImageLayerAggregationResponse? ImageLayerAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packageAggregation")]
    public PackageAggregationResponse? PackageAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoryAggregation")]
    public RepositoryAggregationResponse? RepositoryAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("titleAggregation")]
    public TitleAggregationResponse? TitleAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaLayerAggregation")]
    public LambdaLayerAggregationResponse? LambdaLayerAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunctionAggregation")]
    public LambdaFunctionAggregationResponse? LambdaFunctionAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeRepositoryAggregation")]
    public CodeRepositoryAggregationResponse? CodeRepositoryAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vmInstanceAggregation")]
    public VmInstanceAggregationResponse? VmInstanceAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerImageAggregation")]
    public ContainerImageAggregationResponse? ContainerImageAggregation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverlessFunctionAggregation")]
    public ServerlessFunctionAggregationResponse? ServerlessFunctionAggregation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
