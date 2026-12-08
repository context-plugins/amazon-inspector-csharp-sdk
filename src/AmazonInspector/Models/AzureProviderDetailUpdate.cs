using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AzureProviderDetailUpdate
{
    /// <summary>
    /// The updated Azure regions to scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("azureRegions")]
    public IReadOnlyList<string>? AzureRegions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopeConfiguration")]
    public AzureScopeConfigurationInput? ScopeConfiguration { get; init; }

    /// <summary>
    /// Specifies whether to automatically install the VM scanner on connected Azure resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoInstallVMScanner")]
    public bool? AutoInstallVmScanner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AzureProviderDetailUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AzureRegions.ValueEquals(other.AzureRegions)
            && ScopeConfiguration.ValueEquals(other.ScopeConfiguration)
            && AutoInstallVmScanner.ValueEquals(other.AutoInstallVmScanner)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AzureRegions);
        hash.AddValue(ScopeConfiguration);
        hash.AddValue(AutoInstallVmScanner);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
