using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record EncryptionkeyUpdateRequest
{
    /// <summary>
    /// A KMS key ID for the encryption key.
    /// </summary>
    [JsonPropertyName("kmsKeyId")]
    public required string KmsKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scan type for the encryption key.
    /// </summary>
    [JsonPropertyName("scanType")]
    public required string ScanType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The resource type for the encryption key.
    /// </summary>
    [JsonPropertyName("resourceType")]
    public required string ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
