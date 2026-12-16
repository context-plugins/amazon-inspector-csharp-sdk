using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CisTargetStatusReasonFilter
{
    /// <summary>
    /// The comparison value of the CIS target status reason filter.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("comparison")]
    public string Comparison { get; private init; } = "EQUALS";

    /// <summary>
    /// The value of the CIS target status reason filter.
    /// </summary>
    [JsonPropertyName("value")]
    public required ValueCisTargetStatusReasonFilter Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
