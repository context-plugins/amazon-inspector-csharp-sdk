using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CisScanStatusFilter
{
    /// <summary>
    /// The filter comparison value.
    /// </summary>
    [JsonPropertyName("comparison")]
    public string Comparison { get; } = "EQUALS";

    /// <summary>
    /// The filter value.
    /// </summary>
    [JsonPropertyName("value")]
    public required ValueCisScanStatusFilter Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
