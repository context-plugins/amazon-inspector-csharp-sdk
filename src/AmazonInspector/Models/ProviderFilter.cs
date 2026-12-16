using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ProviderFilter
{
    /// <summary>
    /// The comparison operator for the provider filter.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("comparison")]
    public string Comparison { get; private init; } = "EQUALS";

    /// <summary>
    /// The cloud provider value to filter by.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("value")]
    public string Value { get; private init; } = "AZURE";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
