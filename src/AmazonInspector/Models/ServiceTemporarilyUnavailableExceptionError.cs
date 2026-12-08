using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ServiceTemporarilyUnavailableExceptionError
{
    /// <summary>
    /// Details of the exception error.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// You can wait and then retry your request.
    /// </summary>
    [JsonPropertyName("canRetry")]
    public required bool CanRetry { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
