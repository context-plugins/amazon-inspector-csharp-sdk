using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ConnectorScanConfigurationItem
{
    /// <summary>
    /// The ARN of the Amazon Web Services Config connector.
    /// </summary>
    [JsonPropertyName("awsConfigConnectorArn")]
    public required string AwsConfigConnectorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of connector ARNs associated with this Amazon Web Services Config connector.
    /// </summary>
    [JsonPropertyName("connectorArns")]
    public required IReadOnlyList<string> ConnectorArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("scanConfiguration")]
    public required ConnectorScanConfiguration ScanConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectorScanConfigurationItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AwsConfigConnectorArn.ValueEquals(other.AwsConfigConnectorArn)
            && ConnectorArns.ValueEquals(other.ConnectorArns)
            && ScanConfiguration.ValueEquals(other.ScanConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AwsConfigConnectorArn);
        hash.AddValue(ConnectorArns);
        hash.AddValue(ScanConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
