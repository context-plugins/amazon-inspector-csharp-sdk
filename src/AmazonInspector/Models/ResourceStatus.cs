using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ResourceStatus
{
    /// <summary>
    /// The status of Amazon Inspector scanning for Amazon EC2 resources.
    /// </summary>
    [JsonPropertyName("ec2")]
    public required string Ec2
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of Amazon Inspector scanning for Amazon ECR resources.
    /// </summary>
    [JsonPropertyName("ecr")]
    public required string Ecr
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of Amazon Inspector scanning for Amazon Web Services Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambda")]
    public string? Lambda { get; init; }

    /// <summary>
    /// The status of Amazon Inspector scanning for custom application code for Amazon Web Services Lambda functions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaCode")]
    public string? LambdaCode { get; init; }

    /// <summary>
    /// The status of Amazon Inspector scanning for code repositories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeRepository")]
    public string? CodeRepository { get; init; }

    /// <summary>
    /// The status of Amazon Machine Image (AMI) scanning for the account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ami")]
    public string? Ami { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
