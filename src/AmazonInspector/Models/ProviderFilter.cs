using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ProviderFilter
{
    /// <summary>
    /// The comparison operator for the provider filter.
    /// </summary>
    [JsonPropertyName("comparison")]
    public string Comparison { get; } = "EQUALS";

    /// <summary>
    /// The cloud provider value to filter by.
    /// </summary>
    [JsonPropertyName("value")]
    public string Value { get; } = "AZURE";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
