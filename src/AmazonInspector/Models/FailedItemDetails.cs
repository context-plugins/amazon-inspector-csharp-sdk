using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record FailedItemDetails
{
    /// <summary>
    /// The status code of a failed item.
    /// </summary>
    [JsonPropertyName("failureCode")]
    public required FailureCode FailureCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether you can immediately retry a request for this item for a specified resource.
    /// </summary>
    [JsonPropertyName("retryable")]
    public required bool Retryable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
