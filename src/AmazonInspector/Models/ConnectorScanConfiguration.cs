using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ConnectorScanConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerImageScanning")]
    public ConnectorContainerImageScanConfiguration? ContainerImageScanning { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
