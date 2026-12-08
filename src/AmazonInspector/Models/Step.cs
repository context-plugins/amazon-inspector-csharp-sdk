using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Step
{
    /// <summary>
    /// The component ID.
    /// </summary>
    [JsonPropertyName("componentId")]
    public required string ComponentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The component type.
    /// </summary>
    [JsonPropertyName("componentType")]
    public required string ComponentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The component ARN. The ARN can be null and is not displayed in the Amazon Web Services console.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentArn")]
    public string? ComponentArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
