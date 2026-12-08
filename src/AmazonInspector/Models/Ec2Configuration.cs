using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Ec2Configuration
{
    /// <summary>
    /// The scan method that is applied to the instance.
    /// </summary>
    [JsonPropertyName("scanMode")]
    public required string ScanMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether to activate Amazon Inspector VM scanner for Amazon EC2 scanning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activateVMScanner")]
    public bool? ActivateVmScanner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
