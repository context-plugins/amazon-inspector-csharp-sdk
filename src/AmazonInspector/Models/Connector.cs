using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record Connector
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector.
    /// </summary>
    [JsonPropertyName("connectorArn")]
    public required string ConnectorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The cloud provider for the connector.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("provider")]
    public string Provider { get; private init; } = "AZURE";

    /// <summary>
    /// The enablement status of the connector, which indicates whether the connector is active and scanning resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enablementStatus")]
    public EnablementStatus? EnablementStatus { get; init; }

    /// <summary>
    /// Additional information about the current enablement status of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enablementStatusReason")]
    public string? EnablementStatusReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("health")]
    public ConnectorHealth? Health { get; init; }

    /// <summary>
    /// The date and time when the connector was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time when the connector was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Azure regions configured for the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("azureRegions")]
    public IReadOnlyList<string>? AzureRegions { get; init; }

    /// <summary>
    /// The ARN of the Amazon Web Services Config connector associated with this connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsConfigConnectorArn")]
    public string? AwsConfigConnectorArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopeConfiguration")]
    public AzureScopeConfiguration? ScopeConfiguration { get; init; }

    /// <summary>
    /// The tags associated with the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specifies whether the VM scanner is automatically installed on connected resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoInstallVMScanner")]
    public bool? AutoInstallVmScanner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Connector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectorArn.ValueEquals(other.ConnectorArn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Provider.ValueEquals(other.Provider)
            && EnablementStatus.ValueEquals(other.EnablementStatus)
            && EnablementStatusReason.ValueEquals(other.EnablementStatusReason)
            && Health.ValueEquals(other.Health)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AzureRegions.ValueEquals(other.AzureRegions)
            && AwsConfigConnectorArn.ValueEquals(other.AwsConfigConnectorArn)
            && ScopeConfiguration.ValueEquals(other.ScopeConfiguration)
            && Tags.ValueEquals(other.Tags)
            && AutoInstallVmScanner.ValueEquals(other.AutoInstallVmScanner)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectorArn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Provider);
        hash.AddValue(EnablementStatus);
        hash.AddValue(EnablementStatusReason);
        hash.AddValue(Health);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AzureRegions);
        hash.AddValue(AwsConfigConnectorArn);
        hash.AddValue(ScopeConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(AutoInstallVmScanner);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
