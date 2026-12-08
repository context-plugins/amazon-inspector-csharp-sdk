using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ConnectorFilterCriteria
{
    /// <summary>
    /// Filter by connector ARNs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorArns")]
    public IReadOnlyList<ConnectorArnFilter>? ConnectorArns { get; init; }

    /// <summary>
    /// Filter by Amazon Web Services account IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accounts")]
    public IReadOnlyList<StringFilter>? Accounts { get; init; }

    /// <summary>
    /// Filter by Amazon Web Services Config connector ARNs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsConfigConnectorArns")]
    public IReadOnlyList<AwsConfigConnectorArnFilter>? AwsConfigConnectorArns { get; init; }

    /// <summary>
    /// Filter by connector type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorType")]
    public IReadOnlyList<ConnectorTypeFilter>? ConnectorType { get; init; }

    /// <summary>
    /// Filter by cloud provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider")]
    public IReadOnlyList<ProviderFilter>? Provider { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectorFilterCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectorArns.ValueEquals(other.ConnectorArns)
            && Accounts.ValueEquals(other.Accounts)
            && AwsConfigConnectorArns.ValueEquals(other.AwsConfigConnectorArns)
            && ConnectorType.ValueEquals(other.ConnectorType)
            && Provider.ValueEquals(other.Provider)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectorArns);
        hash.AddValue(Accounts);
        hash.AddValue(AwsConfigConnectorArns);
        hash.AddValue(ConnectorType);
        hash.AddValue(Provider);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
