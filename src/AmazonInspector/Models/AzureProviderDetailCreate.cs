using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AzureProviderDetailCreate
{
    /// <summary>
    /// The ARN of the Amazon Web Services Config connector to associate with this connector.
    /// </summary>
    [JsonPropertyName("awsConfigConnectorArn")]
    public required string AwsConfigConnectorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("scopeConfiguration")]
    public required AzureScopeConfigurationInput ScopeConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Azure regions to scan.
    /// </summary>
    [JsonPropertyName("azureRegions")]
    public required IReadOnlyList<string> AzureRegions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether to automatically install the VM scanner on connected Azure resources. Defaults to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoInstallVMScanner")]
    public bool? AutoInstallVmScanner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AzureProviderDetailCreate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AwsConfigConnectorArn.ValueEquals(other.AwsConfigConnectorArn)
            && ScopeConfiguration.ValueEquals(other.ScopeConfiguration)
            && AzureRegions.ValueEquals(other.AzureRegions)
            && AutoInstallVmScanner.ValueEquals(other.AutoInstallVmScanner)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AwsConfigConnectorArn);
        hash.AddValue(ScopeConfiguration);
        hash.AddValue(AzureRegions);
        hash.AddValue(AutoInstallVmScanner);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
