using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record ConnectorTypeFilter
{
    /// <summary>
    /// The comparison operator for the connector type filter.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("comparison")]
    public string Comparison { get; private init; } = "EQUALS";

    /// <summary>
    /// The connector type value to filter by.
    /// </summary>
    [JsonPropertyName("value")]
    public required ValueInspector2ConnectorApi Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
