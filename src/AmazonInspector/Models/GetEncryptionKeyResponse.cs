using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record GetEncryptionKeyResponse
{
    /// <summary>
    /// A kms key ID.
    /// </summary>
    [JsonPropertyName("kmsKeyId")]
    public required string KmsKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
