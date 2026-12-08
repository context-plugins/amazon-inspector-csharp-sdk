using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AutoEnable
{
    /// <summary>
    /// Represents whether Amazon EC2 scans are automatically enabled for new members of your Amazon Inspector organization.
    /// </summary>
    [JsonPropertyName("ec2")]
    public required bool Ec2 { get; init; }

    /// <summary>
    /// Represents whether Amazon ECR scans are automatically enabled for new members of your Amazon Inspector organization.
    /// </summary>
    [JsonPropertyName("ecr")]
    public required bool Ecr { get; init; }

    /// <summary>
    /// Represents whether Amazon Web Services Lambda standard scans are automatically enabled for new members of your Amazon Inspector organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambda")]
    public bool? Lambda { get; init; }

    /// <summary>
    /// Represents whether Lambda code scans are automatically enabled for new members of your Amazon Inspector organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaCode")]
    public bool? LambdaCode { get; init; }

    /// <summary>
    /// Represents whether code repository scans are automatically enabled for new members of your Amazon Inspector organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeRepository")]
    public bool? CodeRepository { get; init; }

    /// <summary>
    /// Represents whether Amazon Machine Image (AMI) scans are automatically enabled for new members of your Amazon Inspector organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ami")]
    public bool? Ami { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
