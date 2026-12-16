using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CisTargetStatusFilter
{
    /// <summary>
    /// The comparison value of the CIS target status filter.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("comparison")]
    public string Comparison { get; private init; } = "EQUALS";

    /// <summary>
    /// The value of the CIS target status filter.
    /// </summary>
    [JsonPropertyName("value")]
    public required ValueCisTargetStatusFilter Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
