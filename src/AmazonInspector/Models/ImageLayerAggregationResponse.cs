using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ImageLayerAggregationResponse
{
    /// <summary>
    /// The repository the layer resides in.
    /// </summary>
    [JsonPropertyName("repository")]
    public required string Repository
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The resource ID of the container image layer.
    /// </summary>
    [JsonPropertyName("resourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The layer hash.
    /// </summary>
    [JsonPropertyName("layerHash")]
    public required string LayerHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the container image hosting the layer image.
    /// </summary>
    [JsonPropertyName("accountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The cloud service provider associated with this image layer aggregation. Valid values: AWS – Findings from Amazon Web Services resources. AZURE – Findings from Microsoft Azure resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProvider")]
    public string? CloudProvider { get; init; }

    /// <summary>
    /// The cloud account ID for the image layer aggregation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudAccountId")]
    public string? CloudAccountId { get; init; }

    /// <summary>
    /// The cloud organization ID for the image layer aggregation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudOrgId")]
    public string? CloudOrgId { get; init; }

    /// <summary>
    /// The cloud Region associated with this image layer aggregation. The value format depends on the cloud provider: An Amazon Web Services Region, such as us-east-1. An Azure region, such as eastus.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudRegion")]
    public string? CloudRegion { get; init; }

    /// <summary>
    /// The cloud infrastructure partition associated with this image layer aggregation. Valid values: aws – Amazon Web Services commercial Regions. aws-cn – Amazon Web Services China Regions. aws-us-gov – Amazon Web Services GovCloud (US) Regions. AzureCloud – Azure commercial Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudPartition")]
    public string? CloudPartition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severityCounts")]
    public SeverityCounts? SeverityCounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
