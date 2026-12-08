using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Destination
{
    /// <summary>
    /// The name of the Amazon S3 bucket to export findings to.
    /// </summary>
    [JsonPropertyName("bucketName")]
    public required string BucketName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The prefix that the findings will be written under.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keyPrefix")]
    public string? KeyPrefix { get; init; }

    /// <summary>
    /// The ARN of the KMS key used to encrypt data when exporting findings.
    /// </summary>
    [JsonPropertyName("kmsKeyArn")]
    public required string KmsKeyArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID of the expected owner of the Amazon S3 bucket. If the actual bucket owner does not match, the export request fails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedBucketOwner")]
    public string? ExpectedBucketOwner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
