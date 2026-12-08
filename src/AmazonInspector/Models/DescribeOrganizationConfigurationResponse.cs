using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record DescribeOrganizationConfigurationResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoEnable")]
    public AutoEnable? AutoEnable { get; init; }

    /// <summary>
    /// Represents whether your organization has reached the maximum Amazon Web Services account limit for Amazon Inspector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxAccountLimitReached")]
    public bool? MaxAccountLimitReached { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
