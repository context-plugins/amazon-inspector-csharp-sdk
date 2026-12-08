using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CreateResourceGroupResponse
{
    /// <summary>
    /// The ARN that specifies the resource group that is created.
    /// </summary>
    [JsonPropertyName("resourceGroupArn")]
    public required string ResourceGroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
